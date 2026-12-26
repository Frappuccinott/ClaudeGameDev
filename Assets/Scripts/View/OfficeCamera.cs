using UnityEngine;
using UnityEngine.InputSystem;

namespace StartGate
{
    /// <summary>
    /// Software Inc. tarzı kamera: tekerlek yakınlaştırır, sağ tuşla sürükleme kaydırır, Q / E döndürür.
    /// Uzakta bina kapalı görünür; yakınlaşınca dış kabuk gizlenir ve giriş katı açılır.
    /// </summary>
    [RequireComponent(typeof(Camera))]
    public class OfficeCamera : MonoBehaviour
    {
        // Sahneye kaydedilmesin diye const / static: değer değişince herkeste değişir
        static readonly Vector3 OfficeFocus = new Vector3(0, 0.5f, 0);
        static readonly Vector3 StageFocus = new Vector3(6.6f, 0.8f, 9.2f);
        static readonly Vector3 CityFocus = new Vector3(4, 3.5f, 0);
        static readonly Vector3 FloorFocus = new Vector3(4.2f, 0, 2);
        const float OfficeDistance = 21, StageDistance = 23, FloorDistance = 42, CityDistance = 72, MinDistance = 11;
        const float ShellDistance = 44;          // bundan yakında dış kabuk gizli
        const float Pitch = 38, MinYaw = -75, MaxYaw = -15;

        const float DocumentShift = 0.36f;       // Tasarım Belgesi sol yarıyı kaplarken ofis bu kadar ekran sağa kayar

        float yaw = -40, distance, wanted, side;
        Vector3 focus, wantedFocus, pan;
        LayoutSpawner world;

        void Awake()
        {
            GetComponent<Camera>().fieldOfView = 28;
            ShowOffice(true);
        }

        /// <summary>Masalar ve toplantı masası.</summary>
        public void ShowOffice(bool instant = false) => Go(OfficeFocus, OfficeDistance, instant);

        /// <summary>Amfi: Demo Day.</summary>
        public void ShowStage(bool instant = false) => Go(StageFocus, StageDistance, instant);

        /// <summary>Bütün giriş katı: lobi, koridor, ofisler, amfi.</summary>
        public void ShowFloor(bool instant = false) => Go(FloorFocus, FloorDistance, instant);

        /// <summary>Bütün bina ve sokak.</summary>
        public void ShowCity(bool instant = false) => Go(CityFocus, CityDistance, instant);

        void Go(Vector3 f, float d, bool instant)
        {
            wantedFocus = f;
            wanted = d;
            pan = Vector3.zero;
            if (instant) { focus = f; distance = d; Apply(); }
        }

        void LateUpdate()
        {
            var mouse = Mouse.current;
            var keys = Keyboard.current;
            if (mouse != null)
            {
                float s = mouse.scroll.ReadValue().y;
                if (s != 0) wanted = Mathf.Clamp(wanted * (s > 0 ? 0.88f : 1.14f), MinDistance, CityDistance);
                if (mouse.rightButton.isPressed)
                {
                    var d = mouse.delta.ReadValue() * distance * 0.0006f;
                    pan -= Quaternion.Euler(0, yaw, 0) * new Vector3(d.x, 0, d.y);
                    pan = Vector3.ClampMagnitude(pan, 16);
                }
            }
            if (keys != null)
            {
                float turn = (keys.eKey.isPressed ? 1 : 0) - (keys.qKey.isPressed ? 1 : 0);
                yaw = Mathf.Clamp(yaw + turn * 60 * Time.unscaledDeltaTime, MinYaw, MaxYaw);
            }
            float k = 1 - Mathf.Exp(-6 * Time.unscaledDeltaTime);
            distance = Mathf.Lerp(distance, wanted, k);
            focus = Vector3.Lerp(focus, wantedFocus, k);
            var game = GameManager.Instance;
            bool document = game != null && game.State != null && game.State.Phase == Phase.ProjeSec && wantedFocus == OfficeFocus;
            side = Mathf.Lerp(side, document ? DocumentShift : 0, k);
            Apply();
        }

        void Apply()
        {
            var rot = Quaternion.Euler(Pitch, yaw, 0);
            float width = 2 * distance * Mathf.Tan(GetComponent<Camera>().fieldOfView * 0.5f * Mathf.Deg2Rad) * GetComponent<Camera>().aspect;
            transform.SetPositionAndRotation(focus + pan - rot * new Vector3(side * width, 0, distance), rot);
            if (world == null) world = FindAnyObjectByType<LayoutSpawner>();
            if (world != null) world.SetShellVisible(distance > ShellDistance);
        }
    }
}
