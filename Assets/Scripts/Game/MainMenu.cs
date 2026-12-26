using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace StartGate
{
    /// <summary>
    /// Giriş ekranı: solda logo ve tuşlar, arkada kamera StartGate binasının çevresinde döner.
    /// Açıkken GameManager.InMenu doğrudur; Oyuna gir'e basınca ekran kararır ve otobüslü açılış başlar.
    /// </summary>
    public class MainMenu : MonoBehaviour
    {
        const float Left = 48, Width = 420, FadeTime = 0.35f;
        const int WindowWidth = 1280, WindowHeight = 720;

        // Lobideki bloklar, aynı sırayla
        static readonly (string word, Color color)[] Blocks =
        {
            ("CREATE", UISkin.Yellow), ("CODE", UISkin.Teal), ("PLAY", UISkin.Magenta), ("PEOPLE", UISkin.Blue), ("GAMES", UISkin.Purple)
        };

        static readonly Vector2 TopLeft = new Vector2(0, 1);

        GameManager game;
        Transform root;
        GameObject column, main, settings;
        Image curtain;
        Action refresh;                 // ayarların yazı ve renkleri
        bool leaving;

        public void Open(GameManager manager)
        {
            game = manager;
            game.View.Orbit();
            root = UIFactory.CreateCanvas("MenuCanvas", transform, 20);

            // Ekranın yüksekliği değişse de sütun ortada kalır
            var holder = UIFactory.CreateBox("Column", root, Color.clear, new Vector2(0, 0.5f), new Vector2(Left, 0), new Vector2(Width, 480));
            holder.GetComponent<Image>().raycastTarget = false;
            column = holder.gameObject;

            CreateSign(holder);
            main = CreateMain(holder);
            settings = CreateSettings(holder);
            ShowSettings(false);

            var cover = UIFactory.CreateBox("Curtain", root, Color.clear, Vector2.zero, Vector2.zero, Vector2.zero);
            cover.anchorMax = Vector2.one;
            curtain = cover.GetComponent<Image>();
            StartCoroutine(Fade(1, 0));
        }

        void CreateSign(Transform holder)
        {
            var sign = Box(holder, UISkin.Line, 0, 0, Width, 166, 14);
            var logo = new GameObject("Logo", typeof(RawImage)).GetComponent<RawImage>();
            logo.texture = Resources.Load<Texture2D>("UI/startgate-logo");
            logo.raycastTarget = false;
            Place(logo.rectTransform, sign, 24, 22, 372, 372 * 352 / 1536f);

            const float gap = 4;
            float width = (Width - 24 - gap * (Blocks.Length - 1)) / Blocks.Length;
            for (int i = 0; i < Blocks.Length; i++)
            {
                var block = Box(sign, Blocks[i].color, 12 + i * (width + gap), 126, width, 28, 6);
                UIFactory.CreateText(block, Blocks[i].word, 15).color = UISkin.On(Blocks[i].color);
            }
        }

        GameObject CreateMain(Transform holder)
        {
            var body = Panel(holder, 236);
            Key(body, "Oyuna gir", "play_arrow", 12, 12, 390, 84, UISkin.Yellow, Play, 28, 40);
            Key(body, "Ayarlar", "widgets", 12, 104, 390, 56, UISkin.Lite, () => ShowSettings(true), 21, 28);
            Key(body, "Oyundan çık", "close", 12, 168, 390, 56, UISkin.Lite, Quit, 21, 28);
            return body.parent.gameObject;
        }

        GameObject CreateSettings(Transform holder)
        {
            var body = Panel(holder, 296);
            var head = Box(body, UISkin.Blue, 0, 0, Width - 6, 40, 11);
            Box(head, UISkin.Blue, 0, 20, Width - 6, 20, 0);
            UISkin.Icon(head, "widgets", 24, 20, 24, Color.white);
            Label(head, "Ayarlar", 46, 0, 200, 40, 20, Color.white);

            Label(body, "Müzik", 16, 54, 180, 44, 18, UISkin.Ink);
            var music = Key(body, "", null, 272, 54, 130, 44, UISkin.Lite, () => MusicPlayer.Muted = !MusicPlayer.Muted, 17);

            Label(body, "Ses düzeyi", 16, 108, 100, 44, 18, UISkin.Ink);
            Key(body, "", "remove", 128, 108, 44, 44, UISkin.Lite, () => MusicPlayer.Level--);
            var cells = new Image[MusicPlayer.MaxLevel];
            for (int i = 0; i < cells.Length; i++) cells[i] = Box(body, UISkin.Mute, 182 + i * 17, 116, 13, 27, 0).GetComponent<Image>();
            Key(body, "", "add", 358, 108, 44, 44, UISkin.Lite, () => MusicPlayer.Level++);

            Label(body, "Tam ekran", 16, 162, 180, 44, 18, UISkin.Ink);
            var full = Key(body, "", null, 272, 162, 130, 44, UISkin.Lite, ToggleFullScreen, 17);

            Key(body, "Tamam", "check", 12, 228, 390, 56, UISkin.Yellow, () => ShowSettings(false), 21);

            refresh = () =>
            {
                Switch(music, !MusicPlayer.Muted);
                Switch(full, Screen.fullScreen);
                for (int i = 0; i < cells.Length; i++)
                    cells[i].color = i >= MusicPlayer.Level ? UISkin.Mute : MusicPlayer.Muted ? UISkin.Dim : UISkin.Teal;
            };
            return body.parent.gameObject;
        }

        static void Switch(Button button, bool on)
        {
            button.image.color = on ? UISkin.Yellow : UISkin.Lite;
            button.GetComponentInChildren<Text>().text = on ? "Açık" : "Kapalı";
        }

        // Pencereye geçince ekranı kaplayan bir pencere kalmasın, tam ekranda monitörün kendi çözünürlüğü
        static void ToggleFullScreen()
        {
            if (Screen.fullScreen) Screen.SetResolution(WindowWidth, WindowHeight, FullScreenMode.Windowed);
            else Screen.SetResolution(Display.main.systemWidth, Display.main.systemHeight, FullScreenMode.FullScreenWindow);
        }

        public void ShowSettings(bool on)
        {
            main.SetActive(!on);
            settings.SetActive(on);
        }

        public void Play()
        {
            if (!leaving) StartCoroutine(Leave());
        }

        IEnumerator Leave()
        {
            leaving = true;
            curtain.raycastTarget = true;
            yield return Fade(0, 1);
            column.SetActive(false);
            game.LeaveMenu();
            yield return Fade(1, 0);
            Destroy(root.gameObject);
            Destroy(this);
        }

        IEnumerator Fade(float from, float to)
        {
            for (float t = 0; t < 1; t += Mathf.Min(Time.unscaledDeltaTime, 0.05f) / FadeTime)
            {
                SetCurtain(Mathf.Lerp(from, to, t));
                yield return null;
            }
            SetCurtain(to);
            if (!leaving) curtain.raycastTarget = false;
        }

        void SetCurtain(float alpha)
        {
            var c = UISkin.Line;
            c.a = alpha;
            curtain.color = c;
        }

        static void Quit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        void Update()
        {
            if (leaving) return;
            if (settings.activeSelf) refresh();
            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame) ShowSettings(false);
        }

        // ---- Parçalar: koyu çerçeve, gri yüz, basılan tuş. Konum üst sol köşeden, y aşağı doğru ----

        static RectTransform Panel(Transform holder, float height)
        {
            var frame = Box(holder, UISkin.Line, 0, 178, Width, height + 6, 14);
            return Box(frame, UISkin.Face, 3, 3, Width - 6, height, 11);
        }

        static Button Key(Transform parent, string label, string icon, float x, float y, float w, float h, Color color, Action onClick, int size = 20, float iconSize = 26)
        {
            var edge = Box(parent, color, x, y, w, h, 8);
            var button = UIFactory.CreateButton("Key " + label, edge, label, color, TopLeft, Vector2.zero, new Vector2(w, h - 4), onClick);
            UISkin.MakeRound(button, 8);
            button.gameObject.AddComponent<KeyCap>().Init(button.image, edge.GetComponent<Image>());
            var text = button.GetComponentInChildren<Text>();
            text.fontSize = size;
            text.color = UISkin.On(color);
            if (icon == null) return button;
            bool alone = label == "";
            UISkin.Icon(button.transform, icon, alone ? w / 2 : 40, (h - 4) / 2, iconSize, UISkin.On(color));
            if (!alone) { text.alignment = TextAnchor.MiddleLeft; text.rectTransform.offsetMin = new Vector2(76, 0); }
            return button;
        }

        static RectTransform Box(Transform parent, Color color, float x, float y, float w, float h, int radius)
        {
            var box = UIFactory.CreateBox("Box", parent, color, TopLeft, new Vector2(x, -y), new Vector2(w, h));
            if (radius > 0) UISkin.MakeRound(box, radius);
            return box;
        }

        static void Label(Transform parent, string content, float x, float y, float w, float h, int size, Color color)
        {
            var text = UIFactory.CreateText(parent, content, size);
            text.color = color;
            text.alignment = TextAnchor.MiddleLeft;
            Place(text.rectTransform, parent, x, y, w, h);
        }

        static void Place(RectTransform rect, Transform parent, float x, float y, float w, float h)
        {
            rect.SetParent(parent, false);
            rect.anchorMin = rect.anchorMax = rect.pivot = TopLeft;
            rect.anchoredPosition = new Vector2(x, -y);
            rect.sizeDelta = new Vector2(w, h);
        }
    }
}
