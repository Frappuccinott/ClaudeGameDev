using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace StartGate
{
    /// <summary>
    /// Serbest kamera: sol tuşla sürükleme döndürür ve eğer, sağ ya da orta tuşla sürükleme kaydırır, tekerlek yakınlaştırır, Q / E döndürür.
    /// Uzaktan ya da sokağa bakarken bina kapalı görünür; yakınlaştıkça dış kabuk çatıdan aşağı eriyerek kalkar ve giriş katı açılır.
    /// İçeride kameranın önünde kalan duvarlar yere iner, ötekiler yükselir (InteriorWalls).
    /// Kamera dışarıdayken kapıdan biri girerse onunla birlikte içeri girer (FollowInside).
    /// </summary>
    [RequireComponent(typeof(Camera))]
    public class OfficeCamera : MonoBehaviour
    {
        // Sahneye kaydedilmesin diye const / static: değer değişince herkeste değişir
        static readonly Vector3 OfficeFocus = new Vector3(0, 0.5f, 0);
        static readonly Vector3 StageFocus = new Vector3(6.6f, 0.8f, 9.2f);
        static readonly Vector3 CityFocus = new Vector3(4, 3.5f, 0);
        static readonly Vector3 FloorFocus = new Vector3(4.2f, 0, 2);
        const float OfficeDistance = 21, StageDistance = 23, FloorDistance = 42, CityDistance = 72, FollowDistance = 16, MinDistance = 7;
        const float CloseDistance = 66, OpenDistance = 44;   // binaya bakarken dış kabuk bu aralıkta açılır
        const float ShellDistance = 55;          // bundan yakındaysa kamera içeride sayılır
        const float OpenTime = 0.7f;             // sokaktan binaya bakınca kabuğun açılma süresi
        const float HomeYaw = -40, HomePitch = 38, MinPitch = 25, MaxPitch = 85;

        // Açılıştaki otobüs durağı ve yürüyüş
        static readonly Vector3 StopFocus = new Vector3(7, 0.8f, -20.5f);
        const float StopDistance = 21, StopYaw = -115, StreetDistance = 27;

        // Giriş ekranı: binanın çevresinde yavaş tur. Tuşlar solda olduğu için bina sağa kayık durur
        static readonly Vector3 OrbitFocus = new Vector3(4.2f, 4, 2.45f);
        const float OrbitDistance = 58, OrbitSpeed = 7, OrbitShift = 0.16f;

        const float Pace = 6, SlowPace = 1.6f;   // kameranın hedefe yetişme hızı

        // Dış kabuğun kapladığı hacim (startgate_building.py: X0..X1, Y0..Y1, ROOF)
        static readonly Bounds Building = new Bounds(new Vector3(4.2f, 5, 2.45f), new Vector3(17.6f, 10.4f, 21.9f));

        // Bakılan nokta sokağın dışına çıkmasın
        const float WestEnd = -30, EastEnd = 38, SouthEnd = -32, NorthEnd = 28;

        const float ZoomStep = 0.86f, ZoomTime = 0.24f;      // tekerleğin bir tıkı ve kameranın ona yetişme süresi
        const float InsideHeight = 0.5f;         // binanın ortasına bakarken yakınlaşınca bakış zemine iner

        const float DegreesPerScreen = 270;      // imleç ekran yüksekliği kadar gidince
        const float DragThreshold = 10;          // PointerInput ile aynı: altında kalan hareket tıklamadır
        const float DocumentShift = 0.36f;       // Tasarım Belgesi sol yarıyı kaplarken ofis bu kadar ekran sağa kayar

        /// <summary>İsim yazılırken Q / E kamerayı döndürmesin.</summary>
        public bool Typing;

        Camera cam;
        float yaw = HomeYaw, wantedYaw = HomeYaw, pitch = HomePitch, wantedPitch = HomePitch, distance, wanted, side;
        float pace = Pace;
        Vector3 focus, wantedFocus;
        Vector2 pressed;
        bool turnReady, turning, panning, shellVisible, orbiting, scrolled;
        float zoomSpeed, lookingIn;
        PersonBrain followed;
        LayoutSpawner world;

        void Awake()
        {
            cam = GetComponent<Camera>();
            cam.orthographic = false;            // sahnede açık kalırsa tekerlek görüntüyü büyütmez
            cam.fieldOfView = 28;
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

        /// <summary>
        /// Biri kapıdan girince çağrılır. Kamera dışarıdaysa içeri girer ve yerine oturana ya da oyuncu kaydırana kadar onu izler.
        /// Kamera zaten içerideyse oyuncunun baktığı yeri bozmaz.
        /// </summary>
        public void FollowInside(PersonBrain person)
        {
            if (!shellVisible) return;
            Go(FocusOn(person), FollowDistance, false);
            followed = person;
        }

        /// <summary>Açılış: otobüs durağı. Kamera kapının olduğu taraftan bakar.</summary>
        public void ShowStop()
        {
            Go(StopFocus, StopDistance, false);
            wantedYaw = StopYaw;
            wantedPitch = MinPitch;
            pace = SlowPace;
        }

        /// <summary>Açılış: kişiyi sokaktan binaya kadar izler. Kapıdan girince FollowInside devralır.</summary>
        public void Follow(PersonBrain person)
        {
            Go(FocusOn(person), StreetDistance, false);
            followed = person;
            pace = SlowPace;
        }

        /// <summary>Giriş ekranı: kamera başka bir yere gönderilene kadar binanın çevresinde döner, fare ve tuşlar onu oynatmaz.</summary>
        public void Orbit()
        {
            Go(OrbitFocus, OrbitDistance, true);
            pitch = wantedPitch = MinPitch;
            side = OrbitShift;
            orbiting = true;
            Apply(true);
        }

        static Vector3 FocusOn(PersonBrain person) => person.transform.position + Vector3.up * 0.5f;

        void Go(Vector3 f, float d, bool instant)
        {
            followed = null;
            orbiting = false;
            pace = Pace;
            scrolled = false;
            zoomSpeed = 0;
            wantedFocus = f;
            wanted = d;
            wantedYaw = HomeYaw;
            wantedPitch = HomePitch;
            if (instant) { side = 0; focus = f; distance = d; yaw = wantedYaw; pitch = wantedPitch; Apply(true); }
        }

        void LateUpdate()
        {
            if (orbiting)
            {
                yaw = wantedYaw = Mathf.Repeat(yaw + OrbitSpeed * Time.unscaledDeltaTime, 360);
                Apply();
                return;
            }

            if (Mouse.current != null) ReadMouse(Mouse.current);
            var keys = Keyboard.current;
            if (keys != null && !Typing)
                Turn(((keys.eKey.isPressed ? 1 : 0) - (keys.qKey.isPressed ? 1 : 0)) * 60 * Time.unscaledDeltaTime, 0);

            if (followed != null)
            {
                wantedFocus = FocusOn(followed);
                if (followed.Arrived) followed = null;
            }

            float dt = Mathf.Clamp(Time.unscaledDeltaTime, 0.0001f, 0.05f);     // takılan karede kamera sıçramasın
            float k = 1 - Mathf.Exp(-pace * dt);
            // Uzaklığın logaritması yumuşatılır: her uzaklıkta aynı hızda yakınlaşıyor görünür, tıklar tek harekete karışır
            distance = Mathf.Exp(Mathf.SmoothDamp(Mathf.Log(distance), Mathf.Log(wanted), ref zoomSpeed, scrolled ? ZoomTime : 1.4f / pace, Mathf.Infinity, dt));
            focus = Vector3.Lerp(focus, wantedFocus, k);
            yaw = Mathf.LerpAngle(yaw, wantedYaw, k);
            pitch = Mathf.Lerp(pitch, wantedPitch, k);
            var game = GameManager.Instance;
            bool document = game != null && !game.Arriving && game.DocumentOpen && wanted <= ShellDistance;
            side = Mathf.Lerp(side, document ? DocumentShift : 0, k);
            Apply();
        }

        // Sürükleme arayüzün üstünde başlarsa kamera oynamaz, dışarıda başlayıp üstüne gelirse sürer
        void ReadMouse(Mouse mouse)
        {
            bool overUI = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
            var position = mouse.position.ReadValue();
            var delta = mouse.delta.ReadValue();

            float scroll = mouse.scroll.ReadValue().y;
            if (scroll != 0 && !overUI) Zoom(scroll);

            if (mouse.leftButton.wasPressedThisFrame) { turnReady = !overUI; pressed = position; }
            if (!mouse.leftButton.isPressed) turnReady = turning = false;
            else if (turning) Turn(delta.x * DegreesPerScreen / Screen.height, -delta.y * DegreesPerScreen / Screen.height);
            else if (turnReady && (position - pressed).sqrMagnitude > DragThreshold * DragThreshold) turning = true;

            if (mouse.rightButton.wasPressedThisFrame || mouse.middleButton.wasPressedThisFrame) panning = !overUI;
            if (!mouse.rightButton.isPressed && !mouse.middleButton.isPressed) panning = false;
            if (panning && delta != Vector2.zero) Pan(delta);
        }

        // Bir tık ayara göre 1 ya da 120 gelir, dokunmatik yüzeyde kesirli olabilir
        void Zoom(float scroll)
        {
            float notches = Mathf.Clamp(Mathf.Abs(scroll) >= 20 ? scroll / 120 : scroll, -4, 4);
            wanted = Mathf.Clamp(wanted * Mathf.Pow(ZoomStep, notches), MinDistance, CityDistance);
            scrolled = true;
            if (notches > 0 && wanted < OpenDistance && wantedFocus.y > InsideHeight) wantedFocus.y = InsideHeight;
        }

        // Açı hem hedefe hem şimdiki değere eklenir: sürükleme gecikmesin
        void Turn(float yawStep, float pitchStep)
        {
            yaw += yawStep;
            wantedYaw += yawStep;
            float old = wantedPitch;
            wantedPitch = Mathf.Clamp(wantedPitch + pitchStep, MinPitch, MaxPitch);
            pitch = Mathf.Clamp(pitch + wantedPitch - old, MinPitch, MaxPitch);
        }

        // Tutulan zemin imlecin altında kalır
        void Pan(Vector2 delta)
        {
            float perPixel = 2 * distance * Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad) / Screen.height;
            var move = Quaternion.Euler(0, yaw, 0) * new Vector3(-delta.x, 0, -delta.y / Mathf.Sin(pitch * Mathf.Deg2Rad)) * perPixel;
            followed = null;
            focus = InCity(focus + move);
            wantedFocus = InCity(wantedFocus + move);
        }

        static Vector3 InCity(Vector3 p) => new Vector3(Mathf.Clamp(p.x, WestEnd, EastEnd), p.y, Mathf.Clamp(p.z, SouthEnd, NorthEnd));

        void Apply(bool instant = false)
        {
            var rot = Quaternion.Euler(pitch, yaw, 0);
            float width = 2 * distance * Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad) * cam.aspect;
            transform.SetPositionAndRotation(focus - rot * new Vector3(side * width, 0, distance), rot);

            // Kabuğun açıklığı uzaklığa bağlı: tekerlek ne kadar dönerse bina o kadar açılır, geri dönünce kapanır
            float inside = !orbiting && BuildingInTheWay(rot * Vector3.back) ? 1 : 0;
            shellVisible = distance > ShellDistance || inside == 0;
            lookingIn = instant ? inside : Mathf.MoveTowards(lookingIn, inside, Time.unscaledDeltaTime / OpenTime);
            float open = lookingIn * Mathf.InverseLerp(CloseDistance, OpenDistance, distance);

            if (world == null) world = FindAnyObjectByType<LayoutSpawner>();
            if (world == null) return;
            world.OpenShell(open);
            world.LowerWalls(transform.position, instant);
            world.ClearView(transform.position + transform.forward * distance, transform.position, instant);
        }

        // Bakılan nokta binanın içinde ya da arkasında mı?
        bool BuildingInTheWay(Vector3 toCamera) =>
            Building.Contains(focus) || Building.IntersectRay(new Ray(focus, toCamera), out float hit) && hit < distance;
    }
}
