using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace StartGate
{
    /// <summary>
    /// Yeni oyunun açılışı: otobüs durağa gelir, kurucu iner, StartGate'e girer ve bilgisayarının başına oturur.
    /// Bitince GameManager.Arriving kapanır ve oyun ekranları gelir. Boşluk, Enter, Esc ya da Atla düğmesiyle geçilir.
    /// </summary>
    public class Arrival : MonoBehaviour
    {
        // Eski Büyükdere Caddesi'nin binaya yakın şeridi. Otobüs -x yönüne gider, kapısı kaldırıma bakar
        const float LaneZ = -21.9f, RoadY = -0.27f, WalkY = -0.21f, DoorX = 5.7f;
        const float StopX = DoorX + Bus.DoorAhead, FromX = 38, ToX = -45;
        const float DriveTime = 4.5f, LeaveAcceleration = 4;

        static readonly Vector3 Aboard = new Vector3(DoorX, 0.08f, LaneZ + 0.3f);
        static readonly Vector3 Doorway = new Vector3(DoorX, WalkY, -10.7f);

        GameManager game;
        OfficeView office;
        Bus bus;
        PersonBrain founder;
        GameObject hint;
        Text hintText;
        readonly List<GameObject> movedCars = new List<GameObject>();

        public void Init(GameManager manager, OfficeView view)
        {
            game = manager;
            office = view;
            game.Restarted += Begin;
        }

        /// <summary>Kamera yoksa açılış oynamaz, kurucu masasında başlar.</summary>
        public void Begin()
        {
            if (!game.Arriving) return;
            CreateHint();
            StartCoroutine(Play());
        }

        IEnumerator Play()
        {
            Say("Bugün StartGate'te ilk günün. Otobüsün geliyor.");
            game.View.ShowCity(true);
            ClearLane();
            bus = Bus.Create(transform);
            bus.transform.SetPositionAndRotation(new Vector3(FromX, RoadY, LaneZ), Quaternion.Euler(0, 270, 0));
            yield return null;                          // yükleme takılması hareketi yutmasın
            yield return new WaitForSeconds(0.5f);
            game.View.ShowStop();

            for (float t = 0; t < 1; t += Time.deltaTime / DriveTime)
            {
                MoveBus(Mathf.Lerp(FromX, StopX, 1 - (1 - t) * (1 - t)));
                yield return null;
            }
            MoveBus(StopX);
            bus.DoorOpen = true;
            yield return new WaitForSeconds(0.7f);

            var route = new List<Vector3> { new Vector3(DoorX, 0.08f, LaneZ + 1.3f), new Vector3(DoorX, WalkY, LaneZ + 1.8f), Doorway };
            route.AddRange(OfficePaths.FromStreet);
            founder = office.BringFounder(Aboard, route);
            while (founder.transform.position.z < LaneZ + 4) yield return null;

            Say("Burası StartGate. Ofisin giriş katında, solda.");
            game.View.Follow(founder);
            StartCoroutine(DriveAway());
            while (founder.transform.position.z < OfficeSpots.Walk[1].z) yield return null;
            Say("Bilgisayarının başına geç, ilk oyununu yapacaksın.");
            while (!founder.Arrived) yield return null;
            yield return new WaitForSeconds(1.1f);      // otursun ve yazmaya başlasın
            End();
        }

        IEnumerator DriveAway()
        {
            bus.DoorOpen = false;
            yield return new WaitForSeconds(0.9f);
            float speed = 0;
            while (bus.transform.position.x > ToX)
            {
                speed = Mathf.Min(speed + LeaveAcceleration * Time.deltaTime, 12);
                MoveBus(bus.transform.position.x - speed * Time.deltaTime);
                yield return null;
            }
            RemoveBus();
        }

        void MoveBus(float x) => bus.transform.position = new Vector3(x, RoadY, LaneZ);

        void Update()
        {
            var keys = Keyboard.current;
            if (game == null || !game.Arriving || game.InMenu || keys == null) return;
            if (keys.spaceKey.wasPressedThisFrame || keys.enterKey.wasPressedThisFrame || keys.escapeKey.wasPressedThisFrame) Skip();
        }

        public void Skip()
        {
            if (!game.Arriving) return;
            if (founder == null) founder = office.BringFounder(Aboard, OfficePaths.FromStreet);
            founder.Place(OfficeSpots.Desks[0], PersonBrain.Task.Work);
            End();
        }

        void End()
        {
            StopAllCoroutines();
            RemoveBus();
            Destroy(hint);
            founder = null;
            game.Arriving = false;
            game.View.ShowOffice();
        }

        // Aynı şeritte park eden arabanın içinden geçmesin. Otobüs gidince geri gelir
        void ClearLane()
        {
            var world = FindAnyObjectByType<LayoutSpawner>();
            foreach (Transform t in world.City)
                if (t.name == "Car" && t.gameObject.activeSelf && Mathf.Abs(t.position.z - LaneZ) < 1)
                {
                    t.gameObject.SetActive(false);
                    movedCars.Add(t.gameObject);
                }
        }

        void RemoveBus()
        {
            if (bus != null) Destroy(bus.gameObject);
            bus = null;
            foreach (var car in movedCars) car.SetActive(true);
            movedCars.Clear();
        }

        void Say(string text) => hintText.text = text;

        void CreateHint()
        {
            var root = UIFactory.CreateCanvas("ArrivalCanvas", transform, 10);
            hint = root.gameObject;
            var bottom = new Vector2(0.5f, 0);
            var frame = UIFactory.CreateBox("Hint", root, UISkin.Line, bottom, new Vector2(0, 28), new Vector2(680, 60));
            UISkin.MakeRound(frame, 14);
            UISkin.Icon(frame, "campaign", 34, 30, 30, UISkin.Yellow);
            hintText = UIFactory.CreateText(frame, "", 20);
            hintText.alignment = TextAnchor.MiddleLeft;
            hintText.rectTransform.offsetMin = new Vector2(62, 0);
            hintText.rectTransform.offsetMax = new Vector2(-124, 0);
            var skip = UIFactory.CreateButton("Skip", frame, "Atla", UISkin.Yellow, new Vector2(1, 0.5f), new Vector2(-10, 0), new Vector2(104, 40), Skip);
            skip.GetComponentInChildren<Text>().color = UISkin.Ink;
        }
    }
}
