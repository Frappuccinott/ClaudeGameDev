using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;
using static UISkin;

namespace StartGate
{
    /// <summary>
    /// Bütün oyun ekranları, kodla kurulur. Her tıklamada açık ekran baştan çizilir; üretimdeki çubuklar her karede güncellenir.
    /// Kural hesabı yok: sayılar GameState ve GameDesign'dan okunur.
    /// </summary>
    public class GameUI : MonoBehaviour
    {
        // Renkler ve biçim UISkin'de
        static readonly Color Card = Lite, Edge = Mute, Bar = Mute, Accent = Yellow, Green = Teal, Match = Mint, CodeBlue = Blue, DesignPink = Magenta;
        static readonly CultureInfo Tr = new CultureInfo("tr-TR");
        const float JuryDelay = 0.8f;

        enum Window { Yok, IseAlma, Ekip, Sirketler }

        GameManager game;
        Font font;
        RectTransform canvas, screen;
        Text moneyText, wageText, dateText, fameText, newsText, teamText;
        readonly Image[] energy = new Image[10];
        Button coffeeButton;
        Text coffeeText, musicText;
        Image musicButton;
        RectTransform newsBox;
        readonly Image[] speedButtons = new Image[3];
        readonly List<(Button button, Window window)> tools = new List<(Button, Window)>();
        readonly Dictionary<string, Vector2> moved = new Dictionary<string, Vector2>();   // sürüklenen pencereler yerinde kalsın
        Action live;                    // açık ekranın her kare güncellenen kısmı
        Window window;
        string note = "";               // işe alma cevabı
        string warning;                 // masası olmayan çalışan var
        int juryShown, drawnMoney;
        float juryTime;
        bool reviewed, tipsClosed, dirty = true;
        bool documentOpen, processOpen = true;      // alttaki Proje tuşuyla açılıp kapanan iki pencere
        Button projectButton;
        RawImage projectIcon;
        Text projectText;
        Employee asking;
        List<Employee> gone = new List<Employee>();
        readonly List<string> news = new List<string>();

        GameState S => game.State;

        public void Init(GameManager manager)
        {
            game = manager;
            font = UISkin.Font;
            if (FindAnyObjectByType<EventSystem>() == null) new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));

            var go = new GameObject("GameCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            go.transform.SetParent(transform, false);
            go.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = go.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280, 720);
            scaler.matchWidthOrHeight = 0.5f;
            canvas = (RectTransform)go.transform;

            // Üstte asılı küme: kasa, tarih ve hız, tanınırlık ve enerji
            var hud = Dock(canvas, new Vector2(0.5f, 1), new Vector2(0, 14), 488, 85, Line);
            MakeRound(hud, 14);
            var top = Box(hud, Face, 3, 0, 482, 82);
            MakeRound(top, 12);
            Icon(top, "payments", 24, 31, 26, Ink);
            moneyText = Label(top, "", 40, 16, 94, 30, 23, null, TextAnchor.MiddleRight);
            wageText = Label(top, "", 10, 48, 124, 24, 15, Dim, TextAnchor.MiddleRight);
            Box(top, Mute, 142, 20, 2, 54);
            dateText = Label(top, "", 150, 14, 180, 26, 17, null, TextAnchor.MiddleCenter);
            string[] speeds = { "pause", "play_arrow", "fast_forward" };
            for (int i = 0; i < 3; i++)
            {
                int speed = i == 2 ? 3 : i;
                var b = Btn(top, "", 152 + i * 60, 40, 56, 36, Card, () => game.Speed = speed);
                Icon(b.transform, speeds[i], 28, 16, 28, Ink);
                speedButtons[i] = b.image;
            }
            Box(top, Mute, 340, 20, 2, 54);
            Icon(top, "emoji_events", 360, 30, 22, Ink);
            Label(top, "Tanınırlık", 376, 16, 64, 28, 15, Dim);
            fameText = Label(top, "", 430, 16, 42, 28, 20, null, TextAnchor.MiddleRight);
            Icon(top, "bolt", 360, 60, 22, Ink);
            for (int i = 0; i < 10; i++) energy[i] = Box(top, Teal, 376 + i * 9.6f, 50, 7, 20).GetComponent<Image>();

            // Altta araç grupları. Market ve Düzenle düğmelerini BuildUI koyar
            var team = Tray("Ekip", Blue, 12, 3);
            teamText = Label((RectTransform)team.parent, "", 100, 3, 78, 22, 15, Color.white, TextAnchor.MiddleRight);
            Tool(team, "Ekip", "groups", 0, Window.Ekip);
            Tool(team, "İşe al", "person_add", 1, Window.IseAlma);
            coffeeButton = Key(team, "", "coffee", 121, 5, 54, 52, () => S.BuyCoffee());
            coffeeText = coffeeButton.GetComponentInChildren<Text>();
            Tool(Tray("Piyasa", Magenta, 212, 1), "Şirketler", "apartment", 0, Window.Sirketler);
            Tray("Ofis", Teal, 296, 2);
            projectButton = Key(Tray("Proje", Yellow, 438, 1), "", "description", 5, 5, 54, 52, ToggleProject);
            projectIcon = projectButton.GetComponentInChildren<RawImage>();
            projectText = projectButton.GetComponentInChildren<Text>();
            // Sağ üst köşe: arka plan müziği
            var music = Dock(canvas, Vector2.one, new Vector2(-10, -8), 64, 60, Line);
            MakeRound(music, 10);
            musicButton = Key(music, "", "music_note", 4, 4, 56, 52, () => MusicPlayer.Muted = !MusicPlayer.Muted).image;
            musicText = musicButton.GetComponentInChildren<Text>();
            newsBox = Dock(canvas, Vector2.zero, new Vector2(522, 8), 746, 30, Line);
            MakeRound(newsBox, 8);
            Icon(newsBox, "newspaper", 18, 15, 20, Yellow);
            newsText = Label(newsBox, "", 36, 0, 700, 30, 15, Color.white);
            newsText.verticalOverflow = VerticalWrapMode.Truncate;     // uzun haber tek satıra küçülerek sığsın
            newsText.resizeTextForBestFit = true;
            newsText.resizeTextMinSize = 10;
            newsText.resizeTextMaxSize = 15;

            game.Restarted += Listen;
            Listen();
        }

        void Listen()
        {
            tipsClosed = false;
            news.Clear();
            Portraits.Clear();
            game.Speed = 1;
            window = Window.Yok;
            S.PhaseChanged += OnPhase;
            S.News += n => { news.Add(n); if (news.Count > 2) news.RemoveAt(0); };
            OnPhase(S.Phase);
        }

        void OnPhase(Phase phase)
        {
            dirty = true;
            if (phase == Phase.ProjeSec) { documentOpen = false; processOpen = true; }     // toplantıdan dönünce süreç oyuncunun bıraktığı gibi kalır
            if (phase == Phase.Cikis) { juryShown = 0; juryTime = Time.unscaledTime; }
            if (phase == Phase.Sonuc) { reviewed = false; gone.Clear(); }
            if (phase != Phase.ProjeSec && phase != Phase.Uretim) Open(Window.Yok);
        }

        void Open(Window w)
        {
            window = w;
            note = "";
            game.Paused = w != Window.Yok;
            dirty = true;
        }

        bool ProjectOpen => S.Phase == Phase.ProjeSec ? documentOpen : S.Phase == Phase.Uretim && processOpen;

        void ShowProject(bool on)
        {
            if (S.Phase == Phase.ProjeSec) documentOpen = on; else processOpen = on;
            Open(Window.Yok);
        }

        /// <summary>Alttaki Proje tuşu. Başka bir pencere öndeyse onu kapatıp projeyi öne getirir.</summary>
        void ToggleProject() => ShowProject(!ProjectOpen || window != Window.Yok);

        void Update()
        {
            game.DocumentOpen = documentOpen && !BuildMode.Placing && S.Phase == Phase.ProjeSec;
            canvas.gameObject.SetActive(!game.Arriving);
            if (game.Arriving) return;
            moneyText.text = Money(S.Money);
            wageText.text = S.WagePerDay > 0 ? $"-{S.WagePerDay.ToString("0.0", Tr)} / gün" : "maaş yok";
            dateText.text = S.Date.ToString("d MMMM yyyy", Tr);
            fameText.text = $"{S.Fame:0}";
            teamText.text = $"{S.TeamSize}/{GameConfig.MaxTeam}";
            for (int i = 0; i < 10; i++) energy[i].color = S.Energy > i * 10 ? (S.Energy < 30 ? Red : Teal) : Mute;
            coffeeButton.interactable = S.Phase == Phase.ProjeSec && !S.HasCoffee && S.Money >= GameConfig.CoffeeCost;
            coffeeText.text = S.HasCoffee ? "Var" : $"Kahve {GameConfig.CoffeeCost:0}";
            for (int i = 0; i < 3; i++) speedButtons[i].color = game.Speed == (i == 2 ? 3 : i) ? Accent : Card;
            musicButton.color = MusicPlayer.Muted ? Card : Accent;
            musicText.text = MusicPlayer.Muted ? "Kapalı" : "Müzik";
            bool working = !BuildMode.Placing && (S.Phase == Phase.ProjeSec || S.Phase == Phase.Uretim);
            foreach (var (button, target) in tools) { button.interactable = working; button.image.color = window == target ? Accent : Card; }
            projectButton.interactable = working;
            projectButton.image.color = ProjectOpen && window == Window.Yok ? Accent : Card;
            projectText.text = S.Phase == Phase.ProjeSec ? "Belge" : "Süreç";
            SetIcon(projectIcon, S.Phase == Phase.ProjeSec ? "description" : "trending_up");
            newsBox.gameObject.SetActive(news.Count > 0);
            newsText.text = string.Join("  •  ", news);

            if (S.Phase == Phase.Cikis && juryShown < 3 && Time.unscaledTime - juryTime > JuryDelay) { juryShown++; juryTime = Time.unscaledTime; dirty = true; }

            // İsim yazarken Q / E kamerayı döndürmesin
            var selected = EventSystem.current != null ? EventSystem.current.currentSelectedGameObject : null;
            if (game.View != null) game.View.Typing = selected != null && selected.GetComponent<InputField>() != null;

            // Marketten alışveriş açık belgedeki kalan parayı değiştirir. Üretimde para sürekli akar, orada çubuklar kendisi güncellenir
            int money = Mathf.FloorToInt(S.Money);
            if (money != drawnMoney && (S.Phase == Phase.ProjeSec || window != Window.Yok)) dirty = true;

            string missing = Workplaces.Warning(game);
            if (missing != warning) { warning = missing; dirty = true; }

            if (dirty) Draw();
            if (screen.gameObject.activeSelf == BuildMode.Placing) screen.gameObject.SetActive(!BuildMode.Placing);   // eşya yerleştirirken pencereler ofisi örtmesin
            live?.Invoke();
        }

        void Draw()
        {
            dirty = false;
            drawnMoney = Mathf.FloorToInt(S.Money);
            live = null;
            if (screen != null) { screen.gameObject.SetActive(false); Destroy(screen.gameObject); }
            screen = new GameObject("Screen", typeof(RectTransform)).GetComponent<RectTransform>();
            screen.SetParent(canvas, false);
            screen.anchorMin = Vector2.zero;
            screen.anchorMax = Vector2.one;
            screen.offsetMin = screen.offsetMax = Vector2.zero;

            switch (S.Phase)
            {
                case Phase.ProjeSec: if (documentOpen) DrawDesign(); DrawCalendar(); break;
                case Phase.Uretim: if (processOpen) DrawProduction(); DrawCalendar(); break;
                case Phase.Toplanti: DrawMeeting(); break;
                case Phase.DemoDay: DrawDemoDay(); break;
                case Phase.Cikis: DrawRelease(); break;
                case Phase.Sonuc: DrawResult(); break;
                default: DrawEnd(); break;
            }
            DrawTip();
            if (window == Window.IseAlma) DrawHiring();
            else if (window == Window.Ekip) DrawTeam();
            else if (window == Window.Sirketler) DrawCompanies();
        }

        /// <summary>
        /// İlk oyunda sıradaki adımı söyleyen küçük şerit. X ile kapanır, ikinci oyunda çıkmaz.
        /// Masası olmayan çalışan varsa yerine kırmızı uyarı çıkar, o kapanmaz.
        /// </summary>
        void DrawTip()
        {
            if (S.Phase != Phase.ProjeSec && S.Phase != Phase.Uretim || warning == null && (tipsClosed || S.GamesReleased > 0)) return;
            var tip = Dock(screen, Vector2.zero, new Vector2(522, 44), 662, 46, warning != null ? Red : Line);
            MakeRound(tip, 10);
            if (warning != null)
            {
                Icon(tip, "table_restaurant", 24, 23, 28, Color.white);
                Label(tip, warning, 46, 0, 606, 46, 16, Color.white);
                return;
            }
            Icon(tip, "help", 24, 23, 28, Accent);
            Label(tip, !ProjectOpen ? ClosedTip : S.Phase == Phase.Uretim ? ProductionTip : DesignTip(), 46, 0, 566, 46, 16, Color.white);
            Icon(Btn(tip, "", 620, 8, 32, 31, Red, () => tipsClosed = true).transform, "close", 16, 14, 20, Color.white);
        }

        const string ProductionTip = "İpucu: Kod ve tasarımı ideal çizgisine yaklaştır. Kurucu düğmeleriyle dengeyi değiştir.";

        string ClosedTip => S.Phase == Phase.Uretim ? "İpucu: Süreç penceresi altta. Açmak için Proje grubundaki Süreç tuşuna bas."
            : "İpucu: Yeni oyuna başlamak için alttaki Belge tuşuna bas.";

        string DesignTip()
        {
            var d = game.Design;
            var v = S.Preview(d);
            if (v.Problem != null) return $"İpucu: {v.Problem}. İlk oyun için küçük boyut yeter.";
            if (d.MissingStars > 0) return "İpucu: Türünü seç, sağdan yanında yeşil rozet olan özellikleri işaretle.";
            if (v.GoesBankrupt) return "İpucu: Bu oyun kasayı batırır. Boyutu küçült ya da özellik çıkar.";
            return "İpucu: Oyununun türünü ve özelliklerini seç, sonra Geliştir'e bas.";
        }

        // ---- 1. Tasarım Belgesi ----

        static readonly string[] GenreIcons = { "shield", "explore", "widgets", "sports_soccer", "castle", "gps_fixed" };
        static readonly Color[] GenreColors = { Purple, Teal, Blue, Teal, Yellow, Red };

        void DrawDesign()
        {
            var d = game.Design;
            var v = S.Preview(d);
            var p = Win("Tasarım Belgesi", new Vector2(0, 1), new Vector2(14, -74), 1030, 504, false, Yellow, "description", () => ShowProject(false));

            // Sol: oyunun kendisi
            Label(p, "Oyunun adı", 12, 6, 200, 18, 14, Dim);
            Field(p, d.Name, $"Oyun {S.GamesReleased + 1}", 12, 25, 246, 34, t => d.Name = t);
            Label(p, "Tür", 12, 65, 200, 18, 14, Dim);
            for (int i = 0; i < GameConfig.Genres.Length; i++)
            {
                var g = (Genre)i;
                Key(p, GameConfig.Of(g).Name, GenreIcons[i], 12 + i % 3 * 83, 84 + i / 3 * 74, 80, 70, () => d.Genre = g, d.Genre == g, 34);
            }
            Label(p, "Boyut", 12, 234, 200, 18, 14, Dim);
            for (int i = 0; i < GameConfig.Sizes.Length; i++)
            {
                var s = (GameSize)i;
                var b = Btn(p, "", 12 + i * 83, 253, 80, 82, d.Size == s ? Accent : Card, () => d.Size = s);
                for (int row = 0; row <= i; row++)
                    for (int c = 0; c <= row; c++) Box(b.transform, d.Size == s ? Ink : Dim, 34 - row * 7 + c * 14, 32 - (i - row) * 12, 12, 10);
                Label(b.transform, GameConfig.Of(s).Name, 0, 42, 80, 18, 16, null, TextAnchor.MiddleCenter);
                Label(b.transform, $"{GameConfig.Of(s).MinTeam} kişi", 0, 59, 80, 16, 13, Dim, TextAnchor.MiddleCenter);
            }
            Label(p, "Satış fiyatı", 12, 343, 200, 18, 14, Dim);
            Stepper(p, 362, $"${d.Price:0.##}{(d.PriceStep == 2 ? "  adil" : "")}", d.PriceStep, GameConfig.PriceSteps.Length, n => d.PriceStep = n);
            Label(p, "Çıkış payı", 12, 411, 200, 18, 14, Dim);
            Stepper(p, 430, $"+{d.DateBuffer} gün", Array.IndexOf(GameConfig.DateBuffers, d.DateBuffer), GameConfig.DateBuffers.Length, n => d.DateBuffer = GameConfig.DateBuffers[n]);

            // Orta: ne olacağı
            string[] names = { "Maliyet", "Geliştirme", "Çıkış", "Oyuncu ilgisi" };
            string[] values = { Money(d.Cost), $"{v.Days:0} gün", S.Date.AddDays(v.Days + d.DateBuffer).ToString("d MMMM", Tr), $"%{d.Interest * 100:0}" };
            for (int i = 0; i < 4; i++)
            {
                if (i % 2 == 0) MakeRound(Box(p, Shade, 270, 8 + i * 27, 248, 27), 6);
                Label(p, names[i], 278, 8 + i * 27, 120, 27, 16);
                Label(p, values[i], 390, 8 + i * 27, 120, 27, 18, null, TextAnchor.MiddleRight);
            }
            var ruler = Panel(p, 270, 124, 248, 82, Coal);
            Label(ruler, "Tahmini puan", 10, 4, 120, 22, 15, Face);
            Label(ruler, $"{v.ScoreMin.ToString("0.0", Tr)} - {v.ScoreMax.ToString("0.0", Tr)}", 118, 3, 120, 24, 21, Accent, TextAnchor.MiddleRight);
            MakeRound(Box(ruler, Line, 12, 36, 224, 16), 8);
            float from = Mathf.Clamp(v.ScoreMin, 0, 9.6f), to = Mathf.Clamp(v.ScoreMax, from + 0.4f, 10);
            Box(ruler, v.ScoreMax >= GameConfig.WinScore ? Accent : Mute, 12 + 22.4f * from, 36, 22.4f * (to - from), 16);
            for (int i = 1; i < 10; i++) Box(ruler, Mute, 12 + 22.4f * i, 54, 2, 5);
            Icon(ruler, "flag", 12 + 22.4f * GameConfig.WinScore + 7, 34, 20, Mint);
            Label(ruler, "0", 12, 60, 20, 16, 13, Face);
            Label(ruler, $"{GameConfig.WinScore:0} kazanır", 150, 60, 82, 16, 13, Mint, TextAnchor.MiddleCenter);

            Label(p, "Bu oyunu kim yapacak?", 270, 211, 240, 20, 14, Dim);
            float x = 270;
            foreach (var e in S.Team) { Member(p, x, e.Role, game.Looks.Of(e)); x += 50; }
            int coders = d.RecommendedProgrammers - S.Programmers, artists = d.RecommendedDesigners - S.Designers;
            for (int i = 0; i < coders && x < 510; i++, x += 50) Member(p, x, Role.Programci, null);
            for (int i = 0; i < artists && x < 510; i++, x += 50) Member(p, x, Role.Tasarimci, null);
            Label(p, $"Programcı {Need(S.Programmers, d.RecommendedProgrammers)}", 270, 295, 124, 22, 15);
            Label(p, $"Tasarımcı {Need(S.Designers, d.RecommendedDesigners)}", 394, 295, 124, 22, 15, null, TextAnchor.MiddleRight);

            var rival = S.Market.Upcoming().Find(g => g.Genre == d.Genre);
            string warning = S.LastGenre == d.Genre ? "Aynı türü üst üste yapıyorsun.\nPuan 2 düşer."
                : rival != null ? $"{rival.Company} da {GameConfig.Of(d.Genre).Name} yapıyor.\nÇıkışına {Mathf.Max(0, rival.Day - S.Day):0} gün var." : $"{GameConfig.Of(d.Genre).Name} yapan rakip yok.\nPazar sana kalır.";
            var box = Panel(p, 270, 323, 248, 50, Card);
            Icon(box, "campaign", 22, 25, 28, Magenta);
            Label(box, warning, 42, 0, 202, 50, 14);

            box = Panel(p, 270, 381, 248, 91, Coal);
            Label(box, "Oyun bitince kasada kalan", 12, 6, 226, 20, 15, Face);
            Icon(box, "payments", 30, 56, 34, v.GoesBankrupt ? Rgb(0xFF9A8C) : Accent);
            Label(box, Money(v.MoneyLeft), 56, 30, 120, 50, 40, v.GoesBankrupt ? Rgb(0xFF9A8C) : Accent);
            Label(box, v.GoesBankrupt ? "Batarsın!" : $"şimdi {Money(S.Money)}", 150, 46, 88, 24, 15, Face, TextAnchor.MiddleRight);

            // Sağ: özellik dalları
            var shelf = Panel(p, 528, 8, 490, 432, Coal);
            float left = Branch(shelf, 10, 10, "Oyun tasarımı", "widgets", Yellow);
            Branch(shelf, 10, left + 8, "Ses", "music_note", Blue);
            float right = Branch(shelf, 249, 10, "Grafik", "brush", Magenta);
            right = Branch(shelf, 249, right + 8, "Ağ", "public", Teal);
            GenreTag(shelf, d.Genre, 251, right + 12);
            Label(shelf, "türe uyuyor, ilgiyi artırır", 280, right + 12, 204, 22, 15, Face);
            int stars = 0;
            for (int i = 0; i < GameConfig.Features.Length; i++) if (d.Has((Feature)i)) stars += GameConfig.Of((Feature)i).Stars;
            Label(shelf, $"Toplam {stars}", 251, right + 42, 90, 30, 18, Color.white);
            Icon(shelf, "star", 336, right + 57, 26, Accent);
            Label(shelf, d.MissingStars > 0 ? $"{d.MissingStars} uyumlu yıldız eksik" : "yeterli", 352, right + 42, 130, 30, 15, d.MissingStars > 0 ? Rgb(0xFF9A8C) : Mint, TextAnchor.MiddleRight);

            bool ready = v.Problem == null;
            var go = Btn(p, "", 528, 447, 490, 48, !ready ? Mute : v.GoesBankrupt ? Red : Magenta, () => S.Start(d), ready);
            if (ready) Icon(go.transform, "play_arrow", 186, 22, 34, Color.white);
            Label(go.transform, v.Problem ?? "Geliştir", ready ? 14 : 0, 0, 490, 44, ready ? 26 : 19, ready ? Color.white : Ink, TextAnchor.MiddleCenter);
        }

        void Stepper(Transform p, float y, string value, int step, int count, Action<int> set)
        {
            Icon(Btn(p, "", 12, y, 44, 42, Card, () => set(step - 1), step > 0).transform, "remove", 22, 19, 24, Ink);
            Label(Panel(p, 60, y, 150, 39, Coal), value, 0, 0, 150, 39, 20, Color.white, TextAnchor.MiddleCenter);
            Icon(Btn(p, "", 214, y, 44, 42, Card, () => set(step + 1), step < count - 1).transform, "add", 22, 19, 24, Ink);
        }

        /// <summary>Ekipten biri ya da kırmızı boş yer. Boş yere tıklayınca işe alma açılır.</summary>
        void Member(Transform p, float x, Role r, EmployeeLook look)
        {
            var color = look == null ? Red : r == Role.Programci ? Blue : Magenta;
            var card = Panel(p, x, 232, 47, 62, color);
            if (look != null) Photo(card, look, 2, 2, 43);
            else
            {
                var b = Btn(card, "", 2, 2, 43, 43, Card, () => { role = r; Open(Window.IseAlma); });
                Icon(b.transform, "person_add", 21, 20, 26, Red);
            }
            Icon(card, r == Role.Programci ? "code" : "brush", 23.5f, 53, 15, Color.white);
        }

        /// <summary>Bir özellik dalı, zorluk yıldızlarına göre ayrılmış. Altının y değerini döner.</summary>
        float Branch(Transform shelf, float x, float y, string group, string icon, Color color)
        {
            var d = game.Design;
            var tiers = new SortedDictionary<int, List<Feature>>();
            int rows = 0;
            for (int i = 0; i < GameConfig.Features.Length; i++)
            {
                var info = GameConfig.Of((Feature)i);
                if (info.Group != group) continue;
                if (!tiers.TryGetValue(info.Stars, out var list)) tiers[info.Stars] = list = new List<Feature>();
                list.Add((Feature)i);
                rows++;
            }
            float h = 38 + tiers.Count * 24 + rows * 36 + 6;
            var k = Panel(shelf, x, y, 231, h, Face);
            Head(k, group, icon, color, 231, 38, 20);
            float at = 38;
            foreach (var tier in tiers)
            {
                Box(k, Shade, 0, at, 231, 24);
                for (int i = 0; i < tier.Key; i++) Icon(k, "star", 115 + (i - (tier.Key - 1) / 2f) * 22, at + 12, 18, Rgb(0x8A6500));
                at += 24;
                foreach (var f in tier.Value)
                {
                    bool on = d.Has(f);
                    var row = Box(k, on ? Card : Face, 4, at + 2, 223, 32);
                    MakeRound(row, 6);
                    Click(row, () => d.Set(f, !on));
                    MakeRound(Box(row, Mute, 6, 5, 22, 22), 11);
                    MakeRound(Box(row, on ? Accent : Card, 8, 7, 18, 18), 9);
                    if (on) Icon(row, "check", 17, 16, 18, Ink);
                    Label(row, GameConfig.Of(f).Name, 36, 0, 158, 32, 17);
                    if (d.Matches(f)) GenreTag(row, d.Genre, 195, 5);
                    at += 36;
                }
            }
            return y + h;
        }

        static void GenreTag(Transform p, Genre g, float x, float y)
        {
            var tag = Box(p, Teal, x, y, 22, 22);
            MakeRound(tag, 5);
            Icon(tag, GenreIcons[(int)g], 11, 11, 17, Color.white);
        }

        static string Need(int have, int want) => Tint($"{have}/{want}", have != want);

        /// <summary>Sağ kenardan çıkan kartlar: çıkışı yaklaşan rakip kartı dolar.</summary>
        void DrawCalendar()
        {
            float y = 74;
            if (S.Phase == Phase.Uretim)
            {
                var pr = S.Project;
                var mine = Side(y, 248, 74, Yellow, Mint, out var done);
                Icon(mine, GenreIcons[(int)pr.Design.Genre], 28, 40, 32, Ink);
                Label(mine, pr.Design.Name, 52, 12, 126, 26, 19);
                Label(mine, "Geliştiriliyor", 52, 38, 126, 20, 15, Dim);
                var percent = Label(mine, "", 172, 18, 64, 36, 26, null, TextAnchor.MiddleRight);
                live += () => { done.sizeDelta = new Vector2(248 * pr.Progress, 74); percent.text = $"%{pr.Progress * 100:0}"; };
                y += 82;
            }
            if (!GameConfig.RivalsEnabled) return;
            var genre = S.Phase == Phase.Uretim ? S.Project.Design.Genre : game.Design.Genre;
            foreach (var g in S.Market.Upcoming())
            {
                var c = Side(y, 214, 54, GenreColors[(int)g.Genre], Mute, out var fill);
                Icon(c, GenreIcons[(int)g.Genre], 24, 30, 26, g.Genre == genre ? Red : Ink);
                Label(c, g.Company, 44, 9, 116, 20, 16);
                Label(c, $"{Tint(GameConfig.Of(g.Genre).Name, g.Genre == genre)}, {GameConfig.Of(g.Size).Name}", 44, 29, 116, 18, 13, Dim);
                var days = Label(c, "", 158, 8, 46, 24, 21, null, TextAnchor.MiddleRight);
                Label(c, "gün", 158, 30, 46, 16, 13, Dim, TextAnchor.MiddleRight);
                float total = GameConfig.Of(g.Size).RivalDays;
                live += () =>
                {
                    float rest = Mathf.Max(0, g.Day - S.Day);
                    days.text = $"{rest:0}";
                    fill.sizeDelta = new Vector2(214 * Mathf.Clamp01(1 - rest / total), 54);
                };
                y += 60;
            }
        }

        /// <summary>Sağ kenara yapışık kart. fill soldan dolan zemini.</summary>
        RectTransform Side(float y, float w, float h, Color color, Color fillColor, out RectTransform fill)
        {
            var frame = Dock(screen, Vector2.one, new Vector2(8, -y), w + 11, h, Line);
            MakeRound(frame, 10);
            var c = Box(frame, Face, 3, 3, w + 8, h - 6);
            MakeRound(c, 8);
            c.gameObject.AddComponent<Mask>();
            fill = Box(c, fillColor, 0, 0, 0, h);
            Box(c, color, 0, 0, w + 8, 5);
            return c;
        }

        // ---- 2. Üretim ----

        void DrawProduction()
        {
            var pr = S.Project;
            var p = Win($"{pr.Design.Name}, {pr.Design.SizeInfo.Name}", new Vector2(0.5f, 0), new Vector2(-116, 100), 990, 174, false, Yellow, GenreIcons[(int)pr.Design.Genre], () => ShowProject(false), "remove");
            var info = Label(p.parent, "", 350, 3, 592, 34, 16, Ink, TextAnchor.MiddleRight);
            const float left = 16, width = 768;

            // Yol: toplantı ve Demo Day üstte, kampanyalar açıldıkları noktada altta
            MakeRound(Box(p, Line, left, 34, width, 22), 11);
            var progress = Gauge(p, left + 4, 38, width - 8, 14, Teal);
            progress.transform.parent.GetComponent<Image>().color = Line;
            foreach (float m in pr.Design.SizeInfo.Meetings) Pin(p, "groups", "Toplantı", left + width * m, Ink, Yellow, false);
            Pin(p, "mic", "Demo Day", left + width - 16, Magenta, Color.white, true);

            for (int i = 0; i < GameConfig.Campaigns.Length && GameConfig.CampaignsEnabled; i++)
            {
                int k = i;
                var c = GameConfig.Campaigns[k];
                float at = left + width * c.OpensAt;
                Box(p, Ink, at - 1, 54, 3, 12);
                var b = Btn(p, "", at - 86, 64, 172, 44, Card, () => S.RunCampaign(k));
                string[] icons = { "article", "movie", "newspaper" };
                var icon = Icon(b.transform, "lock", 22, 20, 26, Ink);
                var t = Label(b.transform, "", 42, 0, 126, 41, 15);
                live += () =>
                {
                    bool can = S.CanRunCampaign(k), risky = can && S.CampaignIsRisky(k), done = pr.Campaigns[k];
                    b.interactable = can;
                    b.image.color = done ? Match : risky ? Red : can ? Accent : Card;
                    t.color = icon.color = risky ? Color.white : Ink;
                    SetIcon(icon, done ? "check" : pr.Progress < c.OpensAt ? "lock" : icons[k]);
                    t.text = c.Name + "\n<size=13>" + (done ? "yapıldı" : pr.Progress < c.OpensAt ? $"%{c.OpensAt * 100:0}'de açılır"
                        : $"{S.CampaignCost(k):0} para, ilgi +{c.Hype:0}{(risky ? ", batırır!" : "")}") + "</size>";
                };
            }

            Icon(p, "code", 28, 142, 24, CodeBlue);
            var codeText = Label(p, "", 42, 128, 34, 28, 20, CodeBlue);
            var balance = Gauge(p, 80, 131, 372, 22, CodeBlue);
            balance.transform.parent.GetComponent<Image>().color = DesignPink;
            float ideal = 372 * pr.Design.IdealCodeRatio;
            Box(balance.transform.parent, Line, ideal - 2.5f, -6, 5, 34);
            Label(balance.transform.parent, "ideal", ideal + 8, 0, 50, 22, 14, Color.white);
            var artText = Label(p, "", 456, 128, 34, 28, 20, DesignPink, TextAnchor.MiddleRight);
            Icon(p, "brush", 504, 142, 24, DesignPink);

            Label(p, "Kurucu", 530, 128, 60, 28, 15, Dim);
            string[] focus = { "Karma", "Kod", "Tasarım" }, focusIcons = { "auto_fix_high", "code", "brush" };
            for (int i = 0; i < 3; i++)
            {
                var f = (Focus)i;
                Key(p, focus[i], focusIcons[i], 586 + i * 66, 116, 63, 52, () => S.Focus = f, S.Focus == f, 24);
            }

            // Çalışanların yüzleri, altında moral çubuğu
            Photo(p, game.Looks.Founder, 802, 10, 56);
            for (int i = 0; i < S.Team.Count; i++)
            {
                var e = S.Team[i];
                float x = 802 + (i + 1) % 3 * 60, y = 10 + (i + 1) / 3 * 78;
                Photo(p, game.Looks.Of(e), x, y, 56);
                var morale = Gauge(p, x, y + 59, 56, 6, Green);
                live += () => { morale.fillAmount = e.Morale / 100f; morale.color = e.Unhappy ? Red : Green; };
            }

            live += () =>
            {
                if (S.Phase != Phase.Uretim) return;
                progress.fillAmount = pr.Progress;
                codeText.text = $"{pr.CodeRatio * 100:0}";
                artText.text = $"{100 - pr.CodeRatio * 100:0}";
                balance.fillAmount = pr.CodeRatio;
                float end = S.MoneyAtFinish;
                info.text = $"İlgi <b>{pr.Hype:0}</b>     Söz <b>{new DateTime(2027, 1, 1).AddDays(pr.PromisedDay).ToString("d MMM", Tr)}</b>     Sonunda para <b>{Tint(Money(end), end < 0)}</b>";
            };
        }

        /// <summary>Üretim yolunun üstündeki işaret.</summary>
        void Pin(Transform p, string icon, string text, float x, Color back, Color front, bool textOnLeft)
        {
            Box(p, Ink, x - 1, 26, 3, 12);
            var pin = Box(p, back, x - 15, 4, 30, 25);
            MakeRound(pin, 6);
            Icon(pin, icon, 15, 12.5f, 20, front);
            Label(p, text, textOnLeft ? x - 100 : x + 20, 4, 80, 25, 15, null, textOnLeft ? TextAnchor.MiddleRight : TextAnchor.MiddleLeft);
        }

        // ---- 3. Toplantı, Demo Day ----

        void DrawMeeting()
        {
            var p = Win("Toplantı: sırada ne var?", new Vector2(0.5f, 0), new Vector2(0, 100), 760, 140, false, Blue, "groups");
            float goal = S.Project.Design.IdealCodeRatio;
            Label(p, $"Kod oranı %{S.Project.CodeRatio * 100:0}, ideal %{goal * 100:0}", 0, 6, 760, 22, 14, Dim, TextAnchor.MiddleCenter);
            string sprint = $"+%{GameConfig.SprintRate * 100:0}";
            Btn(p, $"<b>Teknik sprint</b>\n{sprint} kod", 20, 34, 230, 92, CodeBlue, () => S.ChooseMeeting(MeetingCard.TeknikSprint));
            Btn(p, $"<b>Tasarım sprinti</b>\n{sprint} tasarım", 265, 34, 230, 92, DesignPink, () => S.ChooseMeeting(MeetingCard.TasarimSprinti));
            Btn(p, $"<b>Mola</b>\nEnerji +{GameConfig.BreakEnergy:0}", 510, 34, 230, 92, Green, () => S.ChooseMeeting(MeetingCard.Mola));
        }

        void DrawDemoDay()
        {
            var p = Win($"Demo Day: {S.Project.Design.Name}", new Vector2(0.5f, 0), new Vector2(0, 100), 620, 126, false, Magenta, "mic");
            Label(p, "Jüriye nasıl sunuyorsun?", 0, 6, 620, 22, 14, Dim, TextAnchor.MiddleCenter);
            Btn(p, $"<b>Güvenli</b>\nPuan en çok ±{GameConfig.SafeLuck:0.0} oynar", 20, 34, 280, 78, Green, () => S.Present(Pitch.Guvenli));
            Btn(p, $"<b>Cesur</b>\nPuan en çok ±{GameConfig.BoldLuck:0} oynar", 320, 34, 280, 78, Red, () => S.Present(Pitch.Cesur));
        }

        // ---- 4. Çıkış ve sonuç ----

        void DrawRelease()
        {
            var pr = S.Project;
            var p = Win("Jüri puanları", new Vector2(0.5f, 0), new Vector2(0, 100), 820, juryShown < 3 ? 122 : 270, false, Magenta, "mic");
            var jury = GetComponent<OfficeView>().Jury;
            for (int i = 0; i < 3; i++)
            {
                var c = Panel(p, 110 + i * 205, 8, 190, 76);
                Photo(c, jury[i], 4, 4, 68);
                Label(c, $"<size=30><b>{(i < juryShown ? pr.Jury[i].ToString("0.0", Tr) : "?")}</b></size>\nJüri {i + 1}", 76, 0, 110, 76, 13, null, TextAnchor.MiddleCenter);
            }
            if (juryShown < 3) { Label(p, "Jüri puanlıyor...", 0, 90, 820, 26, 14, Dim, TextAnchor.MiddleCenter); return; }

            Label(p, $"Puan <b>{pr.Score.ToString("0.0", Tr)}</b>, ilgi {pr.Hype:0}. Ne zaman çıkaralım?", 0, 90, 820, 28, 17, null, TextAnchor.MiddleCenter);
            string[] names = { "Hemen çıkar", "Söz verilen gün", "Ertele" };
            for (int i = 0; i < 3; i++)
            {
                var choice = (ReleaseChoice)i;
                var r = S.PreviewRelease(choice);
                string text = r.Available
                    ? $"<b>{names[i]}</b>\n{r.Day - S.Day:0} gün bekle, maaş {r.Wage:0}\nPazar payı %{r.Share * 100:0}, iade %{r.Refund * 100:0}\nTahmini gelir <b>{Money(r.Income)}</b>"
                    : $"<b>{names[i]}</b>\n{(choice == ReleaseChoice.SozVerilenGun && pr.PromisedDay <= S.Day ? "Tarih geçti" : "Maaşlara para yetmez")}";
                Btn(p, text, 16 + i * 265, 122, 258, 134, Card, () => S.Release(choice), r.Available, 14);
            }
        }

        void DrawResult()
        {
            if (!reviewed) { reviewed = true; asking = S.ReviewTeam(); if (asking == null) Leavers(); }
            var pr = S.Project;
            var r = S.LastRelease;
            var p = Win("Çıkış sonucu", new Vector2(0.5f, 0.5f), Vector2.zero, 560, 390, false, Yellow, "emoji_events");
            Label(p, $"<b>{pr.Design.Name}</b> çıktı!", 0, 14, 560, 36, 24, null, TextAnchor.MiddleCenter);
            Label(p, $"<size=44><b>{pr.Score.ToString("0.0", Tr)}</b></size> / 10", 0, 54, 560, 60, 18, pr.Score >= GameConfig.WinScore ? Green : pr.Score < 5 ? Red : Ink, TextAnchor.MiddleCenter);
            Label(p, $"Satılan kopya\nPazar payı\nİade oranı\nGelir\nKasada", 110, 124, 180, 130, 17, Dim);
            Label(p, $"{r.Copies.ToString("N0", Tr)}\n%{r.Share * 100:0}\n%{r.Refund * 100:0}\n<b>+{Money(r.Income)}</b>\n<b>{Money(S.Money)}</b>", 290, 124, 160, 130, 17, null, TextAnchor.MiddleRight);

            if (asking != null)
            {
                Label(p, $"<b>{asking.Name}</b> zam istiyor: {asking.Wage:0.00} yerine <b>{asking.Wage + asking.RaiseAsk:0.00}</b> / gün", 150, 262, 400, 56, 16);
                Photo(p, game.Looks.Of(asking), 82, 262, 56);
                Btn(p, "Kabul et", 90, 326, 180, 48, Green, () => Answer(true));
                Btn(p, "Reddet", 290, 326, 180, 48, Red, () => Answer(false));
                return;
            }
            if (gone.Count > 0) Label(p, Tint(string.Join(", ", gone.ConvertAll(e => e.Name)) + " ekipten ayrıldı", true), 0, 270, 560, 40, 16, null, TextAnchor.MiddleCenter);
            Btn(p, "Devam", 190, 326, 180, 48, Accent, game.NextProject);
        }

        void Answer(bool yes) { S.AnswerRaise(asking, yes); asking = null; Leavers(); }

        void Leavers()
        {
            gone = S.RemoveLeavers();
            if (gone.Count > 0) GetComponent<OfficeView>().Refresh();
        }

        void DrawEnd()
        {
            bool won = S.Phase == Phase.Kazandi;
            var p = Win(won ? "StartGate Postası: özel sayı" : "StartGate Postası", new Vector2(0.5f, 0.5f), Vector2.zero, 640, 466, false, Yellow, "newspaper");
            Label(p, won ? "<b>StartGate'in yıldızı oldunuz!</b>" : "<b>Para bitti</b>", 0, 16, 640, 40, 28, won ? Green : Red, TextAnchor.MiddleCenter);
            Label(p, won ? $"{S.Project.Design.Name} jüriden {S.Project.Score.ToString("0.0", Tr)} aldı. Kasada {S.PlayerRank}. sıradasınız."
                         : "Maaşları ödeyemediniz. Kalan parayı kontrol edip daha küçük bir oyunla dene.", 0, 56, 640, 30, 15, Dim, TextAnchor.MiddleCenter);
            Table(p, 30, 100);
            Btn(p, "Tekrar oyna", 220, 404, 200, 48, Accent, game.NewGame);
        }

        // ---- Pencereler ----

        void DrawHiring()
        {
            S.OpenHiring(role);
            var p = Win("İşe alma", new Vector2(0.5f, 0.5f), new Vector2(0, 14), 900, 492, true, Blue, "person_add");
            for (int i = 0; i < 2; i++)
            {
                var r = i == 0 ? Role.Programci : Role.Tasarimci;
                var tab = Btn(p, r == Role.Programci ? "Programcı" : "Tasarımcı", 12 + i * 142, 8, 138, 38, role == r ? Accent : Card, () => { role = r; note = ""; });
                Icon(tab.transform, r == Role.Programci ? "code" : "brush", 20, 17, 20, Ink);
            }
            var again = Btn(p, $"Yenile {TeamConfig.RerollCost:0}", 748, 8, 140, 38, Card, () => { note = ""; S.RerollCandidates(); }, S.Money >= TeamConfig.RerollCost);
            Icon(again.transform, "refresh", 20, 17, 20, Ink);

            string[] offers = { "Düşük teklif", "İstediği", "Cömert" }, offerIcons = { "trending_up", "check", "favorite" };
            Color[] offerColors = { Shade, Accent, Teal };
            string[] wishIcons = { "coffee", "favorite", "emoji_events" };
            for (int i = 0; i < S.Candidates.Count; i++)
            {
                var c = S.Candidates[i];
                var look = game.Looks.Of(c);
                var k = Panel(p, 12 + i * 296, 54, 284, 380, Card);
                MakeRound(Box(k, Yellow, 0, 0, 284, 112), 8);
                Photo(k, look, 92, 4, 100);
                Box(k, Coal, 0, 98, 284, 34);
                Label(k, $"{look.name}, {c.Age}", 12, 98, 190, 34, 20, Color.white);
                for (int st = 0; st < c.Skill; st++) Icon(k, "star", 268 - st * 22, 115, 20, Accent);
                Icon(k, "speed", 24, 148, 24, Ink);
                Label(k, "Hız", 42, 136, 40, 24, 16, Dim);
                Gauge(k, 84, 141, 136, 14, Teal).fillAmount = c.Speed / 1.4f;
                Label(k, "x" + c.Speed.ToString("0.00", Tr), 222, 136, 52, 24, 16, null, TextAnchor.MiddleRight);
                Icon(k, wishIcons[(int)c.Wish], 24, 174, 22, Magenta);
                Label(k, "İsteği", 42, 162, 46, 24, 16, Dim);
                Label(k, TeamConfig.WishNames[(int)c.Wish], 86, 162, 190, 24, 17);
                Label(k, c.Trait, 12, 188, 260, 20, 16, Magenta);
                var about = Label(k, c.TraitDescription, 12, 208, 262, 18, 13, Dim);
                about.verticalOverflow = VerticalWrapMode.Truncate;     // uzun cümle tek satıra küçülerek sığsın
                about.resizeTextForBestFit = true;
                about.resizeTextMinSize = 9;
                about.resizeTextMaxSize = 13;
                for (int o = 0; o < 3; o++)
                {
                    var offer = (Offer)o;
                    var b = Btn(k, "", 10, 232 + o * 48, 264, 44, offerColors[o], () => Hire(c, offer), S.CanHire && !(offer == Offer.Dusuk && c.InsistsOnWage));
                    var ink = On(offerColors[o]);
                    var icon = Icon(b.transform, offerIcons[o], 22, 20, 22, ink);
                    if (o == 0) icon.rectTransform.localScale = new Vector3(1, -1, 1);      // düşen ok
                    Label(b.transform, offers[o], 42, 0, 120, 41, 18, ink);
                    Label(b.transform, $"{c.WageFor(offer).ToString("0.00", Tr)} <size=14>/ gün</size>", 140, 0, 114, 41, 21, ink, TextAnchor.MiddleRight);
                }
            }
            if (S.Candidates.Count == 0) Label(p, "Aday kalmadı, yeni adaylar iste.", 0, 200, 900, 40, 20, Dim, TextAnchor.MiddleCenter);

            string state = S.TeamSize >= GameConfig.MaxTeam ? "Ofis dolu" : S.Money < GameConfig.HireCost ? $"İşe almak {GameConfig.HireCost:0}, para yetmiyor"
                : $"İşe alma {GameConfig.HireCost:0}. Sonra kalan para: <b>{Money(S.Money - GameConfig.HireCost)}</b>";
            var strip = Panel(p, 12, 441, 876, 44, Coal);
            Label(strip, note, 14, 0, 520, 44, 18, Color.white);
            Label(strip, state, 520, 0, 344, 44, 16, Accent, TextAnchor.MiddleRight);
        }

        void DrawTeam()
        {
            var p = Win("Ekip", new Vector2(0.5f, 0.5f), Vector2.zero, 700, 40 + S.TeamSize * 58, true, Blue, "groups");
            string[] heads = { "Kişi", "Yetenek", "Hız", "Maaş / gün", "İsteği", "Moral" };
            float[] left = { 74, 270, 350, 410, 500, 616 };
            for (int c = 0; c < heads.Length; c++) Label(p, heads[c], left[c], 4, 120, 26, 13, Dim);
            Row(p, 8, 32, 684, 54);
            Photo(p, game.Looks.Founder, 12, 34, 50);
            Label(p, $"<b>{game.Looks.Founder.name}</b>\n<size=12><color=#4C4A56>Kurucu (sen)</color></size>", 74, 32, 200, 54, 15);
            for (int i = 0; i < S.Team.Count; i++)
            {
                var e = S.Team[i];
                float y = 32 + (i + 1) * 58;
                Row(p, 8, y, 684, 54);
                Photo(p, game.Looks.Of(e), 12, y + 2, 50);
                Label(p, $"<b>{game.Looks.Of(e).name}</b>\n<size=12><color=#4C4A56>{(e.Role == Role.Programci ? "Programcı" : "Tasarımcı")}, {e.Age}, {e.Trait}</color></size>", 74, y, 200, 54, 15);
                for (int st = 0; st < e.Skill; st++) Icon(p, "star", left[1] + 10 + st * 20, y + 27, 20, Rgb(0x8A6500));
                Label(p, "x" + e.Speed.ToString("0.00", Tr), left[2], y, 60, 54, 14);
                Label(p, e.Wage.ToString("0.00", Tr), left[3], y, 80, 54, 14);
                Label(p, TeamConfig.WishNames[(int)e.Wish], left[4], y, 112, 54, 12);
                var g = Gauge(p, left[5], y + 21, 66, 12, e.Unhappy ? Red : Green);
                g.fillAmount = e.Morale / 100f;
            }
        }

        Role role = Role.Programci;

        void Hire(Employee c, Offer offer)
        {
            string name = game.Looks.Of(c).name;
            var reply = S.MakeOffer(c, offer);
            note = reply == OfferReply.Kabul ? $"{name} ekibe katıldı! Masasında." : reply == OfferReply.KarsiTeklif ? $"{name}: \"İstediğim maaştan aşağı olmaz.\""
                : reply == OfferReply.Ret ? $"{name} teklifi reddedip gitti." : "";
        }

        void DrawCompanies()
        {
            var p = Win("StartGate şirketleri", new Vector2(0.5f, 0.5f), Vector2.zero, 640, 284, true, Magenta, "apartment");
            Table(p, 30, 4);
        }

        void Table(Transform p, float x, float y)
        {
            string[] heads = { "Şirket", "Kasa", "Tanınırlık", "Oyun", "Son puan" };
            float[] left = { 0, 200, 300, 400, 480 };
            for (int c = 0; c < 5; c++) Label(p, heads[c], x + left[c], y, 100, 28, 14, Dim);
            var rows = S.Companies();
            for (int i = 0; i < rows.Count; i++)
            {
                var r = rows[i];
                float ry = y + 32 + i * 40;
                Row(p, x - 10, ry, 600, 36, r.IsPlayer);
                string[] cells = { $"<b>{i + 1}. {r.Name}</b>", Money(r.Cash), $"{r.Fame:0}", r.Released.ToString(), r.Released == 0 ? "-" : r.LastScore.ToString("0.0", Tr) };
                for (int c = 0; c < 5; c++) Label(p, cells[c], x + left[c], ry, 190, 36, 15);
            }
        }

        // ---- Yapı taşları. Konumlar üst sol köşeden, y aşağı doğru ----

        static string Money(float v) => Mathf.FloorToInt(v).ToString("N0", Tr);
        static string Tint(string s, bool bad) => bad ? $"<color=#B3261E>{s}</color>" : s;

        /// <summary>
        /// Başlık çubuğundan sürüklenen pencere. Dönen kutu başlığın altındaki içeriktir, h onun yüksekliği.
        /// close verilirse köşedeki tuş onu çağırır, closable ise açık aracı kapatır.
        /// </summary>
        RectTransform Win(string title, Vector2 anchor, Vector2 position, float w, float h, bool closable = false, Color? color = null, string icon = "description", Action close = null, string closeIcon = "close")
        {
            const float head = 34;
            string key = anchor + "|" + w;                    // başlıkta oyun adı değişse de yer aynı kalır
            var frame = Dock(screen, anchor, moved.TryGetValue(key, out var at) ? at : position, w + 6, h + head + 6, Line);
            MakeRound(frame, 14);
            MakeRound(Box(frame, Face, 3, 3, w, h + head), 11);
            var body = Box(frame, Color.clear, 3, head + 3, w, h);
            var tone = color ?? Yellow;
            var grip = Head(frame, title, icon, tone, w, head, 20);
            ((RectTransform)grip).anchoredPosition = new Vector2(3, -3);
            grip.gameObject.AddComponent<WindowGrip>().Init(frame, p => moved[key] = p);
            if (closable) close = () => Open(Window.Yok);
            if (close != null) Icon(Btn(grip, "", w - 38, 3, 32, 29, closeIcon == "close" ? Red : Coal, close).transform, closeIcon, 16, 13, 20, Color.white);
            return body;
        }

        /// <summary>Üst köşeleri yuvarlak, ikonlu renkli başlık.</summary>
        Transform Head(Transform parent, string title, string icon, Color color, float w, float h, int size)
        {
            var head = Box(parent, color, 0, 0, w, h);
            MakeRound(head, 9);
            Box(head, color, 0, h / 2, w, h / 2).GetComponent<Image>().raycastTarget = false;
            Icon(head, icon, 22, h / 2, 24, On(color));
            Label(head, title, 42, 0, w - 50, h, size, On(color));
            return head;
        }

        static RectTransform Panel(Transform parent, float x, float y, float w, float h, Color? fill = null)
        {
            var box = Box(parent, fill ?? Lite, x, y, w, h);
            MakeRound(box, 8);
            return box;
        }

        static void Row(Transform parent, float x, float y, float w, float h, bool marked = false) => Panel(parent, x, y, w, h, marked ? Yellow : Lite);

        static void Photo(Transform parent, EmployeeLook look, float x, float y, float size)
        {
            var edge = Box(parent, Line, x, y, size, size);
            MakeRound(edge, 5);
            edge.gameObject.AddComponent<Mask>();
            var photo = new GameObject("Yüz", typeof(RawImage)).GetComponent<RawImage>();
            photo.texture = Portraits.Of(look);
            photo.raycastTarget = false;
            Place(photo.rectTransform, edge, 0, 0, size, size);
        }

        /// <summary>Alttaki renkli araç grubu. Dönen kutuya düğmeler konur.</summary>
        Transform Tray(string title, Color color, float x, int count)
        {
            float w = count * 58 + 8;
            var frame = Dock(canvas, Vector2.zero, new Vector2(x, -6), w + 6, 92, Line);
            MakeRound(frame, 10);
            var head = Box(frame, color, 3, 3, w, 40);
            MakeRound(head, 8);
            Label(head, title, 9, 0, w - 12, 22, 15, On(color));
            return Box(frame, Face, 3, 25, w, 67);
        }

        void Tool(Transform tray, string label, string icon, int index, Window target) =>
            tools.Add((Key(tray, label, icon, 5 + index * 58, 5, 54, 52, () => Open(window == target ? Window.Yok : target)), target));

        /// <summary>Üstünde ikon, altında yazı olan tuş.</summary>
        Button Key(Transform parent, string label, string icon, float x, float y, float w, float h, Action onClick, bool selected = false, float iconSize = 26)
        {
            var b = Btn(parent, "", x, y, w, h, selected ? Accent : Card, onClick);
            Icon(b.transform, icon, w / 2, (h - 21) / 2 + 2, iconSize, Ink);
            var t = b.GetComponentInChildren<Text>();
            t.text = label;
            t.fontSize = w > 70 ? 15 : 13;
            Place(t.rectTransform, b.transform, 0, h - 22, w, 17);
            t.horizontalOverflow = HorizontalWrapMode.Overflow;
            return b;
        }

        void Click(RectTransform box, Action onClick)
        {
            var b = box.gameObject.AddComponent<Button>();
            Paint(b);
            b.navigation = new Navigation { mode = Navigation.Mode.None };
            b.onClick.AddListener(() =>
            {
                if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);
                onClick();
                dirty = true;
            });
        }

        static RectTransform Dock(Transform parent, Vector2 anchor, Vector2 position, float w, float h, Color color)
        {
            var r = Box(parent, color, 0, 0, w, h);
            r.anchorMin = r.anchorMax = r.pivot = anchor;
            r.anchoredPosition = position;
            return r;
        }

        static RectTransform Box(Transform parent, Color color, float x, float y, float w, float h)
        {
            var r = (RectTransform)new GameObject("Box", typeof(Image)).transform;
            r.GetComponent<Image>().color = color;
            Place(r, parent, x, y, w, h);
            return r;
        }

        static void Place(RectTransform r, Transform parent, float x, float y, float w, float h)
        {
            r.SetParent(parent, false);
            r.anchorMin = r.anchorMax = r.pivot = new Vector2(0, 1);
            r.anchoredPosition = new Vector2(x, -y);
            r.sizeDelta = new Vector2(w, h);
        }

        Text Label(Transform parent, string content, float x, float y, float w, float h, int size, Color? color = null, TextAnchor align = TextAnchor.MiddleLeft)
        {
            var t = new GameObject("Text", typeof(Text)).GetComponent<Text>();
            t.font = font;
            t.fontSize = size;
            t.color = color ?? Ink;
            t.alignment = align;
            t.text = content;
            t.raycastTarget = false;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            Place(t.rectTransform, parent, x, y, w, h);
            return t;
        }

        /// <summary>Koyu zemin üstünde soldan dolan çubuk. fillAmount 0-1.</summary>
        static Image Gauge(Transform parent, float x, float y, float w, float h, Color color)
        {
            var fill = Box(Box(parent, Bar, x, y, w, h), color, 0, 0, w, h).GetComponent<Image>();
            fill.sprite = White;
            fill.type = Image.Type.Filled;
            fill.fillMethod = Image.FillMethod.Horizontal;
            return fill;
        }

        static Sprite white;
        static Sprite White => white != null ? white : white = Sprite.Create(Texture2D.whiteTexture, new Rect(0, 0, Texture2D.whiteTexture.width, Texture2D.whiteTexture.height), Vector2.zero);

        Button Btn(Transform parent, string label, float x, float y, float w, float h, Color color, Action onClick, bool enabled = true, int size = 17)
        {
            var edge = Box(parent, color, x, y, w, h);
            MakeRound(edge, 6);
            var r = Box(edge, color, 0, 0, w, h - 3);
            MakeRound(r, 6);
            r.name = "Btn " + label;
            Click(r, onClick);
            var b = r.GetComponent<Button>();
            b.interactable = enabled;
            r.gameObject.AddComponent<KeyCap>().Init(b.image, edge.GetComponent<Image>());
            Label(r, label, 4, 0, w - 8, h - 3, size, On(color), TextAnchor.MiddleCenter);
            return b;
        }

        void Field(Transform parent, string value, string hint, float x, float y, float w, float h, Action<string> changed)
        {
            var r = Panel(parent, x, y, w, h);
            var input = r.gameObject.AddComponent<InputField>();
            var text = Label(r, "", 10, 0, w - 20, h, 16);
            text.supportRichText = false;
            input.textComponent = text;
            input.placeholder = Label(r, hint, 10, 0, w - 20, h, 16, new Color(0, 0, 0, 0.4f));
            input.characterLimit = 24;
            input.text = value;
            input.onValueChanged.AddListener(v => changed(v));
        }
    }

    /// <summary>Pencereyi başlık çubuğundan sürükletir, ekran dışına kaçırmaz.</summary>
    public class WindowGrip : MonoBehaviour, IDragHandler
    {
        RectTransform frame;
        Action<Vector2> done;

        public void Init(RectTransform window, Action<Vector2> onMoved) { frame = window; done = onMoved; }

        public void OnDrag(PointerEventData e)
        {
            if (e.button != PointerEventData.InputButton.Left) return;
            var canvas = (RectTransform)frame.parent;
            frame.anchoredPosition += e.delta / canvas.lossyScale.x;
            // Başlık çubuğu üst ve alt şeridin arasında, en az 80 birimi ekranda kalsın
            Vector2 half = canvas.rect.size / 2, corner = canvas.InverseTransformPoint(frame.TransformPoint(new Vector3(frame.rect.xMin, frame.rect.yMax)));
            var fit = new Vector2(Mathf.Clamp(corner.x, 80 - half.x - frame.rect.width, half.x - 80), Mathf.Clamp(corner.y, 130 - half.y, half.y));
            frame.anchoredPosition += fit - corner;
            done(frame.anchoredPosition);
        }
    }
}
