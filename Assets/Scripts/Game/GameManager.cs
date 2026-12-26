using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace StartGate
{
    /// <summary>
    /// Oyunu başlatır ve zamanı akıtır. Boş bir nesneye eklemek yeter: bina, kamera ve ekranlar yoksa kendisi kurar.
    /// Diğer scriptler paraya GameManager.Instance.State üzerinden ulaşır.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        public GameState State { get; private set; }
        public TeamLooks Looks { get; private set; }
        public GameDesign Design { get; private set; }      // Tasarım Belgesi'nde doldurulan
        public OfficeCamera View { get; private set; }

        /// <summary>İşe alma gibi ekranlar açıkken zaman durur.</summary>
        public bool Paused;
        public int Speed = 1;

        /// <summary>Açılış oynuyor: kurucu daha masasına oturmadı, oyun ekranları gizli.</summary>
        public bool Arriving { get; set; }

        /// <summary>Giriş ekranı açık. Arriving de açıktır, bu yüzden zaman durur ve oyun ekranları gizlidir.</summary>
        public bool InMenu { get; private set; }

        /// <summary>Tasarım Belgesi ekranda: kamera ofisi sağa kaydırır.</summary>
        public bool DocumentOpen { get; set; }

        /// <summary>Yeni oyun başladı: State değişti, olaylara yeniden abone olunmalı.</summary>
        public event Action Restarted;

        Arrival arrival;

        void Awake()
        {
            Instance = this;
            if (FindAnyObjectByType<LayoutSpawner>() == null) new GameObject("Bina").AddComponent<LayoutSpawner>();
            var cam = Camera.main;
            if (cam != null)
            {
                View = cam.GetComponent<OfficeCamera>();
                if (View == null) View = cam.gameObject.AddComponent<OfficeCamera>();
            }
            NewGame();
            var office = gameObject.AddComponent<OfficeView>();
            office.Init(this);
            gameObject.AddComponent<GameUI>().Init(this);
            arrival = gameObject.AddComponent<Arrival>();
            arrival.Init(this, office);
        }

        // Kamera yoksa giriş ekranı da açılış da olmaz, oyun hemen başlar
        void Start()
        {
            if (View == null) return;
            InMenu = true;
            gameObject.AddComponent<MainMenu>().Open(this);
        }

        /// <summary>Giriş ekranındaki Oyuna gir: oyun şehirde açılır, kurucu otobüsle gelir. Yeni oyunda Restarted aynısını yapar.</summary>
        public void LeaveMenu()
        {
            InMenu = false;
            arrival.Begin();
        }

        public void NewGame()
        {
            State = new GameState();
            Looks = new TeamLooks(State);
            Design = new GameDesign();
            Paused = false;
            Arriving = View != null;
            Restarted?.Invoke();
        }

        /// <summary>Sonuç ekranındaki Devam.</summary>
        public void NextProject()
        {
            var next = new GameDesign { Size = Design.Size, Genre = Design.Genre };
            if (next.Genre == State.LastGenre) next.Genre = (Genre)(((int)next.Genre + 1) % GameConfig.Genres.Length); // aynı tür -2 puan
            Design = next;
            State.Continue();
        }

        void Update()
        {
            var keys = Keyboard.current;
            if (keys != null)
            {
                if (keys.f1Key.wasPressedThisFrame) State.CheatMoney();
                if (keys.f2Key.wasPressedThisFrame) State.CheatTeam();
                if (keys.f3Key.wasPressedThisFrame && !Paused && !Arriving && !BuildMode.Placing) State.SkipToEvent();
            }
            if (!Paused && !Arriving && !BuildMode.Placing) State.Tick(Time.deltaTime * Speed);
        }
    }
}
