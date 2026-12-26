using System;
using System.Collections;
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

        /// <summary>Yeni oyun başladı: State değişti, olaylara yeniden abone olunmalı.</summary>
        public event Action Restarted;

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
            gameObject.AddComponent<OfficeView>().Init(this);
            gameObject.AddComponent<GameUI>().Init(this);
        }

        // Oyun şehirde açılır, kamera ofise iner
        IEnumerator Start()
        {
            if (View == null) yield break;
            View.ShowCity(true);
            yield return null;                      // yükleme takılması kaydırmayı yutmasın
            yield return new WaitForSeconds(0.8f);
            View.ShowOffice();
        }

        public void NewGame()
        {
            State = new GameState();
            Looks = new TeamLooks(State);
            Design = new GameDesign();
            Paused = false;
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
                if (keys.f3Key.wasPressedThisFrame && !Paused) State.SkipToEvent();
            }
            if (!Paused) State.Tick(Time.deltaTime * Speed);
        }
    }
}
