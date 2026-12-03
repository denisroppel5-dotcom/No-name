using System;
using System.Collections.Generic;
using UnityEngine;

namespace NoName
{
    /// Lebenspunkte. Meldet "Died" genau einmal.
    public class Health
    {
        public double max = 100, hp = 100;
        bool dead;
        public event Action<double, double> Changed;
        public event Action Died;

        public void Reset(double m)
        {
            max = hp = m;
            dead = false;
            Changed?.Invoke(hp, max);
        }

        public bool IsDead => dead;

        public void TakeDamage(double amount)
        {
            if (dead) return;
            hp = Math.Max(hp - amount, 0);
            Changed?.Invoke(hp, max);
            if (hp <= 0)
            {
                dead = true;
                Died?.Invoke();
            }
        }

        public void Heal(double amount)
        {
            if (dead) return;
            hp = Math.Min(hp + amount, max);
            Changed?.Invoke(hp, max);
        }
    }

    /// Alles, was in der Arena steht. Position in Arena-Koordinaten (oben links, y nach unten).
    public abstract class Entity : MonoBehaviour
    {
        protected ShapeView view;
        public float radius = 22;
        public Vector2 pos;

        protected void Init(float r)
        {
            radius = r;
            var rt = (RectTransform)transform;
            rt.anchorMin = rt.anchorMax = new Vector2(0, 1);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = Vector2.one * (r * 2 + 60);
            view = gameObject.AddShape();
            view.paint = p => Paint(p, p.Size / 2);
        }

        protected abstract void Paint(Painter p, Vector2 c);

        protected void Sync() => ((RectTransform)transform).anchoredPosition = new Vector2(pos.x, -pos.y);

        public void Redraw()
        {
            ((RectTransform)transform).sizeDelta = Vector2.one * (radius * 2 + 60);
            view.Redraw();
        }
    }

    public class Hero : Entity
    {
        public const float R = 24;
        public Health health = new();
        public Joystick joystick;
        public Rect arena;
        public double critChance, critDamage, defense, speed, attack, attacksPerSec, lifesteal, goldMult = 1;
        float hurtFlash;

        public static Hero Create(Transform parent)
        {
            var h = Ui.Node(parent, "Hero").gameObject.AddComponent<Hero>();
            h.Init(R);
            // Werte aus Grundwerten + angelegter Ausrüstung + Set-Boni
            var st = Items.Stats(GameState.Data);
            h.critChance = st.critChance;
            h.critDamage = st.critDamage;
            h.defense = st.def;
            h.speed = st.speed;
            h.attack = st.atk;
            h.attacksPerSec = st.attacksPerSec;
            h.lifesteal = st.lifesteal;
            h.goldMult = st.goldMult;
            h.health.Reset(st.hp);
            return h;
        }

        public bool IsMoving => joystick != null && joystick.Direction != Vector2.zero;

        void Update()
        {
            var dt = Time.deltaTime;
            var dir = joystick != null ? joystick.Direction : Vector2.zero;
            pos += dir * (float)speed * dt;
            pos = Clamp(pos, R);
            Sync();
            if (hurtFlash > 0)
            {
                hurtFlash -= dt;
                if (hurtFlash <= 0) view.Redraw();
            }
        }

        public Vector2 Clamp(Vector2 p, float r) =>
            new(Mathf.Clamp(p.x, arena.xMin + r, arena.xMax - r), Mathf.Clamp(p.y, arena.yMin + r, arena.yMax - r));

        /// Schaden durch Gegner (Verteidigung wird eingerechnet).
        public void Hurt(double rawAttack)
        {
            health.TakeDamage(CombatMath.Damage(rawAttack, 1, false, 1, defense));
            hurtFlash = 0.15f;
            view.Redraw();
        }

        protected override void Paint(Painter p, Vector2 c)
        {
            var body = hurtFlash > 0 ? new Color(1, 0.4f, 0.4f) : new Color(0.25f, 0.45f, 0.85f);
            p.Circle(c, R, body);
            p.Arc(c, R, 0, Mathf.PI * 2, 40, new Color(0.08f, 0.08f, 0.15f), 4);
            p.Arc(c, R - 4, Mathf.PI, Mathf.PI * 2, 20, Pal.Iron, 8);
            p.Rect(new Rect(c.x - 12, c.y - 6, 24, 5), Pal.Ink);
            p.Circle(c + new Vector2(0, -R - 2), 5, Pal.Hex("c0392b"), 12);
        }
    }

    /// Greift im Stand automatisch den nächsten Gegner in Reichweite an.
    public class SwordAttack : MonoBehaviour
    {
        public Hero hero;
        public double attack;
        public float rangePx;
        AutoAttack auto;
        float swingTime;
        Vector2 swingDir = Vector2.right;
        ShapeView fx;
        public event Action<Enemy, double, bool> Hit;

        public static SwordAttack Create(Hero hero)
        {
            var s = hero.gameObject.AddComponent<SwordAttack>();
            s.hero = hero;
            s.attack = hero.attack;
            s.rangePx = (float)(DataDB.Num("weapons.sword.range_m") * DataDB.Num("meter_px"));
            s.auto = new AutoAttack(hero.attacksPerSec, (int)DataDB.Num("weapons.sword.combo_every"), DataDB.Num("weapons.sword.combo_mult"));
            var rt = Ui.Node(hero.transform.parent, "SwordFx");
            rt.anchorMin = rt.anchorMax = new Vector2(0, 1);
            rt.sizeDelta = Vector2.one * (s.rangePx * 2 + 40);
            s.fx = rt.gameObject.AddShape();
            s.fx.paint = s.PaintFx;
            return s;
        }

        /// Nächster lebender Gegner, gemessen bis zu seinem Rand (große Bosse!).
        public Enemy Nearest()
        {
            Enemy best = null;
            var bestD = rangePx + 10f;
            foreach (var e in Enemy.All)
            {
                var d = Vector2.Distance(hero.pos, e.pos) - e.radius;
                if (d < bestD && !e.health.IsDead)
                {
                    bestD = d;
                    best = e;
                }
            }
            return best;
        }

        void Update()
        {
            var dt = Time.deltaTime;
            ((RectTransform)fx.transform).anchoredPosition = new Vector2(hero.pos.x, -hero.pos.y);
            if (swingTime > 0)
            {
                swingTime -= dt;
                if (swingTime <= 0) fx.Redraw();
            }
            if (dt <= 0 || hero.health.IsDead) return;
            var target = Nearest();
            var mult = auto.Tick(dt, target != null && !hero.IsMoving);
            if (mult <= 0 || target == null) return;
            var crit = UnityEngine.Random.value < hero.critChance;
            var amount = CombatMath.Damage(attack, mult, crit, hero.critDamage, target.defense);
            target.health.TakeDamage(amount);
            Hit?.Invoke(target, amount, crit);
            if (hero.lifesteal > 0) hero.health.Heal(amount * hero.lifesteal);
            swingDir = (target.pos - hero.pos).normalized;
            swingTime = 0.12f;
            fx.Redraw();
        }

        void PaintFx(Painter p)
        {
            if (swingTime <= 0) return;
            var a = Mathf.Atan2(swingDir.y, swingDir.x);
            p.Arc(p.Size / 2, rangePx * 0.8f, a - 1, a + 1, 16, new Color(1, 1, 1, 0.9f), 10);
        }
    }

    /// Basis aller Gegner. Bewegung ohne Physik (nur Abstoßung untereinander), damit 30+ Gegner flüssig laufen.
    public abstract class Enemy : Entity
    {
        public static readonly List<Enemy> All = new();
        public const float BaseRadius = 22;

        public Health health = new();
        public string type;
        public int bossKind;
        public double attack, defense;
        public float speed, meter;
        public Dictionary<string, object> cfg;
        public Hero hero;
        public Color color = Color.green;
        public event Action<Enemy> Killed;
        protected float flash;
        float dying;

        public static Enemy Spawn(Transform parent, string type, int wave, int bossKind, Hero hero, Vector2 at)
        {
            var go = Ui.Node(parent, "Enemy:" + type).gameObject;
            Enemy e = type switch
            {
                "boar" => go.AddComponent<Boar>(),
                "bandit" => go.AddComponent<Bandit>(),
                _ => go.AddComponent<Slime>(),
            };
            e.Setup(type, wave, bossKind, hero, at);
            return e;
        }

        public void Setup(string t, int wave, int kind, Hero h, Vector2 at)
        {
            type = t;
            bossKind = kind;
            hero = h;
            pos = at;
            cfg = DataDB.Obj("enemies." + t);
            meter = (float)DataDB.Num("meter_px");
            health.Reset(CombatMath.EnemyHp(wave, Json.Num(cfg["hp_mult"])) * CombatMath.BossHpMult(kind));
            attack = CombatMath.EnemyAtk(wave, Json.Num(cfg["atk_mult"])) * CombatMath.BossAtkMult(kind);
            speed = (float)Json.Num(cfg["speed_px"]);
            Init(BaseRadius * new[] { 1f, 1.8f, 2.5f }[kind]);
            health.Changed += (_, _) =>
            {
                flash = 0.1f;
                view.Redraw();
            };
            health.Died += () =>
            {
                All.Remove(this);
                Killed?.Invoke(this);
                dying = 0.25f;
            };
            OnSetup();
            All.Add(this);
            Sync();
        }

        protected virtual void OnSetup() { }

        public bool IsBoss => bossKind > 0;
        protected double C(string key) => Json.Num(cfg[key]);

        void OnDestroy() => All.Remove(this);

        void Update()
        {
            var dt = Time.deltaTime;
            if (dt <= 0) return;
            if (flash > 0)
            {
                flash -= dt;
                if (flash <= 0) view.Redraw();
            }
            if (dying > 0)
            {
                dying -= dt;
                transform.localScale = Vector3.one * Mathf.Max(dying / 0.25f, 0.01f);
                if (dying <= 0) Destroy(gameObject);
                return;
            }
            if (hero == null || hero.health.IsDead) return;
            Behave(dt);
            Separate();
            pos = hero.Clamp(pos, radius);
            Sync();
        }

        protected abstract void Behave(float dt);

        protected void MoveTowards(Vector2 target, float spd, float dt)
        {
            var d = target - pos;
            if (d.sqrMagnitude > 0.01f) pos += d.normalized * spd * dt;
        }

        void Separate()
        {
            foreach (var o in All)
            {
                if (o == this) continue;
                var diff = pos - o.pos;
                var min = radius + o.radius;
                if (Mathf.Abs(diff.x) >= min || Mathf.Abs(diff.y) >= min) continue;
                var d = diff.magnitude;
                if (d > 0.01f && d < min) pos += diff / d * (min - d) * 0.5f;
            }
        }

        protected virtual Color BodyColor => flash > 0 ? Color.white : color;

        protected override void Paint(Painter p, Vector2 c)
        {
            p.Circle(c, radius, BodyColor, 40);
            p.Arc(c, radius, 0, Mathf.PI * 2, 40, new Color(0.08f, 0.08f, 0.15f), bossKind == 0 ? 4 : 6);
            p.Circle(c + new Vector2(-radius * 0.35f, -radius * 0.2f), radius * 0.15f, Color.white, 12);
            p.Circle(c + new Vector2(radius * 0.35f, -radius * 0.2f), radius * 0.15f, Color.white, 12);
            if (bossKind > 0)
            {
                var y = c.y - radius - 6;
                var x = c.x;
                p.Polygon(new[] { new Vector2(x - 14, y), new Vector2(x - 14, y - 14), new Vector2(x - 7, y - 6), new Vector2(x, y - 16), new Vector2(x + 7, y - 6), new Vector2(x + 14, y - 14), new Vector2(x + 14, y) }, new Color(1, 0.8f, 0.1f));
            }
        }
    }

    /// Schleim: läuft direkt auf den Helden zu und beißt.
    public class Slime : Enemy
    {
        float cd;
        protected override void OnSetup() => color = new Color(0.35f, 0.85f, 0.3f);

        protected override void Behave(float dt)
        {
            cd -= dt;
            var reach = (float)C("range_m") * meter + radius;
            if (Vector2.Distance(pos, hero.pos) > reach) MoveTowards(hero.pos, speed, dt);
            else if (cd <= 0)
            {
                hero.Hurt(attack);
                cd = (float)C("attack_cd_s");
            }
        }
    }

    /// Wildschwein: läuft langsam, warnt kurz (rot) und stürmt dann geradeaus.
    public class Boar : Enemy
    {
        enum State { Walk, Warn, Charge }
        State state = State.Walk;
        float t;
        Vector2 dir;
        bool hitThisCharge;

        protected override void OnSetup()
        {
            color = new Color(0.6f, 0.4f, 0.25f);
            t = UnityEngine.Random.Range(1f, (float)C("charge_cd_s"));
        }

        protected override void Behave(float dt)
        {
            t -= dt;
            switch (state)
            {
                case State.Walk:
                    MoveTowards(hero.pos, speed, dt);
                    if (t <= 0)
                    {
                        state = State.Warn;
                        t = 0.6f;
                        view.Redraw();
                    }
                    break;
                case State.Warn:
                    if (t <= 0)
                    {
                        state = State.Charge;
                        dir = (hero.pos - pos).normalized;
                        t = 0.8f;
                        hitThisCharge = false;
                        view.Redraw();
                    }
                    break;
                case State.Charge:
                    pos += dir * (float)C("charge_speed_px") * dt;
                    if (!hitThisCharge && Vector2.Distance(pos, hero.pos) < radius + Hero.R)
                    {
                        hero.Hurt(attack);
                        hitThisCharge = true;
                    }
                    if (t <= 0)
                    {
                        state = State.Walk;
                        t = (float)C("charge_cd_s");
                    }
                    break;
            }
        }

        protected override Color BodyColor => state == State.Warn && flash <= 0 ? new Color(1, 0.2f, 0.2f) : base.BodyColor;
    }

    /// Räuber: nähert sich bis ~4 m und wirft Geschosse (flieht nicht).
    public class Bandit : Enemy
    {
        float cd = 1;
        protected override void OnSetup() => color = new Color(0.9f, 0.25f, 0.25f);

        protected override void Behave(float dt)
        {
            var d = Vector2.Distance(pos, hero.pos);
            if (d > 4 * meter) MoveTowards(hero.pos, speed, dt);
            cd -= dt;
            if (cd <= 0 && d <= C("range_m") * meter)
            {
                cd = (float)C("attack_cd_s");
                Projectile.Create(transform.parent, pos, (hero.pos - pos).normalized * (float)C("projectile_speed_px"), attack, hero);
            }
        }
    }

    /// Gegner-Geschoss. Trifft nur den Helden.
    public class Projectile : Entity
    {
        Vector2 vel;
        double damage;
        Hero hero;
        float life = 3;

        public static Projectile Create(Transform parent, Vector2 at, Vector2 vel, double damage, Hero hero)
        {
            var p = Ui.Node(parent, "Projectile").gameObject.AddComponent<Projectile>();
            p.Init(8);
            p.pos = at;
            p.vel = vel;
            p.damage = damage;
            p.hero = hero;
            p.Sync();
            return p;
        }

        void Update()
        {
            var dt = Time.deltaTime;
            pos += vel * dt;
            life -= dt;
            Sync();
            if (hero != null && !hero.health.IsDead && Vector2.Distance(pos, hero.pos) < Hero.R + 8)
            {
                hero.Hurt(damage);
                Destroy(gameObject);
            }
            else if (life <= 0) Destroy(gameObject);
        }

        protected override void Paint(Painter p, Vector2 c)
        {
            p.Circle(c, 8, new Color(1, 0.85f, 0.3f), 16);
            p.Arc(c, 8, 0, Mathf.PI * 2, 16, new Color(0.08f, 0.08f, 0.15f), 3);
        }
    }

    /// Spawnt die Wellen im Endlos-Modus nach dem WavePlan.
    public class WaveDirector
    {
        public event Action<int> WaveStarted, WaveCleared;
        public event Action<Enemy> BossSpawned, EnemyKilled;
        public Transform parent;
        public Hero hero;
        public int wave;
        readonly System.Random rng = new();
        List<List<Spawn>> batches = new();
        int batchIndex, batchAlive, batchSize, alive;
        float pause = -1;
        readonly float wavePause = (float)DataDB.Num("endless.pause_between_waves_s");

        public void Start(int first) => BeginWave(first);

        void BeginWave(int w)
        {
            wave = w;
            WaveStarted?.Invoke(w);
            RunBatches(WavePlan.Build(w, rng));
        }

        /// Startet die Schübe einer Welle (leere Schübe werden übersprungen).
        public void RunBatches(List<List<Spawn>> b)
        {
            batches = b.FindAll(x => x.Count > 0);
            batchIndex = 0;
            alive = 0;
            if (batches.Count == 0)
            {
                Finish();
                return;
            }
            SpawnNext();
        }

        void Finish()
        {
            WaveCleared?.Invoke(wave);
            pause = wavePause;
        }

        void SpawnNext()
        {
            var batch = batches[batchIndex++];
            batchSize = batchAlive = batch.Count;
            foreach (var s in batch)
            {
                var e = Enemy.Spawn(parent, s.type, wave, s.bossKind, hero, SpawnPoint());
                e.Killed += OnKilled;
                alive++;
                if (s.bossKind > 0) BossSpawned?.Invoke(e);
            }
        }

        Vector2 SpawnPoint()
        {
            var r = hero.arena;
            r = new Rect(r.x + 30, r.y + 30, r.width - 60, r.height - 60);
            var minDist = 3f * (float)DataDB.Num("meter_px");
            for (var i = 0; i < 20; i++)
            {
                var rx = r.x + (float)rng.NextDouble() * r.width;
                var ry = r.y + (float)rng.NextDouble() * r.height;
                var p = rng.Next(4) switch
                {
                    0 => new Vector2(rx, r.yMin),
                    1 => new Vector2(rx, r.yMax),
                    2 => new Vector2(r.xMin, ry),
                    _ => new Vector2(r.xMax, ry),
                };
                if (Vector2.Distance(p, hero.pos) >= minDist) return p;
            }
            return r.min;
        }

        void OnKilled(Enemy e)
        {
            alive--;
            batchAlive--;
            EnemyKilled?.Invoke(e);
            if (batchIndex < batches.Count && batchAlive <= (int)(batchSize * 0.3f)) SpawnNext();
            else if (batchIndex >= batches.Count && alive <= 0) Finish();
        }

        public void Tick(float dt)
        {
            if (pause < 0) return;
            pause -= dt;
            if (pause < 0) BeginWave(wave + 1);
        }
    }
}
