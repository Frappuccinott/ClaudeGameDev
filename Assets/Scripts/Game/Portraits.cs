using System.Collections.Generic;
using UnityEngine;

namespace StartGate
{
    /// <summary>Çalışanın 3B modelinden yüz fotoğrafı çeker. Kartta gördüğün yüz masadakiyle aynıdır.</summary>
    public static class Portraits
    {
        const int Size = 160;
        static readonly Vector3 Studio = new Vector3(0, -300, 0);     // sahneden uzakta, başka hiçbir şey görünmez
        static readonly Dictionary<EmployeeLook, RenderTexture> cache = new Dictionary<EmployeeLook, RenderTexture>();
        static Camera camera;

        public static Texture Of(EmployeeLook look)
        {
            if (cache.TryGetValue(look, out var photo) && photo != null && photo.IsCreated()) return photo;
            photo = new RenderTexture(Size, Size, 24) { antiAliasing = 4 };
            cache[look] = photo;

            var slot = new GameObject("Portre").transform;
            slot.position = Studio;
            var person = EmployeeFactory.Spawn(look, slot, BodyPose.Stand);
            // Boy ve saç değişir: kadrajı en üst noktaya göre kurarız
            float top = float.MinValue;
            foreach (var r in person.GetComponentsInChildren<Renderer>()) top = Mathf.Max(top, r.bounds.max.y);

            var cam = Camera();
            var face = new Vector3(Studio.x, top - 0.17f, Studio.z);
            cam.transform.position = face + new Vector3(0.45f, 0.06f, 1.5f);
            cam.transform.LookAt(face);
            cam.backgroundColor = Color.Lerp(look.shirt, Color.white, 0.72f);
            cam.targetTexture = photo;
#if UNITY_EDITOR
            bool async = UnityEditor.ShaderUtil.allowAsyncCompilation;   // editörde ilk kare pembe çıkmasın
            UnityEditor.ShaderUtil.allowAsyncCompilation = false;
            cam.Render();
            UnityEditor.ShaderUtil.allowAsyncCompilation = async;
#else
            cam.Render();
#endif
            cam.targetTexture = null;
            slot.gameObject.SetActive(false);
            Object.Destroy(slot.gameObject);
            return photo;
        }

        public static void Clear()
        {
            foreach (var t in cache.Values) if (t != null) t.Release();
            cache.Clear();
        }

        static Camera Camera()
        {
            if (camera != null) return camera;
            camera = new GameObject("Portre kamerası").AddComponent<Camera>();
            camera.enabled = false;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.fieldOfView = 15;
            camera.nearClipPlane = 0.1f;
            camera.farClipPlane = 5;
            var light = new GameObject("Portre ışığı").AddComponent<Light>();
            light.type = LightType.Point;
            light.range = 6;
            light.intensity = 2.5f;
            light.transform.SetParent(camera.transform, false);
            light.transform.localPosition = new Vector3(0.6f, 0.5f, 0);
            return camera;
        }
    }
}
