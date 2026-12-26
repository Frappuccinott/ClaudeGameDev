namespace StartGate
{
    public enum GameSize { Kucuk, Orta, Buyuk }
    public enum Genre { RPG, Macera, Simulasyon, Spor, Strateji, Nisanci }
    public enum Feature { DallananHikaye, ModDestegi, Fizik, AcikDunya, GelismisArayuz, YuzAnimasyonlari, ProseduralUretim, UyarlananMuzik, Seslendirme, CevrimiciOyun }

    public class SizeInfo
    {
        public string Name, Program;
        public float Points, Cost, Income, FairPrice, Power;
        public int MinTeam, RecommendedTeam, ExpectedStars, FameWeight, RivalDays, RivalDailyCost;
        public float[] Meetings;
    }

    public class GenreInfo { public string Name; public float CodeRatio; public Feature[] Matches; }
    public class FeatureInfo { public string Name, Group; public int Stars; public float CodeShare; }
    public class CampaignInfo { public string Name, Stage; public float OpensAt, CostRate, Hype; }

    public class RivalInfo
    {
        public string Name, Character;
        public Genre[] Genres;
        public float Quality, Cash;
        public GameSize MaxSize, FirstSize;
        public int FirstDay, Floor;
    }

    /// <summary>01-MEKANIK.md ve 05-PAZAR.md içindeki bütün sayılar. Denge değişecekse sadece burası değişir.</summary>
    public static class GameConfig
    {
        // Süre yetişmezse kapatılır: kapalı parçanın gelir çarpanı 1 olur
        public static bool RivalsEnabled = true;
        public static bool CampaignsEnabled = true;

        public const float StartMoney = 500, HireCost = 300, WagePerDay = 1, CoffeeCost = 400;
        public const int MaxTeam = 6;
        public const float WorkPerSecond = 2, OverstaffRate = 0.5f;

        public const float MaxEnergy = 100, EnergyDrain = 1.5f, EnergyDrainCoffee = 0.75f, DemoDayEnergy = 30, BreakEnergy = 40;
        public const float SprintRate = 0.08f;

        // Market eşyaları. Seviye 0 başlangıç takımıdır, bonusu yoktur
        public const float PcSpeedPerLevel = 0.03f, ChairRestPerLevel = 0.03f, DeskRestPerLevel = 0.03f, DecorMorale = 1;
        public const int MaxDecorBonus = 5;     // en çok bu kadar farklı dekor sayılır

        public const float WorkPerStar = 0.10f, CostPerStar = 0.10f, MatchInterest = 0.15f, OtherInterest = 0.05f;
        public static readonly float[] PriceSteps = { 0.5f, 0.75f, 1, 1.25f, 1.5f };

        public const float RatioPenalty = 15, RepeatPenalty = 2, SafeLuck = 0.5f, BoldLuck = 2, WinScore = 8, NormalScore = 7;

        public const float HypeBase = 0.75f, OnTimeHype = 5, LateHypeRate = 0.8f;
        public const float ExpectationBase = 3, HypePerExpectation = 13, RefundPerPoint = 0.15f, MaxRefund = 0.6f;
        public const float MaxFame = 30, RivalStartFame = 10, RivalHype = 1.10f;
        public const float ShareWindow = 20;
        public const int PostponeDays = 15;
        public static readonly int[] DateBuffers = { 0, 5, 10, 20 };
        public const float RivalBigCash = 3000, RivalMediumCash = 900;

        public static readonly SizeInfo[] Sizes =
        {
            new SizeInfo { Name = "Küçük", Program = "DreamForge", Points = 60, Cost = 0, Income = 500, FairPrice = 5, Power = 1, MinTeam = 1, RecommendedTeam = 2, ExpectedStars = 0, FameWeight = 1, RivalDays = 30, RivalDailyCost = 10, Meetings = new[] { 0.5f } },
            new SizeInfo { Name = "Orta", Program = "GamesForge", Points = 240, Cost = 300, Income = 1800, FairPrice = 15, Power = 2, MinTeam = 3, RecommendedTeam = 4, ExpectedStars = 1, FameWeight = 2, RivalDays = 45, RivalDailyCost = 25, Meetings = new[] { 0.5f } },
            new SizeInfo { Name = "Büyük", Program = "GameAscend", Points = 800, Cost = 1000, Income = 6000, FairPrice = 40, Power = 3, MinTeam = 5, RecommendedTeam = 5, ExpectedStars = 3, FameWeight = 4, RivalDays = 70, RivalDailyCost = 50, Meetings = new[] { 0.33f, 0.66f } },
        };

        public static readonly GenreInfo[] Genres =
        {
            new GenreInfo { Name = "RPG", CodeRatio = 0.40f, Matches = new[] { Feature.DallananHikaye, Feature.AcikDunya, Feature.Seslendirme, Feature.ModDestegi } },
            new GenreInfo { Name = "Macera", CodeRatio = 0.30f, Matches = new[] { Feature.DallananHikaye, Feature.Seslendirme, Feature.YuzAnimasyonlari, Feature.UyarlananMuzik } },
            new GenreInfo { Name = "Simülasyon", CodeRatio = 0.60f, Matches = new[] { Feature.Fizik, Feature.ModDestegi, Feature.GelismisArayuz, Feature.ProseduralUretim } },
            new GenreInfo { Name = "Spor", CodeRatio = 0.50f, Matches = new[] { Feature.Fizik, Feature.YuzAnimasyonlari, Feature.GelismisArayuz, Feature.CevrimiciOyun } },
            new GenreInfo { Name = "Strateji", CodeRatio = 0.65f, Matches = new[] { Feature.CevrimiciOyun, Feature.GelismisArayuz, Feature.ModDestegi, Feature.ProseduralUretim } },
            new GenreInfo { Name = "Nişancı", CodeRatio = 0.70f, Matches = new[] { Feature.CevrimiciOyun, Feature.Fizik, Feature.UyarlananMuzik, Feature.AcikDunya } },
        };

        public static readonly FeatureInfo[] Features =
        {
            new FeatureInfo { Name = "Dallanan hikâye", Group = "Oyun tasarımı", Stars = 1, CodeShare = 0.2f },
            new FeatureInfo { Name = "Mod desteği", Group = "Oyun tasarımı", Stars = 2, CodeShare = 0.9f },
            new FeatureInfo { Name = "Fizik", Group = "Oyun tasarımı", Stars = 2, CodeShare = 1f },
            new FeatureInfo { Name = "Açık dünya", Group = "Oyun tasarımı", Stars = 2, CodeShare = 0.5f },
            new FeatureInfo { Name = "Gelişmiş arayüz", Group = "Grafik", Stars = 1, CodeShare = 0.3f },
            new FeatureInfo { Name = "Yüz animasyonları", Group = "Grafik", Stars = 1, CodeShare = 0.1f },
            new FeatureInfo { Name = "Prosedürel üretim", Group = "Grafik", Stars = 2, CodeShare = 0.9f },
            new FeatureInfo { Name = "Uyarlanan müzik", Group = "Ses", Stars = 1, CodeShare = 0.2f },
            new FeatureInfo { Name = "Seslendirme", Group = "Ses", Stars = 2, CodeShare = 0.1f },
            new FeatureInfo { Name = "Çevrimiçi oyun", Group = "Ağ", Stars = 3, CodeShare = 0.9f },
        };

        public static readonly CampaignInfo[] Campaigns =
        {
            new CampaignInfo { Name = "Basın bülteni", Stage = "Prototip", OpensAt = 0.25f, CostRate = 0.04f, Hype = 15 },
            new CampaignInfo { Name = "Fragman", Stage = "Pre-Alpha", OpensAt = 0.50f, CostRate = 0.06f, Hype = 20 },
            new CampaignInfo { Name = "Basın kopyası", Stage = "Beta", OpensAt = 0.80f, CostRate = 0.08f, Hype = 30 },
        };

        public static readonly RivalInfo[] Rivals =
        {
            new RivalInfo { Name = "Pikselhane", Character = "Hikâyeci bağımsız ekip", Genres = new[] { Genre.RPG, Genre.Macera }, Quality = 7.5f, MaxSize = GameSize.Orta, FirstSize = GameSize.Orta, Cash = 1500, FirstDay = 12, Floor = 2 },
            new RivalInfo { Name = "Turbo Kaplan", Character = "Her sezon yeni oyun", Genres = new[] { Genre.Spor, Genre.Nisanci }, Quality = 6.5f, MaxSize = GameSize.Orta, FirstSize = GameSize.Orta, Cash = 2000, FirstDay = 20, Floor = 1 },
            new RivalInfo { Name = "Kare Kule", Character = "Yavaş ama kaliteli", Genres = new[] { Genre.Strateji, Genre.Simulasyon }, Quality = 8, MaxSize = GameSize.Buyuk, FirstSize = GameSize.Orta, Cash = 4000, FirstDay = 40, Floor = 4 },
            new RivalInfo { Name = "Gece Vardiyası", Character = "Gösterişli işler", Genres = new[] { Genre.Nisanci, Genre.Macera }, Quality = 7, MaxSize = GameSize.Buyuk, FirstSize = GameSize.Orta, Cash = 2500, FirstDay = 28, Floor = 3 },
            new RivalInfo { Name = "Mantar Stüdyo", Character = "Ucuz ve hızlı", Genres = new[] { Genre.Simulasyon, Genre.RPG }, Quality = 5.5f, MaxSize = GameSize.Kucuk, FirstSize = GameSize.Kucuk, Cash = 800, FirstDay = 6, Floor = 1 },
        };

        public static SizeInfo Of(GameSize s) => Sizes[(int)s];
        public static GenreInfo Of(Genre g) => Genres[(int)g];
        public static FeatureInfo Of(Feature f) => Features[(int)f];
    }
}
