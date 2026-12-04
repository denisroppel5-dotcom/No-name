using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace NoName.EditorTools
{
    /// Rendert 3D-Modelle (KayKit, CC0) aus Assets/ArtSource zu PNG-Bildern mit durchsichtigem Hintergrund.
    /// Aufruf: Unity -batchmode -executeMethod NoName.EditorTools.ModelRenderer.Run -jobs <datei> -out <ordner>
    /// Jede Zeile der Job-Datei: name|modell|breite|höhe|gieren|neigen|ausblenden (Regex, "," statt "|")|animation (optional)
    public static class ModelRenderer
    {
        public static void Run()
        {
            var args = System.Environment.GetCommandLineArgs();
            string Arg(string k) => args.SkipWhile(a => a != k).Skip(1).FirstOrDefault();
            var jobs = File.ReadAllLines(Arg("-jobs")).Where(l => l.Trim() != "" && !l.StartsWith("#")).ToList();
            var outDir = Arg("-out");
            Directory.CreateDirectory(outDir);
            if (args.Contains("-dump"))
            {
                foreach (var j in jobs) Dump(j.Split('|')[1]);
                return;
            }
            var shadowDist = QualitySettings.shadowDistance;
            foreach (var j in jobs) Render(j.Split('|'), outDir);
            QualitySettings.shadowDistance = shadowDist; // nicht in den Projekteinstellungen hängen lassen
        }

        static void Dump(string model)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(model);
            Debug.Log("DUMP " + model + "\n" + string.Join("\n", prefab.GetComponentsInChildren<Transform>(true).Select(t => Path(t) + (t.GetComponent<Renderer>() ? " [R]" : ""))));
            var clips = AssetDatabase.LoadAllAssetsAtPath(model).OfType<AnimationClip>().Where(c => !c.name.StartsWith("__preview")).Select(c => c.name);
            Debug.Log("CLIPS " + model + ": " + string.Join(", ", clips));
        }

        static string Path(Transform t) => t.parent == null ? t.name : Path(t.parent) + "/" + t.name;

        static void Render(string[] f, string outDir)
        {
            var name = f[0];
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(f[1]);
            if (prefab == null)
            {
                Debug.LogError("RENDER fehlt " + f[1]);
                return;
            }
            int w = int.Parse(f[2]), h = int.Parse(f[3]);
            float yaw = float.Parse(f[4], System.Globalization.CultureInfo.InvariantCulture);
            float pitch = float.Parse(f[5], System.Globalization.CultureInfo.InvariantCulture);
            var hide = f.Length > 6 && f[6] != "" ? new System.Text.RegularExpressions.Regex(f[6].Replace(",", "|")) : null;
            var anim = f.Length > 7 ? f[7] : "";

            var go = Object.Instantiate(prefab);
            go.transform.position = Vector3.zero;
            if (anim != "")
            {
                var clip = AssetDatabase.LoadAllAssetsAtPath(f[1]).OfType<AnimationClip>().FirstOrDefault(c => c.name == anim)
                           ?? AssetDatabase.LoadAllAssetsAtPath(f[1]).OfType<AnimationClip>().FirstOrDefault(c => c.name.Contains(anim));
                if (clip != null) clip.SampleAnimation(go, clip.length * 0.25f);
                else Debug.LogWarning("RENDER keine Animation " + anim);
            }
            if (hide != null)
                foreach (var r in go.GetComponentsInChildren<Renderer>(true))
                    if (hide.IsMatch(r.name)) r.enabled = false;

            var rends = go.GetComponentsInChildren<Renderer>().Where(r => r.enabled).ToList();
            foreach (var smr in rends.OfType<SkinnedMeshRenderer>()) smr.updateWhenOffscreen = true;

            var camGo = new GameObject("RenderCam");
            var cam = camGo.AddComponent<Camera>();
            cam.orthographic = true;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0, 0, 0, 0);
            cam.transform.rotation = Quaternion.Euler(pitch, yaw, 0);
            cam.nearClipPlane = 0.01f;
            cam.farClipPlane = 1000;

            // Ausschnitt: alle Ecken der Begrenzung in Kamera-Richtung projizieren
            var b = rends[0].bounds;
            foreach (var r in rends) b.Encapsulate(r.bounds);
            var pts = new List<Vector3>();
            for (var i = 0; i < 8; i++)
                pts.Add(b.center + Vector3.Scale(b.extents, new Vector3((i & 1) == 0 ? -1 : 1, (i & 2) == 0 ? -1 : 1, (i & 4) == 0 ? -1 : 1)));
            var right = cam.transform.right;
            var up = cam.transform.up;
            float minX = pts.Min(p => Vector3.Dot(p, right)), maxX = pts.Max(p => Vector3.Dot(p, right));
            float minY = pts.Min(p => Vector3.Dot(p, up)), maxY = pts.Max(p => Vector3.Dot(p, up));
            var aspect = w / (float)h;
            var halfH = Mathf.Max((maxY - minY) / 2, (maxX - minX) / 2 / aspect) * 1.06f;
            cam.orthographicSize = halfH;
            cam.aspect = aspect;
            var mid = right * ((minX + maxX) / 2) + up * ((minY + maxY) / 2);
            cam.transform.position = mid - cam.transform.forward * (b.extents.magnitude * 4 + 10);

            // Licht: warm von oben links, kühles Aufhelllicht, helle Umgebung
            var key = new GameObject("Key").AddComponent<Light>();
            key.type = LightType.Directional;
            key.intensity = 1.35f;
            key.color = new Color(1f, 0.96f, 0.88f);
            key.transform.rotation = Quaternion.Euler(50, yaw - 40, 0);
            key.shadows = LightShadows.Soft;
            var fill = new GameObject("Fill").AddComponent<Light>();
            fill.type = LightType.Directional;
            fill.intensity = 0.25f;
            fill.color = new Color(0.75f, 0.85f, 1f);
            fill.transform.rotation = Quaternion.Euler(20, yaw + 140, 0);
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.36f, 0.37f, 0.42f);
            QualitySettings.shadowDistance = b.extents.magnitude * 6 + 20;

            const int ss = 2; // doppelt rendern, im Nachgang verkleinern (glatte Kanten)
            var rt = new RenderTexture(w * ss, h * ss, 24, RenderTextureFormat.ARGB32) { antiAliasing = 8 };
            cam.targetTexture = rt;
            cam.Render();
            RenderTexture.active = rt;
            var tex = new Texture2D(w * ss, h * ss, TextureFormat.RGBA32, false);
            tex.ReadPixels(new Rect(0, 0, w * ss, h * ss), 0, 0);
            tex.Apply();
            RenderTexture.active = null;
            File.WriteAllBytes(System.IO.Path.Combine(outDir, name + ".png"), tex.EncodeToPNG());
            Debug.Log("RENDER ok " + name);

            Object.DestroyImmediate(tex);
            cam.targetTexture = null;
            rt.Release();
            Object.DestroyImmediate(go);
            Object.DestroyImmediate(camGo);
            Object.DestroyImmediate(key.gameObject);
            Object.DestroyImmediate(fill.gameObject);
        }
    }
}
