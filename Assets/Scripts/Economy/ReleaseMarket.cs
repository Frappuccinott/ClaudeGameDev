using System;
using System.Collections.Generic;

namespace StartGate
{
    /// <summary>Çıkmış ya da takvimde duran bir oyun.</summary>
    public class MarketGame
    {
        public string Company;
        public Genre Genre;
        public GameSize Size;
        public float Day, Power, Score; // Score: takvimdeki oyunlarda 0
        public bool IsPlayer;
    }

    public class Rival
    {
        public RivalInfo Info;
        public float Cash, Fame = GameConfig.RivalStartFame, LastScore;
        public int Released;
        public MarketGame Next;
    }

    public class CompanyRow { public string Name; public float Cash, Fame, LastScore; public int Released; public bool IsPlayer; }

    /// <summary>
    /// Beş rakip, çıkış takvimi ve pazar payı (05-PAZAR.md). Rakipler takvime göre kendileri oyun çıkarır.
    /// GameState kullanır; ekran Upcoming() ve Rivals listesini okur.
    /// </summary>
    public class ReleaseMarket
    {
        public readonly List<Rival> Rivals = new List<Rival>();
        public readonly List<MarketGame> Released = new List<MarketGame>();
        public event Action<MarketGame> RivalReleased;
        readonly Random random;

        public ReleaseMarket(Random random)
        {
            this.random = random;
            foreach (var info in GameConfig.Rivals)
            {
                var r = new Rival { Info = info, Cash = info.Cash };
                r.Next = Plan(r, info.FirstSize, info.FirstDay);
                Rivals.Add(r);
            }
        }

        /// <summary>Takvim şeridi: her rakibin sıradaki oyunu, yakından uzağa.</summary>
        public List<MarketGame> Upcoming()
        {
            var list = new List<MarketGame>();
            if (GameConfig.RivalsEnabled) foreach (var r in Rivals) list.Add(r.Next);
            list.Sort((a, b) => a.Day.CompareTo(b.Day));
            return list;
        }

        /// <summary>O güne kadar sırası gelen rakip oyunlarını, tarih sırasıyla çıkarır.</summary>
        public void AdvanceTo(float day)
        {
            if (!GameConfig.RivalsEnabled) return;
            while (true)
            {
                Rival first = null;
                foreach (var r in Rivals) if (first == null || r.Next.Day < first.Next.Day) first = r;
                if (first == null || first.Next.Day > day) return;
                Release(first);
            }
        }

        /// <summary>0-1 arası pay. Aynı türde ve 20 günden yakın oyunlar pazarı bölüşür.</summary>
        public float Share(string company, Genre genre, float day, float power)
        {
            if (!GameConfig.RivalsEnabled) return 1;
            float others = 0;
            foreach (var g in Released) others += Pressure(g, company, genre, day);
            foreach (var r in Rivals) others += Pressure(r.Next, company, genre, day);
            return power / (power + others);
        }

        public static float FameChange(GameSize size, float score) => (score - 5) * GameConfig.Of(size).FameWeight;
        public static float Power(GameSize size, float score) => GameConfig.Of(size).Power * score / 10;

        static float Pressure(MarketGame g, string company, Genre genre, float day)
        {
            if (g.Genre != genre || g.Company == company) return 0;
            return g.Power * Math.Max(0, 1 - Math.Abs(g.Day - day) / GameConfig.ShareWindow);
        }

        void Release(Rival r)
        {
            var game = r.Next;
            var size = GameConfig.Of(game.Size);
            float score = Clamp(r.Info.Quality + (float)random.NextDouble() * 2 - 1, 1, 10);
            float income = size.Income * score / GameConfig.NormalScore * (GameConfig.RivalHype + r.Fame / 100)
                           * Share(game.Company, game.Genre, game.Day, game.Power);

            r.Cash += income - size.Cost - size.RivalDailyCost * size.RivalDays;
            r.Fame = Clamp(r.Fame + FameChange(game.Size, score), 0, GameConfig.MaxFame);
            r.LastScore = game.Score = score;
            r.Released++;
            Released.Add(game);

            var next = r.Cash >= GameConfig.RivalBigCash ? GameSize.Buyuk : r.Cash >= GameConfig.RivalMediumCash ? GameSize.Orta : GameSize.Kucuk;
            if (next > r.Info.MaxSize) next = r.Info.MaxSize;
            r.Next = Plan(r, next, game.Day + GameConfig.Of(next).RivalDays);
            RivalReleased?.Invoke(game);
        }

        static MarketGame Plan(Rival r, GameSize size, float day) => new MarketGame
        {
            Company = r.Info.Name, Genre = r.Info.Genres[r.Released % r.Info.Genres.Length],
            Size = size, Day = day, Power = Power(size, r.Info.Quality),
        };

        public static float Clamp(float v, float min, float max) => Math.Max(min, Math.Min(max, v));
    }
}
