# „No Name“ – Game-Design-Dokument (v0.1)

Stand: 03.12.2026 · Team: Denis (Produzent, Game-Design, Tests, Grafik-Auswahl) + Claude (Code, Daten, Tests, Build)

---

## 0. Kurzfassung

Hochformat-Action-RPG im **Mittelalter-Setting**, mit einer Hand spielbar, im fröhlichen Comic-Stil. Man kämpft in kurzen Gefechten, sammelt Rüstung, Waffen und Artefakte und levelt sie. Man baut eine Basis aus, die passiv Ressourcen erzeugt und gegen Angreifer verteidigt werden muss. Man reist in andere Welten, um dort Dungeons zu bestreiten. Der Endlos-Modus ist die Rekordjagd.

**Rahmen:** Hobbyprojekt, keine Monetarisierung, keine Werbung, keine Energie-Systeme, offline, Speicherstand nur auf dem Gerät.

**Ziel:** Ein Spiel, das Spaß macht und das wir selbst gern spielen. Nicht auf Bindung oder Kaufdruck optimiert.

**Anti-Ziele (wäre ein Fehlschlag, selbst wenn es technisch läuft):**
- Grind ohne Gefühl von Fortschritt, also Wartezeiten, die nur nerven
- Zwei Hände nötig, oder Bedienelemente oben am Bildschirm, die der Daumen nicht erreicht
- Ein Projekt, das nie spielbar wird, weil alles gleichzeitig angefangen wurde. Darum hat jede Phase eine spielbare Version.

---

## 1. Core Loop

```
        ┌──────────────► KÄMPFEN ──────────────┐
        │        (Gebiet-Stage oder Endlos)    │
        │                                      ▼
     REISEN                                  BEUTE
 (neues Gebiet frei,                 (Ausrüstung, Artefakte,
  härtere Gegner,                      Gold, Erz, EP, Ressourcen)
  bessere Beute)                             │
        ▲                                     ▼
        │                                  LEVELN
  BASE AUSBAUEN ◄───────────────── (Held, Rüstung, Waffen,
 (Gebäude → neue Funktionen,             Artefakte)
  mehr Ressourcen, Kartenturm
  schaltet Gebiete frei)
```

- **Kurze Schleife (1–3 Min.):** eine Stage oder ein paar Endlos-Wellen → Beute → Item ausrüsten
- **Mittlere Schleife (pro Sitzung):** Items in der Schmiede leveln → Gebäude ausbauen → nächste Stage / Boss
- **Lange Schleife (Tage/Wochen):** neues Gebiet, komplette Sets, Legendäre Artefakte, Endlos-Rekord, Meilensteine

**Verzahnung:** Die Basis liefert die Ressourcen fürs Leveln von Items (Gold, Erz). Der **Kartenturm** in der Basis schaltet neue Gebiete frei. Die Gebiete liefern Beute und Ressourcen für die Basis. Ohne Basis kein Reisen, ohne Reisen keine gute Beute.

---

## 2. Steuerung & Kampf (eine Hand)

- **Bewegen:** schwebender Joystick. Wo der Daumen im unteren Drittel aufsetzt, entsteht der Joystick.
- **Angreifen:** automatisch. Steht der Held still, greift er den nächsten Gegner in Reichweite an. Beim Laufen greifen nur Speer und Bogen mit −30 % Tempo an.
- **Waffen-Fähigkeit:** großer runder Knopf unten rechts in Daumenreichweite, mit Abklingzeit.
- **Ausweichen:** schnell nach außen wischen (Swipe) = Ausweichrolle mit kurzer Unverwundbarkeit und Abklingzeit 3 s.
- **Aktive Artefakte:** lösen automatisch aus, kein Extra-Knopf. Das hält die Bedienung einhändig.
- **Kamera:** Draufsicht leicht schräg. Die Arena ist ein Hochformat-Feld, das etwa 1,5 Bildschirme hoch scrollt.

### Waffenklassen

| Klasse | Stil | Basis-Angriff | Angriffe/s | Reichweite | Besonderheit | Fähigkeit (Abklingzeit) |
|---|---|---|---|---|---|---|
| Schwert | schnell | 10 | 1,6 | 1,2 m | Kombo: jeder 3. Treffer ×1,5 | Klingenwirbel: 360°-Wirbel 2 s, 60 %/Treffer (8 s) |
| Axt | schwer | 22 | 0,7 | 1,4 m, 120°-Bogen | trifft alle im Bogen, kurzer Rückstoß | Erdstampfer: Schockwelle 250 %, betäubt 1 s (10 s) |
| Speer | Reichweite | 14 | 1,1 | 2,2 m Linie | durchbohrt 1 Gegner | Sturmstoß: Sprint nach vorn 200 % (7 s) |
| Bogen | Fernkampf | 9 | 1,4 | 7 m | Projektil, Schießen im Laufen | Pfeilregen: Fläche 5 × 80 % (9 s) |

Schaden pro Sekunde ist bewusst ähnlich (Schwert ~16, Axt ~15 + Fläche, Speer ~15 + Durchbohren, Bogen ~13 + Sicherheit). Die Klassen unterscheiden sich im Stil, nicht in der Stärke.

### Schadensformel

```
Schaden = Angriff × Fähigkeitsfaktor × Krit (1 oder Krit-Schaden) × 100 / (100 + Gegner-Verteidigung)
```

---

## 3. Charakter

**Editor** (beim ersten Start; später in der Taverne änderbar, kostenlos):
- Körperform: 3 Varianten (schmal, normal, kräftig)
- Gesicht: 8 Augen, 6 Münder, 4 Augenbrauen
- Frisur: 12 + kahl; Bart: 5 + keiner
- Haarfarbe und Hautfarbe: je 12 Vorgaben + Farbrad
- Ausrüstungsfarben: Primär- und Sekundärfarbe frei wählbar, gelten für alle Rüstungsteile (Tönung über einen Shader)

**Sichtbarkeit:** Der Held wird aus Einzelteilen zusammengesetzt (Paper-Doll): Körper → Hose → Schuhe → Brust → Schultern → Kopf → Haare → Helm → Waffe. Jedes Rüstungsteil hat pro Set ein eigenes Sprite. Animationen (laufen, angreifen pro Waffenklasse, ausweichen, getroffen, sterben) laufen über ein gemeinsames 2D-Skelett. Dadurch passen alle Teile automatisch.

**Grundwerte des Helden (Stufe 1):** 100 LP, 0 Verteidigung, 5 % Krit-Chance, 150 % Krit-Schaden, Tempo 100 %. Den Angriff liefert die Waffe.

**Heldenstufe:** maximal 60. Pro Stufe +10 LP und +2 % Angriff. Bei Stufe 20 und 40 gibt es je einen Artefakt-Slot (siehe 5).

---

## 4. Ausrüstung

### 4.1 Seltenheit

| Seltenheit | Farbe | Werte-Faktor | Max. Stufe | Zusatzwerte | Kostenfaktor |
|---|---|---|---|---|---|
| Gewöhnlich | grau | ×1,0 | 20 | 0 | ×1 |
| Selten | blau | ×1,3 | 30 | 1 | ×1,5 |
| Episch | lila | ×1,7 | 40 | 2 | ×2,5 |
| Legendär | gold | ×2,2 | 50 | 3 | ×4 |

**Zusatzwerte:** werden beim Drop zufällig gewürfelt, aus: +% Angriff, +% LP, +% Verteidigung, +% Krit-Chance, +% Krit-Schaden, +% Tempo, +% Angriffstempo, +% Lebensraub, +% Gold.

### 4.2 Rüstung: 5 Slots

| Slot | Hauptwert(e) bei Stufe 1, Gebiets-Stufe 1, Gewöhnlich |
|---|---|
| Helm | 20 LP, 3 Vert. |
| Brustpanzer | 35 LP, 6 Vert. |
| Schulterplatten | 10 LP, 4 Vert., +2 % Angriff |
| Hose | 25 LP, 4 Vert. |
| Schuhe | 10 LP, 2 Vert., +3 % Tempo |

**Itemwert-Formel:**
```
Wert = Basiswert × Gebietsfaktor[Set] × Seltenheitsfaktor × (1 + 0,08 × (Stufe − 1))
Gebietsfaktor: Gebiet 1 = 1,0 · 2 = 1,6 · 3 = 2,5 · 4 = 4,0 · 5 = 6,3 · 6 = 10
```
Ein legendäres Teil aus Gebiet 1 auf Maximalstufe (Faktor ≈ 10,8) ist stärker als ein frisches gewöhnliches aus Gebiet 5 (6,3). So bleiben Lieblingsteile lange nützlich, aber neue Gebiete lohnen sich trotzdem.

### 4.3 Die 20 Rüstungssets

Set-Boni gelten ab **2 und 4 Teilen** desselben Sets. Die Seltenheit wird pro Teil gewürfelt; jedes Set kann in jeder Seltenheit fallen. Ausnahme ist Nr. 18.

| # | Set | Herkunft | Look | 2 Teile | 4 Teile |
|---|---|---|---|---|---|
| 1 | Bauernwams | Gebiet 1 | Stroh, Leinen, Flicken | +10 % LP | +15 % Nahrung aus Kämpfen, 1 % LP/s Regeneration |
| 2 | Lederläufer | Gebiet 1 | braunes Leder, Riemen | +8 % Tempo | Ausweich-Abklingzeit −20 % |
| 3 | Rekrutenstahl | Gebiet 1 | schlichtes Eisen, rote Schärpe | +10 % Vert. | −10 % erlittener Schaden |
| 4 | Pilzhüter | Gebiet 2 | Pilzhut-Helm, Sporen | Gift-Resistenz 30 % | Treffer vergiften (6 % Angriff/s, 3 s) |
| 5 | Waldläufer | Gebiet 2 | grüne Kapuze, Blätter | +10 % Fernkampfschaden | Bogen: jeder 4. Schuss +2 Pfeile |
| 6 | Rindenpanzer | Gebiet 2 | Baumrinde, Moos | +15 % LP | 1,5 % LP/s, wenn 3 s kein Schaden |
| 7 | Sandnomade | Gebiet 3 | Tücher, Turban | +10 % Tempo | Ausweichen hinterlässt Sandwirbel (blendet 2 s) |
| 8 | Skarabäus | Gebiet 3 | blau-goldener Käferpanzer | +12 % Vert. | reflektiert 20 % Nahkampfschaden |
| 9 | Pharaonengold | Gebiet 3 | Gold, Schmuck | +20 % Gold | +10 % Seltenheitsglück |
| 10 | Frostwächter | Gebiet 4 | Eiskristalle, Pelzkragen | +10 % Eisschaden | 10 % Chance einzufrieren (1 s) |
| 11 | Yetifell | Gebiet 4 | weißes Zottelfell | +20 % LP | unter 30 % LP: −30 % erlittener Schaden |
| 12 | Nordlicht | Gebiet 4 | schimmernd grün-violett | +8 % Krit-Chance | Krits verlangsamen um 30 % (2 s) |
| 13 | Glutschmied | Gebiet 5 | Schürze, glühende Nieten | +15 % Feuerschaden | Brenn-Aura (15 % Angriff/s, Radius 2 m) |
| 14 | Obsidian | Gebiet 5 | schwarzes Glas, Lava-Adern | +15 % Vert. | Schild 15 % max. LP alle 10 s |
| 15 | Drachenschuppe | Gebiet 5 | rote Schuppen, Hörner | +12 % Angriff | Feuer-Immunität, Ausweichen speit Feuer (150 %) |
| 16 | Schattenläufer | Gebiet 6 | dunkelviolett, Rauch | +10 % Krit-Chance | nach einem Kill 1 s unsichtbar, nächster Treffer krit |
| 17 | Seelenritter | Gebiet 6 | Geisterrüstung, blaue Flammen | +8 % Lebensraub | Kills heilen 2 % max. LP |
| 18 | Leerenfürst | Gebiet-6-Endboss, **nur Legendär** | Sternenhimmel-Rüstung | +15 % aller Schaden | gegen Bosse: alle 15 s Sog + 300 % |
| 19 | Wellenbrecher | Endlos (Boss-Truhen ab Welle 20) | Wellen, Muscheln, Türkis | +10 % Angriff im Endlos | Endlos: 1 Wiederbelebung pro Lauf (50 % LP) |
| 20 | Königsornat | Meilenstein-Belohnungen | Purpur, Hermelin, Krone | +5 % alle Werte | +10 % Gold, EP und Beute |

### 4.4 Waffen

4 Klassen × 6 Gebiets-Modelle = **24 Waffen** (z. B. Schwert: Holzschwert → Eisenklinge → Säbel des Sultans → Frostzahn → Lavaschneide → Seelenklinge), plus **4 legendäre Unikate**, eins pro Klasse, mit Spezialeffekt, z. B. „Donnerbogen: jeder 5. Pfeil ist ein Blitz“.

Waffen nutzen dieselbe Werte-Formel wie Rüstung (Basisangriff aus der Tabelle in Abschnitt 2), dieselben Seltenheiten, dieselben Maximalstufen und dieselben Zusatzwerte.

### 4.5 Leveln & Kosten

```
Gold pro Stufe = 20 × Kostenfaktor[Seltenheit] × Gebiets-Stufe × Stufe^1,5
Erz  pro Stufe = 2 × Stufe × Gebiets-Stufe
```
Ab Stufe 10 braucht man die **Schmiede** in der Basis. Die maximale Itemstufe ist zusätzlich auf Schmiede-Stufe × 5 begrenzt.

**Zerlegen:** Nicht gebrauchte Items geben 50 % der investierten Ressourcen zurück, plus Erz je nach Seltenheit.

---

## 5. Artefakte

- **100 Artefakte**: 40 Gewöhnlich, 30 Selten, 20 Episch, 10 Legendär. Die vollständige Liste steht in [Artefakte.md](Artefakte.md).
- **Slots:** 3 zu Beginn. Slot 4 kommt mit Artefakt-Werkstatt Stufe 3, Slot 5 mit Heldenstufe 20, Slot 6 mit Heldenstufe 40. Mehr gibt es nie, man muss also Kombinationen planen.
- **Typen:** Angriff, Verteidigung, Lebensraub/Heilung, Element (Feuer, Eis, Blitz, Gift), Krit, Tempo, Beschwörung, Beute/Nutzen, Waffen-spezifisch.
- **Synergien sind gewollt**, z. B. Gletscherherz (einfrieren) + Krone des Frostkönigs (eingefrorene Gegner nehmen mehr Schaden), oder Wolfspfeife + Kriegstrommel (Beschwörungen).
- **Doppelte Artefakte** werden zu Splittern dieses Artefakts.
- **Verbessern:** Stufe 1–10, in der Artefakt-Werkstatt. Zahlenwerte steigen um +10 % des Grundwerts pro Stufe. Zähl-Effekte (Ladungen, Wiederbelebungen, Anzahl Beschwörungen) bekommen bei Stufe 5 und 10 je +1.

| Verbessern auf Stufe | 2 | 3 | 4 | 5 | 6 | 7 | 8 | 9 | 10 |
|---|---|---|---|---|---|---|---|---|---|
| Splitter | 1 | 2 | 3 | 4 | 6 | 8 | 10 | 13 | 16 |
| Gold (× Kostenfaktor) | 100 | 250 | 500 | 900 | 1.500 | 2.400 | 3.600 | 5.200 | 7.500 |

---

## 6. Hauptquartier / Basis

Alle Gebäude haben **Stufe 1–10**. Kein Gebäude darf eine höhere Stufe haben als das **Rathaus**. **Bauen geht sofort**, ohne Bau-Timer; die Zeit-Bremse ist die passive Produktion. Das passt zum Hobbyprojekt: kein künstliches Warten.

| Gebäude | frei ab Rathaus | Funktion |
|---|---|---|
| Rathaus | – | begrenzt die anderen Gebäude; jede Stufe schaltet etwas frei |
| Farm | 1 | Nahrung |
| Sägewerk | 1 | Holz |
| Steinbruch | 1 | Stein |
| Mine | 2 | Erz |
| Markt | 2 | Gold |
| Lager | 1 | Speichergrenze; Offline-Dauer: Stufe 1 = 8 h, Stufe 10 = 24 h |
| Taverne | 1 | Charakter umgestalten; Mahlzeiten (Nahrung → Kampf-Buff für die nächsten 3 Kämpfe, z. B. +10 % LP) |
| Schmiede | 2 | Items über Stufe 10, Zusatzwert neu würfeln (Gold + Erz) |
| Kartenturm | 2 | Stufe n schaltet Gebiet n+1 frei, wenn der Boss des vorigen Gebiets besiegt ist |
| Wellenturm | 3 | schaltet den Endlos-Modus frei; höhere Stufe = Startwelle wählbar (bis 50 % des Rekords) |
| Artefakt-Werkstatt | 3 | Artefakte verbessern; ab Stufe 3 der 4. Artefakt-Slot |
| Trainingsplatz | 4 | dauerhafte Boni pro Stufe: +2 % LP, +2 % Angriff (kostet Nahrung + Gold) |

**Produktion pro Stunde auf Stufe 1** (×1,3 pro Stufe; Stufe 10 ≈ ×10,6):
Nahrung 60 · Holz 60 · Stein 40 · Erz 20 · Gold 50.

**Ausbaukosten:** `Grundkosten × 1,7^(Stufe − 1)`. Die Grundkosten pro Gebäude stehen in `data/buildings.json`; Hauptressourcen sind Holz und Stein, ab Stufe 5 auch Erz.

**Offline:** Beim Öffnen wird die vergangene Zeit berechnet, bis zur Lager-Grenze, und als „Willkommen zurück“-Fenster gezeigt.

### 6.1 Verteidigung der Basis (Wunsch Denis, 03.12.: beides)

Gegner versuchen, die Basis einzunehmen. **Gebäude werden nie zerstört.** Verloren gehen nur gelagerte Ressourcen. So frustriert es nicht.

**Verteidigungsgebäude:**

| Gebäude | Wirkung |
|---|---|
| Palisade/Mauer | Verteidigungswert; im Überfall eine Barriere, die Gegner erst einreißen müssen |
| Tor | Verteidigungswert; im Überfall der Eingang, auf den Gegner zulaufen |
| Wachturm | Verteidigungswert; im Überfall Bogenschütze, schießt automatisch |
| Kaserne | Verteidigungswert; im Überfall 2–4 Soldaten, die mitkämpfen |

**Verteidigungswert** = Summe aus Gebäudestufen × Faktor (Werte in `data/buildings.json`).

**A) Angriffe im Hintergrund:**
- Alle 8 Stunden kommt ein Angriff, auch offline; er wird beim Öffnen nachberechnet.
- Die Angriffsstärke wächst mit der Rathaus-Stufe und mit der Zeit.
- Ist der Verteidigungswert höher, wird der Angriff abgewehrt: kleine Belohnung (Gold).
- Ist er niedriger, wird geplündert: 10–30 % der gelagerten Ressourcen, je nach Unterschied.
- Das Ergebnis steht im „Willkommen zurück“-Fenster.

**B) Überfall zum Selberspielen:**
- Ein **Bedrohungsbalken** im Base-Reiter füllt sich über etwa 24 Stunden.
- Ist er voll, steht ein Überfall an. Man kann ihn jederzeit starten.
- Ein voller Balken zählt bei Angriffen im Hintergrund als zusätzliche Bedrohung (+50 % Stärke). Das ist der Anreiz, den Überfall selbst zu spielen.
- **Ablauf:** 3–5 Wellen Gegner laufen auf das Tor zu. Der Held kämpft wie im Endlos-Modus; Türme schießen, Soldaten kämpfen mit.
- **Sieg:** gute Beute (Ressourcen, Chance auf Artefakt), der Balken wird geleert, 24 Stunden Ruhe vor Angriffen im Hintergrund.
- **Niederlage:** Plünderung wie in A, der Balken wird trotzdem geleert.

---

## 7. Reisen: Welten & Dungeons

Über den Reiter **Reisen** reist man in andere **Welten**; jede Welt hat ihre eigenen **Dungeons**. Es gibt 6 Welten (die „Gebiete“ unten) mit je 10 Dungeons. Dungeon 5 hat einen Mini-Boss, Dungeon 10 den Weltenboss. Ein Dungeon besteht aus 3 kurzen Räumen bzw. Wellen und dauert 1–2 Minuten. Belohnung sind Rüstungsteile, Waffen und Artefakte; je schwerer die Welt, desto besser. Der **Turm der Wellen** (Endlos-Modus) ist ein besonderer Ort auf der Weltkarte.

| # | Gebiet | Look | Gegner | Mini-Boss / Boss | empf. Heldenstufe |
|---|---|---|---|---|---|
| 1 | Sonnenwiese | grüne Hügel, Blumen, Windmühlen | Schleime, Wildschweine, Räuber | Riesenhahn / Räuberhauptmann Grummel | 1–10 |
| 2 | Pilzwald | Riesenpilze, Leuchtsporen | Pilzlinge, Spinnen, Waldgeister | Spinnenkönigin / Der Alte Moosbart (Baumriese) | 10–20 |
| 3 | Wüstenruinen | Sand, Pyramiden, Oasen | Skorpione, Mumien, Sandteufel | Sandwurm / Pharao Ra-Mumbo | 20–30 |
| 4 | Frostgipfel | Schnee, Eishöhlen, Polarlicht | Eiswölfe, Schneemänner, Yetis | Frostgreif / Eiskönigin Brr | 30–40 |
| 5 | Vulkanschmiede | Lava, Ketten, Ambosse | Feuerkobolde, Magmagolems, Salamander | Lavakrake / Drachenschmied Ignatz | 40–50 |
| 6 | Schattenreich | violett, schwebende Inseln, Sterne | Schatten, Geisterritter, Leerenaugen | Seelenhydra / Der Leerenfürst | 50–60 |

**Gegner-Werte in Gebieten:**
```
LP     = 30 × 1,6^(Gebiet − 1) × (1 + 0,08 × (Stage − 1)) × Typfaktor
Angriff = 6 × 1,5^(Gebiet − 1) × (1 + 0,06 × (Stage − 1)) × Typfaktor
Typfaktor: normal 1 · Elite 3 (LP) / 1,5 (Angriff) · Mini-Boss 10 / 2 · Boss 25 / 2,5
```

**Beute-Seltenheit pro Gebiet** (Gewöhnlich / Selten / Episch / Legendär, in %):

| Gebiet | 1 | 2 | 3 | 4 | 5 | 6 |
|---|---|---|---|---|---|---|
| Chancen | 80/18/2/0 | 70/25/5/0 | 60/30/9/1 | 50/33/14/3 | 40/35/20/5 | 30/35/27/8 |

- Bosse garantieren mindestens Selten, beim ersten Sieg mindestens Episch.
- **Seltenheitsglück** verschiebt pro +1 % je 1 Prozentpunkt von Gewöhnlich zur nächsthöheren Stufe.
- **Drops pro Stage:** 1–2 Items, 30 % Chance auf ein Artefakt bzw. Splitter, dazu Gold, Ressourcen und EP.
- **Artefakt-Pool pro Gebiet:** Gebiet 1–2 hauptsächlich Gewöhnlich/Selten. Epische ab Gebiet 3, Legendäre ab Gebiet 4 und aus Endlos-Truhen.

---

## 8. Endlos-Modus

- Freigeschaltet über den Wellenturm (Rathaus 3). Eine eigene runde Arena mit wechselndem Gebiets-Look alle 10 Wellen.
- Man spielt so lange, bis der Held stirbt (oder man abbricht und die Beute behält).
- **Alle 5 Wellen ein Boss**, alle 25 Wellen ein Großboss. Ab Welle 30 bekommen Elite-Gegner Zufalls-Eigenschaften (schnell, Schild, explodiert beim Tod, heilt andere).
- **Kurze Pause nach jedem Boss:** 1 von 3 Lauf-Boni wählen, z. B. +10 % Angriff, Heilung 30 % oder Artefakt-Effekt verstärken. Die Boni gelten nur für diesen Lauf.

**Gegner-Skalierung:**
```
LP(w)      = 30 × 1,085^(w − 1) × Typfaktor
Angriff(w) = 6 × 1,065^(w − 1) × Typfaktor
Anzahl(w)  = min(6 + ⌊w / 2⌋, 30), in 2–3 Schüben pro Welle
Boss (jede 5. Welle): LP × 10, Angriff × 2,5 · Großboss (jede 25.): LP × 25, Angriff × 3
```

**Plausibilitäts-Check:** Welle 50 ≈ 1.600 LP pro normalem Gegner, Welle 100 ≈ 97.000. Ein voll ausgebauter Held (legendäre Waffe Stufe 50, Heldenstufe 60, Artefakte) macht ~350–550 Schaden pro Treffer. Erwartet ist eine spürbare Wand bei **Welle 70–90**; darüber ist der Rekord ein echter Prestige-Wert. Werden diese Annahmen beim Testen falsch, passen wir die Faktoren in `data/balance.json` an.

**Belohnungen:**
- Gold pro Welle: `10 × w^1,3`; dazu EP und Ressourcen
- **Boss-Truhe** alle 5 Wellen: 1 Item + 1 Artefakt bzw. Splitter
- Seltenheit in der Truhe: Legendär = min(15 %, w × 0,15 %), Episch = min(35 %, 5 % + w × 0,4 %), der Rest Selten bzw. Gewöhnlich
- Sets: Wellenbrecher-Teile ab Welle 20
- **Rekord-Bonus:** Wer den eigenen Rekord bricht, bekommt einmalig Gold × 3 für jede neue Welle

**Rekord:** Die höchste Welle wird gespeichert und im Endlos-Bildschirm groß angezeigt, mit Datum und Ausrüstung des Rekordlaufs.

---

## 9. Meilensteine

Eine Übersicht mit Kategorien und Fortschrittsbalken. Jeder Meilenstein hat mehrere Stufen, und jede Stufe gibt eine Belohnung. Die Königsornat-Teile gibt es nur hier.

| Kategorie | Beispiele (Stufen) | Belohnungen |
|---|---|---|
| Endlos | Welle 10 / 25 / 50 / 75 / 100 | Gold, Truhen; Welle 50: Königsornat-Helm |
| Kampf | 100 / 1.000 / 10.000 Gegner besiegt; alle 6 Gebietsbosse | Gold, Splitter |
| Reisen | Gebiet 2–6 erreicht; alle 60 Stages | Truhen, Königsornat-Teil |
| Sammeln | 10 / 25 / 50 / 100 Artefakte entdeckt; erstes Legendäres | Splitter; bei 100: Königsornat-Brust |
| Ausrüstung | erstes komplettes 4er-Set; Item auf Stufe 50; 5 legendäre Teile gleichzeitig | Erz, Gold |
| Basis | Farm Stufe 5 / 10; Rathaus 5 / 10; alle Gebäude Stufe 10 | Ressourcen; Rathaus 10: Königsornat-Schultern |
| Held | Heldenstufe 10 / 20 / 40 / 60; alle 4 Waffenklassen benutzt | Gold, Splitter |

Insgesamt etwa **35 Meilensteine mit ~100 Stufen**, definiert in `data/milestones.json`. Abgeholt wird die Belohnung per Tipp; ein roter Punkt in der Navigation zeigt, dass etwas bereitliegt.

---

## 10. Progression & Balancing (Übersicht)

| Kurve | Formel | Beispielwerte |
|---|---|---|
| EP bis zur nächsten Heldenstufe | `50 × L^1,6` | L1: 50 · L10: 2.000 · L30: 11.500 · L59: 34.000 |
| Itemwert | `Basis × Gebiet × Seltenheit × (1 + 0,08 (Stufe−1))` | Stufe 50 = ×4,9 |
| Item-Leveln (Gold) | `20 × Kostenfaktor × Gebiet × Stufe^1,5` | Gewöhnl., Gebiet 1, Stufe 10: ~630 |
| Gebäude-Produktion | `Basis × 1,3^(Stufe−1)` | Stufe 10: ×10,6 |
| Gebäude-Kosten | `Grundkosten × 1,7^(Stufe−1)` | Stufe 10: ×119 |
| Endlos-Gegner LP | `30 × 1,085^(w−1)` | w10: 63 · w50: 1.600 · w100: 97.000 |

**Zielwerte fürs Tempo** (prüfen wir beim Testen):
- Gebiet 1 in ~1 Stunde
- jedes weitere Gebiet ~2–4 Stunden
- alle Gebiete nach ~20 Stunden Spielzeit
- danach Endlos-Rekordjagd und Legendäre sammeln

**Alle Zahlen stehen in `data/balance.json` und den anderen Datendateien, nicht im Code.** Ein Balancing-Test (siehe Abschnitt 13) simuliert Kämpfe und warnt, wenn Kurven aus dem Ruder laufen.

---

## 11. Bildschirme (Hochformat)

**Grundregel:** Alles, was man oft tippt, liegt im unteren 40 %-Bereich. Oben ist nur Anzeige: Ressourcen, Titel, Lebensbalken.

**Reiter unten** auf allen Haupt-Bildschirmen außer im Kampf (Wunsch Denis, 03.12.):
`[ Held ] [ Reisen ] [ Base ] [ Fortschritt ]`
- **Held:** Rüstung, Waffen, Artefakte, Werte
- **Reisen:** Weltkarte mit Welten, Dungeons und dem Turm der Wellen (Endlos)
- **Base:** Gebäude, Ressourcen, Verteidigung, Bedrohungsbalken
- **Fortschritt:** Meilensteine und Rekorde

**Look der Menüs:** brauner Hintergrund in Holz- und Leder-Optik, Pergament-Fenster, Gold- und Eisen-Akzente, Schrift creme bzw. gold mit dunklem Umriss.

### Start / Hauptmenü
```
┌────────────────────────┐
│      NO NAME (Logo)    │
│                        │
│     [ Held tanzt ]     │
│                        │
│                        │
│   ┌────────────────┐   │
│   │    SPIELEN     │   │  → springt in die Basis
│   └────────────────┘   │
│   [Einstellungen]      │
└────────────────────────┘
```

### Kampf
```
┌────────────────────────┐
│ ♥▓▓▓▓▓▓░░  Welle 23 ⏸  │  oben: nur Anzeige
│ Boss ▓▓▓▓▓▓▓▓▓▓░░░░    │
│                        │
│    👾      👾    👾     │
│        🧍 (Held)       │  Arena
│   👾          👾       │
│                        │
│ [Art.1][Art.2][Art.3]  │  Artefakt-Symbole mit Abklingzeit
│                        │
│   (Joystick-Zone)  (◉) │  ◉ = Fähigkeit
└────────────────────────┘
```

### Held / Inventar
```
┌────────────────────────┐
│ Gold 1.2k  Erz 340     │
│      [Helm]            │
│ [Schul.] 🧍 [Waffe]    │  Held mit Ausrüstung, drehbar
│      [Brust]           │
│ [Hose]      [Schuhe]   │
│ LP 820 · ANG 96 · VER 40│
│ Artefakte: [■][■][■][ ]│
├────────────────────────┤
│ Filter: Alle▾ Sort.▾   │
│ [▣][▣][▣][▣][▣]        │  Itemraster, Rahmen in Seltenheitsfarbe
│ [▣][▣][▣][▣][▣]        │
├────────────────────────┤
│ Basis Karte ⚔ Held Meil│
└────────────────────────┘
```
Tippen auf ein Item öffnet eine Detailkarte von unten: Werte, Vergleich zum ausgerüsteten Teil (grüne/rote Pfeile), Set-Fortschritt, Knöpfe [Ausrüsten] [Leveln] [Zerlegen].

### Basis
```
┌────────────────────────┐
│🌾1.2k 🪵800 🪨500 ⛏120 💰3k│
│                        │
│   🏰 Rathaus 4         │  Draufsicht der Basis,
│ 🌾Farm3   🪵Säge3      │  per Wischen verschiebbar
│ ⚒Schmiede2  🗼Turm2    │
│   ✨Werkstatt1          │
│        [+ Bauplatz]    │
├────────────────────────┤
│ [Alles einsammeln]     │
│ Basis Karte ⚔ Held Meil│
└────────────────────────┘
```
Tippen auf ein Gebäude öffnet ein Fenster von unten: Stufe, Produktion, [Ausbauen: 🪵400 🪨250], Funktion.

### Weltkarte
```
┌────────────────────────┐
│ Weltkarte              │
│   ☠ Schattenreich 🔒   │  Karte scrollt vertikal,
│   🌋 Vulkanschmiede 🔒 │  unten = Start, oben = Ende
│   ❄ Frostgipfel 🔒     │
│   🏜 Wüstenruinen      │
│   🍄 Pilzwald ★★☆      │
│   🌼 Sonnenwiese ★★★   │
├────────────────────────┤
│ Basis Karte ⚔ Held Meil│
└────────────────────────┘
```
Tippen auf ein Gebiet zeigt die Stages 1–10 als Pfad, mit Boss-Symbolen, empfohlener Stufe und möglicher Beute.

### Meilensteine
```
┌────────────────────────┐
│ Meilensteine   23/100  │
│ [Alle][Endlos][Basis]… │  Kategorie-Reiter
│ Welle 50               │
│ ▓▓▓▓▓▓▓░░░ 37/50  🎁   │
│ 10 Artefakte  ✔        │
│ ▓▓▓▓▓▓▓▓▓▓ [Abholen]   │
│ Farm Stufe 5           │
│ ▓▓▓▓▓▓░░░░ 3/5         │
├────────────────────────┤
│ Basis Karte ⚔ Held Meil│
└────────────────────────┘
```

### Charakter-Editor
Oben der Held groß und drehbar. Unten Reiter: [Körper] [Gesicht] [Haare] [Farben]; darunter ein Raster mit Optionen und Farbfeldern. Bestätigen-Knopf unten rechts.

---

## 12. Grafik & Ton

- **Setting:** Mittelalter: Burgen, Holz, Stein, Fackeln, Banner. Menüs in Braun (siehe §11).
- **Stil:** Comic, dicke dunkle Umrisse (3–4 px), kräftige gesättigte Farben, einfache Schatten (eine Schattenstufe), runde freundliche Formen, große Köpfe (etwa 1:3).
- **Farbpalette:** pro Gebiet eine Leitfarbe (grün, türkis, sand, eisblau, orange-rot, violett). Seltenheitsfarben grau, blau, lila, gold überall gleich.
- **„Juice“:** Treffer-Blitze, Schadenszahlen, kleiner Bildschirm-Wackler bei Krits und Bossen, Beute fliegt zum Helden, Vibration (abschaltbar).
- **Grafik-Quelle:** In Phase 0–6 nutzen wir **Platzhalter** (einfache Formen in Seltenheitsfarben), damit Grafik nie bremst. Ab Phase 8 kommen echte Bilder. Mögliche Quellen sind kostenlose Asset-Packs (z. B. CC0-Lizenz), KI-generierte Bilder oder Auftragsarbeit. Die Entscheidung trifft Denis, wenn es soweit ist. Durch das Paper-Doll-System gilt: **ein Bild pro Rüstungsteil und Set**, Einfärbung per Shader.
- **Ton:** kostenlose Effekt-Sounds und eine fröhliche Musikschleife pro Gebiet. Ebenfalls Phase 8.
- **Sprache:** Deutsch. Alle Texte liegen in einer Übersetzungsdatei, damit Englisch später leicht dazukommt.

---

## 13. Technik

| Bereich | Entscheidung | Warum |
|---|---|---|
| Engine | **Godot 4 (aktuelle stabile 4.x), 2D** | kostenlos, ohne Lizenzgebühr, iOS- und Android-Export; Szenen und Skripte als Textdateien, also gut für Git und für Claude bearbeitbar |
| Sprache | GDScript | Teil von Godot, einfach zu lesen, kein Extra-Werkzeug nötig |
| Daten | JSON in `data/` | Werte ändern ohne Code; Denis kann Zahlen selbst anpassen |
| Speichern | JSON-Datei im Gerätespeicher (`user://save.json`) mit Versionsnummer | offline; die Versionsnummer erlaubt, alte Speicherstände nach Updates umzuwandeln |
| Animation | Godot `Skeleton2D` + `AnimationPlayer` | ein Skelett für alle Ausrüstungsteile |
| Einfärbung | Shader (Farbmaske → Primär-/Sekundärfarbe) | frei wählbare Ausrüstungsfarben ohne neue Bilder |
| Tests | GUT (Godot Unit Test) | Formeln, Beute, Speichern und Balancing-Simulation automatisch prüfen |
| Build | GitHub Actions: Tests bei jedem Push; Web-Export wird automatisch auf GitHub Pages veröffentlicht (öffentliches Repo) | Denis spielt jede neue Version sofort in Safari auf dem iPhone (als Symbol auf dem Home-Bildschirm) |
| Plattform | **nur Web**: Safari auf dem iPhone, als Symbol auf dem Home-Bildschirm (Vollbild) | kostenlos, kein Ablauf nach 7 Tagen, jede neue Version ist sofort da. Native iOS- und Android-Apps wären später über Godot-Export möglich, sind aber nicht geplant |

**Verworfen:**
- **Unity:** schwerer, die Szenendateien lassen sich auf GitHub schlecht zusammenführen, und es gab Lizenz-Unsicherheit.
- **Flutter/Flame:** reiner Code ohne visuellen Editor; Denis könnte nichts selbst anschauen oder verschieben.
- **3D statt 2D:** sichtbare Ausrüstung in 3D braucht deutlich mehr Grafik-Arbeit, und der Comic-Look gelingt in 2D leichter.

---

## 14. Projektstruktur (GitHub)

```
no-name/
├── project.godot
├── README.md                 Wie man das Projekt öffnet und testet
├── docs/                     GDD, Artefakte, Pläne
├── data/                     ALLE Spielwerte (JSON)
│   ├── balance.json            Formeln, Faktoren, Kurven
│   ├── armor_sets.json         20 Sets inkl. Boni
│   ├── weapons.json            24 + 4 Waffen
│   ├── artifacts.json          100 Artefakte
│   ├── enemies.json            Gegner-Typen pro Gebiet
│   ├── regions.json            6 Gebiete, Stages, Drop-Tabellen
│   ├── buildings.json          Gebäude, Kosten, Produktion
│   ├── milestones.json         Meilensteine & Belohnungen
│   └── i18n/de.csv             Alle Texte
├── scripts/
│   ├── autoload/               Globale Dienste
│   │   ├── DataDB.gd             lädt data/*
│   │   ├── GameState.gd          aktueller Spielstand
│   │   ├── SaveSystem.gd         speichern/laden/migrieren
│   │   └── Events.gd             Signal-Bus
│   ├── systems/                Reine Logik, ohne Grafik, gut testbar
│   │   ├── Stats.gd  Loot.gd  Leveling.gd  Artifacts.gd
│   │   ├── Economy.gd  WaveDirector.gd  Milestones.gd
│   └── combat/                 Held, Gegner, Projektile, Fähigkeiten
├── scenes/
│   ├── main/  combat/  base/  map/  hero/  ui/  editor/
├── assets/
│   ├── art/ (characters/parts, enemies, ui, fx, regions)
│   ├── audio/  fonts/  shaders/
├── tests/                    GUT-Tests (Formeln, Beute, Speichern, Balancing-Simulation)
└── .github/workflows/        ci.yml (Tests), web.yml (Web-Build → GitHub Pages)
```

**Grundsatz:** Spiellogik (`scripts/systems`) kennt keine Grafik. So lässt sich alles automatisch testen, und Platzhaltergrafik kann später einfach ersetzt werden.

---

## 15. Arbeitsweise zu zweit

| Wer | Aufgaben |
|---|---|
| **Denis** | Entscheidet, was ins Spiel kommt und wie es sich anfühlen soll · testet jede Version auf dem Handy · gibt Feedback („zu schwer“, „Knopf zu klein“) · sucht und wählt Grafik und Sound aus · gibt Pull Requests frei · darf Zahlen in `data/` selbst ändern |
| **Claude** | Schreibt Code, Datendateien und Tests · richtet Repo, Build und CI ein · erklärt jede Änderung in einfachen Worten · baut Platzhaltergrafik · macht Balancing-Vorschläge mit Simulationen |

**Ablauf pro Feature:**
1. Jedes Feature ist ein **GitHub-Issue** mit Checkliste. Die Issues sind auf einem GitHub-Project-Board in den Spalten „Ideen → Als Nächstes → In Arbeit → Testen → Fertig“ sortiert.
2. Claude arbeitet auf einem eigenen Branch (`feature/<name>`) und öffnet einen **Pull Request** mit kurzer Beschreibung: „Was ist neu, was soll Denis testen“.
3. GitHub Actions prüft die Tests und baut eine Web-Vorschau. Denis testet sie in Safari auf dem iPhone.
4. Passt alles, gibt Denis frei und der PR wird gemergt. **`main` ist immer spielbar.**
5. Ideen und Fehler, die Denis beim Spielen findet, landen als neues Issue in „Ideen“.

---

## 16. Umsetzung in Phasen

Jede Phase endet mit einer **spielbaren Version auf dem Handy**.

| Phase | Inhalt | Spielbar danach |
|---|---|---|
| **0 – Fundament** | GitHub-Repo, Godot-Projekt, Ordnerstruktur, Daten laden, Speichern/Laden, CI mit Tests, Web-Build auf GitHub Pages, Symbol auf Denis' Home-Bildschirm | „Hallo No Name“ auf dem iPhone im Vollbild |
| **1 – Kampf-Kern** | Joystick, Auto-Angriff, Schwert, 3 Gegnertypen, Schaden/LP, Endlos-Wellen inkl. Boss alle 5 Wellen, Rekord speichern | Endlos-Modus mit Platzhaltern, Rekord wird gespeichert |
| **1b – Mittelalter-Rahmen** | brauner Mittelalter-Look, Reiter unten (Held · Reisen · Base · Fortschritt) mit Platzhalter-Seiten, Turm der Wellen unter Reisen, Arena in Mittelalter-Optik | Spiel fühlt sich schon wie das fertige an |
| **2 – Beute & Inventar** | Drops, Seltenheiten, 5 Rüstungs-Slots, Waffen-Slot, Inventar-Bildschirm, Leveln, Zerlegen, Werte-Formeln, Set-Boni | Kämpfen → Beute → ausrüsten → stärker werden |
| **3 – Held** | Paper-Doll-Held mit Skelett, sichtbare Ausrüstung, Einfärbung, Charakter-Editor, alle 4 Waffenklassen mit Fähigkeiten, Ausweichen | eigener Held, 4 spielbare Kampfstile |
| **4 – Artefakte** | Artefakt-System, alle 100 Effekte, Slots, Splitter, Verbessern | Build-Planung mit Artefakten |
| **5 – Basis** | Gebäude, Ressourcen, Offline-Produktion, Rathaus-Grenzen, Schmiede, Werkstatt, Taverne, Trainingsplatz, Verteidigung (Angriffe im Hintergrund + spielbarer Überfall) | vollständiger Core Loop ohne Reisen |
| **6 – Reisen** | Weltkarte, 6 Gebiete × 10 Stages, Gegner pro Gebiet, 12 Bosse, Kartenturm, Drop-Tabellen | ganzes Spiel inhaltlich komplett (mit Platzhaltern) |
| **7 – Meilensteine** | Meilenstein-Übersicht, Fortschritt, Belohnungen, Königsornat, Statistik | alle Systeme fertig |
| **8 – Grafik & Ton** | Comic-Grafik einbauen (Held, Sets, Gegner, Gebiete, UI), Effekte, Sound, Musik | schön! |
| **9 – Feinschliff** | Balancing nach Spieltests, Tutorial (erste 5 Minuten), Performance auf älteren Handys, App-Symbol, iOS-Build | „1.0“ für uns und Freunde |

Der Kampf kommt vor der Basis, weil der Kampf entscheidet, ob das Spiel Spaß macht. Das wollen wir früh wissen. Der Endlos-Modus kommt in Phase 1, weil er der einfachste Inhalt ist: eine Arena, keine Karte.

Den **detaillierten Schritt-für-Schritt-Plan** schreiben wir nach Freigabe dieses Dokuments, zunächst für Phase 0 und 1.

---

## 17. Bewusst offen gelassen / Entscheidungen von Claude

Folgendes habe ich festgelegt. Bitte prüfen; alles ist änderbar:
- Bauen ohne Wartezeit
- Artefakte ohne eigenen Knopf
- Set-Boni bei 2 und 4 Teilen
- 6 Gebiete
- Endlos-Wand bei Welle 70–90
- Deutsch als Spielsprache
- Platzhaltergrafik bis Phase 8

Dem Bau überlassen, also beim Umsetzen festgelegt:
- genaue Grundkosten der Gebäude
- Gegner-Verhalten im Detail
- Namen der 24 Waffen
- genaue Werte der Legendären Unikate
- Layout-Feinheiten der Bildschirme
