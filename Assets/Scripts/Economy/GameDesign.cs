using System;
using System.Collections.Generic;

namespace StartGate
{
    /// <summary>
    /// Tasarım Belgesi'ndeki seçimler ve hesapları. Ekran her değişiklikte bu özellikleri yeniden okur.
    /// Süre, tahmini puan ve kalan para için: GameState.Preview(design).
    /// </summary>
    public class GameDesign
    {
        public string Name = "";
        public Genre Genre = Genre.RPG;
        public GameSize Size = GameSize.Kucuk;
        public int PriceStep = 2;       // GameConfig.PriceSteps sırası, 2 = adil fiyat
        public int DateBuffer = 5;      // Tahmini sürenin üstüne eklenen gün
        readonly HashSet<Feature> features = new HashSet<Feature>();

        public IEnumerable<Feature> Features => features;
        public SizeInfo SizeInfo => GameConfig.Of(Size);
        public GenreInfo GenreInfo => GameConfig.Of(Genre);

        public bool Has(Feature f) => features.Contains(f);
        public void Set(Feature f, bool on) { if (on) features.Add(f); else features.Remove(f); }

        /// <summary>Türe uyuyor mu? Ekranda yeşil gösterilir.</summary>
        public bool Matches(Feature f) => Array.IndexOf(GenreInfo.Matches, f) >= 0;

        public int Stars { get { int n = 0; foreach (var f in features) n += GameConfig.Of(f).Stars; return n; } }
        public int MatchingStars { get { int n = 0; foreach (var f in features) if (Matches(f)) n += GameConfig.Of(f).Stars; return n; } }
        public int MissingStars => Math.Max(0, SizeInfo.ExpectedStars - MatchingStars);

        public float RequiredPoints => SizeInfo.Points * (1 + GameConfig.WorkPerStar * Stars);
        public float Cost => SizeInfo.Cost + GameConfig.CostPerStar * SizeInfo.Income * Stars;
        public float Interest => 1 + GameConfig.MatchInterest * MatchingStars + GameConfig.OtherInterest * (Stars - MatchingStars);

        public float IdealCodeRatio
        {
            get
            {
                float code = GenreInfo.CodeRatio;
                foreach (var f in features) code += GameConfig.WorkPerStar * GameConfig.Of(f).Stars * GameConfig.Of(f).CodeShare;
                return code / (1 + GameConfig.WorkPerStar * Stars);
            }
        }

        // 0.001: float yuvarlaması 2.5 gibi sınırları aşağı düşürmesin
        public int RecommendedProgrammers => (int)Math.Floor(SizeInfo.RecommendedTeam * IdealCodeRatio + 0.5f + 0.001f);
        public int RecommendedDesigners => SizeInfo.RecommendedTeam - RecommendedProgrammers;

        public float PriceFactor => GameConfig.PriceSteps[PriceStep];
        public float Price => SizeInfo.FairPrice * PriceFactor;

        public float PriceMultiplier(float score)
        {
            float r = GameConfig.NormalScore / score;
            return Math.Max(0, PriceFactor * (1 - (PriceFactor - 1) * r * r));
        }

        /// <summary>Şans payı eklenmemiş puan. Sıkıştırılmaz, şans eklendikten sonra 1-10 arasına alınır.</summary>
        public float BaseScore(float codeRatio, Genre? lastGenre) =>
            10 - GameConfig.RatioPenalty * Math.Abs(codeRatio - IdealCodeRatio) - MissingStars
            - (lastGenre == Genre ? GameConfig.RepeatPenalty : 0);

        /// <summary>Saniyelik kod ve tasarım. Önerileni aşan kişi yarı hızda çalışır. Enerji dahil değil.</summary>
        public void Output(int programmers, int designers, out float code, out float design)
        {
            code = GameConfig.WorkPerSecond * Effective(programmers, RecommendedProgrammers);
            design = GameConfig.WorkPerSecond * Effective(designers, RecommendedDesigners);
        }

        /// <summary>Aynı hesap kişilerle: beceri ve moral hızı değiştirir, en yavaşlar fazla kadro sayılır.</summary>
        public void Output(List<Employee> team, out float code, out float design)
        {
            code = GameConfig.WorkPerSecond * Effective(team, Role.Programci, RecommendedProgrammers);
            design = GameConfig.WorkPerSecond * Effective(team, Role.Tasarimci, RecommendedDesigners);
        }

        static float Effective(List<Employee> team, Role role, int recommended)
        {
            var speeds = new List<float>();
            foreach (var e in team) if (e.Role == role) speeds.Add(e.Speed);
            speeds.Sort((a, b) => b.CompareTo(a));
            float sum = 0;
            for (int i = 0; i < speeds.Count; i++) sum += i < recommended ? speeds[i] : speeds[i] * GameConfig.OverstaffRate;
            return sum;
        }

        static float Effective(int have, int recommended) =>
            Math.Min(have, recommended) + GameConfig.OverstaffRate * Math.Max(0, have - recommended);

        public GameDesign Clone()
        {
            var c = new GameDesign { Name = Name, Genre = Genre, Size = Size, PriceStep = PriceStep, DateBuffer = DateBuffer };
            foreach (var f in features) c.features.Add(f);
            return c;
        }
    }
}
