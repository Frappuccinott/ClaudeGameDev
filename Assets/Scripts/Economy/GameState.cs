using System;
using System.Collections.Generic;

namespace StartGate
{
    public enum Phase { ProjeSec, Uretim, Toplanti, DemoDay, Cikis, Sonuc, Kazandi, Batti }
    public enum Focus { Karma, Kod, Tasarim }
    public enum MeetingCard { TeknikSprint, TasarimSprinti, Mola }
    public enum Pitch { Guvenli, Cesur }
    public enum ReleaseChoice { Hemen, SozVerilenGun, Ertele }

    /// <summary>Ayrıntılar panelindeki tahminler.</summary>
    public class DesignPreview
    {
        public float Days, ScoreMin, ScoreMax, MoneyLeft;
        public string Problem;          // null ise Geliştir açık
        public bool GoesBankrupt => MoneyLeft < 0;
    }

    /// <summary>Yapımdaki oyun.</summary>
    public class Project
    {
        public GameDesign Design;
        public float Required, Code, Art, Hype, PromisedDay, Score;
        public float[] Jury;            // karışık sırada üç puan
        public int MeetingsDone;
        public bool TookBreak;
        public readonly bool[] Campaigns = new bool[GameConfig.Campaigns.Length];

        public float Progress => Math.Min(1, (Code + Art) / Required);
        public float CodeRatio => Code + Art > 0 ? Code / (Code + Art) : Design.IdealCodeRatio;
    }

    /// <summary>Çıkış ekranı. Seçimden önce tahmin, sonra gerçek sonuç.</summary>
    public class ReleaseResult
    {
        public ReleaseChoice Choice;
        public float Day, Wage, Hype, Share, Refund, Income;
        public int Copies;
        public bool Available;
    }

    /// <summary>
    /// Oyunun bütün durumu ve kuralları. Unity'ye bağlı değil, tek para burada.
    /// GameManager her karede Tick(Time.deltaTime) çağırır, ekran Phase'e göre çizer.
    /// Akış: ProjeSec -Start-> Uretim -ChooseMeeting-> ... DemoDay -Present-> Cikis -Release-> Sonuc -Continue-> ProjeSec
    /// </summary>
    public class GameState
    {
        public const string PlayerName = "Sen";

        public Phase Phase { get; private set; } = Phase.ProjeSec;
        public float Money { get; private set; } = GameConfig.StartMoney;
        public float Energy { get; private set; } = GameConfig.MaxEnergy;
        public float Day { get; private set; }
        public float Fame { get; private set; }
        public readonly List<Employee> Team = new List<Employee>();         // kurucu hariç
        public List<Employee> Candidates => lists[(int)candidateRole];      // işe alma ekranındaki kartlar
        public int Programmers => Count(Role.Programci);
        public int Designers => Count(Role.Tasarimci);
        public bool HasCoffee { get; private set; }
        public int GamesReleased { get; private set; }
        public Genre? LastGenre { get; private set; }
        public Focus Focus = Focus.Karma;   // üretim sırasında değiştirilebilir
        public Project Project { get; private set; }
        public ReleaseResult LastRelease { get; private set; }
        public ReleaseMarket Market { get; }

        public event Action<Phase> PhaseChanged;
        public event Action<string> News;   // StartGate Postası
        public event Action<Employee> Joined;   // yeni kişi: masasında belirsin

        readonly Random random;
        float lastScore;

        public GameState(int? seed = null)
        {
            random = seed.HasValue ? new Random(seed.Value) : new Random();
            Market = new ReleaseMarket(random);
            Market.RivalReleased += g => News?.Invoke($"{g.Company} yeni {GameConfig.Of(g.Genre).Name} oyununu çıkardı: {g.Score:0.0}");
        }

        public int TeamSize => 1 + Team.Count;
        public float WagePerDay { get { float sum = 0; foreach (var e in Team) sum += e.Wage; return sum; } }
        public DateTime Date => new DateTime(2027, 1, 1).AddDays(Math.Floor(Day));
        bool Over => Phase == Phase.Kazandi || Phase == Phase.Batti;

        // ---- Para ve ekip ----

        /// <summary>Eşya marketi dahil bütün harcamalar buradan geçer.</summary>
        public bool TrySpend(float amount)
        {
            if (Over || amount < 0 || Money < amount) return false;
            Money -= amount;
            return true;
        }

        public void Refund(float amount) { if (amount > 0) Money += amount; }

        public bool CanHire => !Over && TeamSize < GameConfig.MaxTeam && Money >= GameConfig.HireCost;
        // Kart ekranı yetişmezse: iki düğme, ortalama bir çalışan (2 yıldız, maaş 1)
        public bool HireProgrammer() => HireAverage(Role.Programci);
        public bool HireDesigner() => HireAverage(Role.Tasarimci);
        public bool BuyCoffee() { if (HasCoffee || !TrySpend(GameConfig.CoffeeCost)) return false; return HasCoffee = true; }

        // ---- Market eşyalarının etkisi (02-MODEL.md, Market) ----

        readonly int[] pcs = new int[GameConfig.MaxTeam], chairs = new int[GameConfig.MaxTeam], desks = new int[GameConfig.MaxTeam];
        readonly HashSet<string> decor = new HashSet<string>();

        /// <summary>Masaya yeni eşya takıldı. group ve level ShopModels'teki gibidir, 0 başlangıç takımı.</summary>
        public void SetGear(int desk, string group, int level)
        {
            var levels = group == "Bilgisayar" ? pcs : group == "Sandalye" ? chairs : group == "Masa" ? desks : null;
            if (levels == null || desk < 0 || desk >= levels.Length) return;
            levels[desk] = level;
            foreach (var e in Team) if (e.Desk == desk) e.GearSpeed = GearSpeed(desk);
        }

        /// <summary>Izgaraya dekor kondu. Aynı eşyanın ikincisi moral vermez.</summary>
        public void AddDecor(string name) => decor.Add(name);

        float GearSpeed(int desk) => 1 + GameConfig.PcSpeedPerLevel * pcs[desk];
        float FounderWork => GameConfig.WorkPerSecond * GearSpeed(0);

        /// <summary>Sandalye ve masaların enerji tüketimini azaltma oranı, dolu masaların ortalaması.</summary>
        float Comfort
        {
            get
            {
                float sum = Rest(0);
                foreach (var e in Team) sum += Rest(e.Desk);
                return sum / TeamSize;
            }
        }
        float Rest(int desk) => GameConfig.ChairRestPerLevel * chairs[desk] + GameConfig.DeskRestPerLevel * desks[desk];

        // ---- İşe alma (06-EKIP.md) ----

        // Her mesleğin listesi ayrı durur. İşe alımdan ve her oyundan sonra ikisi de ücretsiz yenilenir
        readonly List<Employee>[] lists = { new List<Employee>(), new List<Employee>(), new List<Employee>() };
        readonly bool[] listed = new bool[3];
        Role candidateRole;

        void ExpireCandidates() { foreach (var l in lists) l.Clear(); Array.Clear(listed, 0, listed.Length); }

        /// <summary>İşe alma ekranı açılınca ya da meslek değişince çağrılır. Kapatıp açmak listeyi değiştirmez.</summary>
        public void OpenHiring(Role role)
        {
            if (Over || role == Role.Kurucu) return;
            candidateRole = role;
            if (!listed[(int)role]) RollCandidates();
        }

        /// <summary>Yenile düğmesi, 50.</summary>
        public bool RerollCandidates()
        {
            if (candidateRole == Role.Kurucu || !TrySpend(TeamConfig.RerollCost)) return false;
            RollCandidates();
            return true;
        }

        /// <summary>
        /// Kabul: ekibe katıldı. KarsiTeklif: istediği maaşta ısrar ediyor, kart kalır. Ret: kart listeden çıkar.
        /// </summary>
        public OfferReply MakeOffer(Employee c, Offer offer)
        {
            if (!CanHire || !Candidates.Contains(c)) return OfferReply.Olmaz;
            if (offer == Offer.Dusuk)
            {
                if (c.InsistsOnWage) return OfferReply.KarsiTeklif;
                double x = random.NextDouble();
                if (x >= TeamConfig.LowAccept + TeamConfig.LowCounter) { Candidates.Remove(c); return OfferReply.Ret; }
                if (x >= TeamConfig.LowAccept) { c.InsistsOnWage = true; return OfferReply.KarsiTeklif; }
            }
            Money -= GameConfig.HireCost;
            c.Wage = c.WageFor(offer);
            c.Morale = TeamConfig.OfferMorale[(int)offer];
            ExpireCandidates();
            Join(c);
            return OfferReply.Kabul;
        }

        void RollCandidates()
        {
            listed[(int)candidateRole] = true;
            Candidates.Clear();
            for (int i = 0; i < TeamConfig.Candidates; i++)
            {
                var c = TeamConfig.Roll(candidateRole, Team.Count, Team.Count == 0 && i == 0, random);
                c.Id = nextId++;
                Candidates.Add(c);
            }
        }

        bool HireAverage(Role role)
        {
            if (!CanHire) return false;
            Money -= GameConfig.HireCost;
            JoinAverage(role);
            return true;
        }

        void JoinAverage(Role role) => Join(new Employee { Id = nextId++, Role = role, Wish = (Wish)(nextId % TeamConfig.WishNames.Length) });

        void Join(Employee e)
        {
            e.Desk = 1;
            while (Team.Exists(t => t.Desk == e.Desk)) e.Desk++;    // ilk boş masa
            e.GearSpeed = GearSpeed(e.Desk);                        // ayrılanın eşyası masada kalır
            Team.Add(e);
            Joined?.Invoke(e);
        }

        int nextId = 1; // 0 kurucu
        int Count(Role role) { int n = 0; foreach (var e in Team) if (e.Role == role) n++; return n; }

        // ---- Zam, moral, ayrılma. Ekranı yapılmazsa hiçbiri çağrılmaz, ekip olduğu gibi kalır ----

        bool reviewed;

        /// <summary>Sonuç ekranında, Continue'dan önce bir kez. Moralleri günceller, zam isteyeni döner (yoksa null).</summary>
        public Employee ReviewTeam()
        {
            if (Phase != Phase.Sonuc || reviewed) return null;
            reviewed = true;
            Employee asking = null;
            foreach (var e in Team)
            {
                e.Games++;
                e.GamesSinceRaise++;
                e.AddMorale(GameConfig.DecorMorale * Math.Min(decor.Count, GameConfig.MaxDecorBonus));
                if (lastScore >= TeamConfig.GoodGameFrom) e.AddMorale(TeamConfig.GoodGame);
                else if (lastScore < TeamConfig.BadGameBelow) e.AddMorale(TeamConfig.BadGame);

                bool met = e.Wish == Wish.Kahve ? HasCoffee : e.Wish == Wish.Mola ? Project.TookBreak : lastScore >= TeamConfig.GoodGameFrom;
                if (!e.WishDone && met) { e.WishDone = true; e.AddMorale(TeamConfig.WishMet); }
                else if (!e.WishDone && e.Games > TeamConfig.WishPatience) e.AddMorale(TeamConfig.WishMissed);

                if (e.WantsRaise && (asking == null || e.GamesSinceRaise > asking.GamesSinceRaise)) asking = e;
            }
            return asking;
        }

        public void AnswerRaise(Employee e, bool yes)
        {
            if (!Team.Contains(e) || !e.WantsRaise) return;
            if (yes) { e.Wage += e.RaiseAsk; e.GamesSinceRaise = 0; }
            e.AddMorale(yes ? TeamConfig.RaiseYes : TeamConfig.RaiseNo);
        }

        /// <summary>Zam cevabından sonra. Morali çok düşenler ayrılır, dönenler sahneden kaldırılır.</summary>
        public List<Employee> RemoveLeavers()
        {
            var gone = Team.FindAll(e => e.WillLeave);
            Team.RemoveAll(e => e.WillLeave);
            foreach (var e in gone) News?.Invoke($"{e.Name} ekipten ayrıldı");
            return gone;
        }

        // ---- 1. Tasarım Belgesi ----

        public DesignPreview Preview(GameDesign d)
        {
            d.Output(Team, out float code, out float art);
            code += FounderWork / 2; art += FounderWork / 2; // kurucu Karma
            float days = DaysFor(d.RequiredPoints, code + art);
            float score = d.BaseScore(code / (code + art), LastGenre);
            var p = new DesignPreview
            {
                Days = days,
                ScoreMin = ReleaseMarket.Clamp(score - GameConfig.SafeLuck, 1, 10),
                ScoreMax = ReleaseMarket.Clamp(score + GameConfig.SafeLuck, 1, 10),
                MoneyLeft = Money - d.Cost - days * WagePerDay,
            };
            if (TeamSize < d.SizeInfo.MinTeam) p.Problem = $"En az {d.SizeInfo.MinTeam} kişi gerekli";
            else if (Money < d.Cost) p.Problem = "Para yetmiyor";
            return p;
        }

        /// <summary>Bu işin şu anki enerjiyle kaç gün süreceği. Enerji düştükçe üretim yavaşlar.</summary>
        float DaysFor(float points, float perSecond)
        {
            const float step = 0.5f;
            float energy = Energy, days = 0;
            while (points > 0)
            {
                points -= perSecond * EnergyFactor(energy) * step;
                energy = Math.Max(0, energy - Drain * step);
                days += step;
            }
            return days;
        }

        public bool Start(GameDesign design)
        {
            if (Phase != Phase.ProjeSec) return false;
            var p = Preview(design);
            if (p.Problem != null) return false;
            var d = design.Clone();
            if (string.IsNullOrWhiteSpace(d.Name)) d.Name = $"Oyun {GamesReleased + 1}";
            Money -= d.Cost;
            Project = new Project { Design = d, Required = d.RequiredPoints, PromisedDay = Day + p.Days + d.DateBuffer };
            LastRelease = null;
            Go(Phase.Uretim);
            return true;
        }

        // ---- 2. Üretim ve toplantı ----

        public void Tick(float seconds)
        {
            // Büyük adımlar küçük parçalara bölünür: sonuç kare hızına göre değişmez
            while (seconds > 0 && Phase == Phase.Uretim)
            {
                float dt = Math.Min(seconds, 0.05f);
                seconds -= dt;
                Produce(dt);
            }
        }

        void Produce(float dt)
        {
            var p = Project;
            p.Design.Output(Team, out float code, out float art);
            float half = FounderWork / 2;
            code += Focus == Focus.Kod ? 2 * half : Focus == Focus.Karma ? half : 0;
            art += Focus == Focus.Tasarim ? 2 * half : Focus == Focus.Karma ? half : 0;

            float e = EnergyFactor(Energy) * dt;
            p.Code += code * e;
            p.Art += art * e;
            Energy = Math.Max(0, Energy - Drain * dt);
            Day += dt;
            Money -= WagePerDay * dt;
            Market.AdvanceTo(Day);

            if (Money < 0) Go(Phase.Batti);
            else if (p.Progress >= 1)
            {
                if (Day > p.PromisedDay) p.Hype *= GameConfig.LateHypeRate;
                Go(Phase.DemoDay);
            }
            else if (p.MeetingsDone < p.Design.SizeInfo.Meetings.Length && p.Progress >= p.Design.SizeInfo.Meetings[p.MeetingsDone])
            {
                p.MeetingsDone++;
                Go(Phase.Toplanti);
            }
        }

        float Drain => (HasCoffee ? GameConfig.EnergyDrainCoffee : GameConfig.EnergyDrain) * (1 - Comfort);
        static float EnergyFactor(float energy) => 0.5f + 0.5f * energy / GameConfig.MaxEnergy;

        public void ChooseMeeting(MeetingCard card)
        {
            if (Phase != Phase.Toplanti) return;
            float sprint = GameConfig.SprintRate * Project.Required;
            if (card == MeetingCard.TeknikSprint) Project.Code += sprint;
            else if (card == MeetingCard.TasarimSprinti) Project.Art += sprint;
            else { AddEnergy(GameConfig.BreakEnergy); Project.TookBreak = true; }
            Go(Phase.Uretim);
        }

        // ---- Pazarlama ----

        /// <summary>Kalan maaşlar ödenince proje sonunda elde kalacak para.</summary>
        public float MoneyAtFinish
        {
            get
            {
                if (Phase != Phase.Uretim && Phase != Phase.Toplanti) return Money;
                Project.Design.Output(Team, out float code, out float art);
                return Money - WagePerDay * DaysFor(Project.Required - Project.Code - Project.Art, code + art + FounderWork);
            }
        }

        /// <summary>true ise düğmeyi kırmızı göster: bu kampanyadan sonra maaşlar ödenemez, oyuncu batar.</summary>
        public bool CampaignIsRisky(int i) => MoneyAtFinish < CampaignCost(i);

        public float CampaignCost(int i) => GameConfig.Campaigns[i].CostRate * Project.Design.SizeInfo.Income;

        public bool CanRunCampaign(int i) => GameConfig.CampaignsEnabled && Phase == Phase.Uretim && !Project.Campaigns[i]
            && Project.Progress >= GameConfig.Campaigns[i].OpensAt && Money >= CampaignCost(i);

        public bool RunCampaign(int i)
        {
            if (!CanRunCampaign(i)) return false;
            Money -= CampaignCost(i);
            Project.Campaigns[i] = true;
            Project.Hype += GameConfig.Campaigns[i].Hype;
            return true;
        }

        // ---- 3. Demo Day ----

        /// <summary>Puanı ve jüriyi belirler (Project.Score, Project.Jury), çıkış ekranına geçer.</summary>
        public void Present(Pitch pitch)
        {
            if (Phase != Phase.DemoDay) return;
            float luck = pitch == Pitch.Cesur ? GameConfig.BoldLuck : GameConfig.SafeLuck;
            float s = Project.Design.BaseScore(Project.CodeRatio, LastGenre) + ((float)random.NextDouble() * 2 - 1) * luck;
            Project.Score = s = ReleaseMarket.Clamp(s, 1, 10);

            var jury = new[] { Math.Max(1, s - 0.5f), s, Math.Min(10, s + 0.5f) };
            for (int i = 2; i > 0; i--) { int j = random.Next(i + 1); (jury[i], jury[j]) = (jury[j], jury[i]); }
            Project.Jury = jury;
            AddEnergy(GameConfig.DemoDayEnergy);
            Go(Phase.Cikis);
        }

        // ---- 4. Çıkış ----

        /// <summary>Üç düğmenin tahmini. Beklerken yeni bir rakip oyunu duyurulursa gerçek pay biraz değişebilir.</summary>
        public ReleaseResult PreviewRelease(ReleaseChoice choice)
        {
            var p = Project;
            float day = Day, hype = p.Hype;
            bool ok = Phase == Phase.Cikis;
            if (choice == ReleaseChoice.SozVerilenGun)
            {
                ok &= p.PromisedDay > Day;
                day = Math.Max(Day, p.PromisedDay);
                if (GameConfig.CampaignsEnabled) hype += GameConfig.OnTimeHype;
            }
            else if (choice == ReleaseChoice.Ertele)
            {
                day = Math.Max(Day, p.PromisedDay) + GameConfig.PostponeDays;
                hype *= GameConfig.LateHypeRate;
            }
            float wage = WagePerDay * (day - Day);
            if (choice != ReleaseChoice.Hemen) ok &= Money >= wage;
            var r = new ReleaseResult { Choice = choice, Day = day, Wage = wage, Hype = hype, Available = ok };
            Calculate(r);
            return r;
        }

        public bool Release(ReleaseChoice choice)
        {
            var r = PreviewRelease(choice);
            if (!r.Available) return false;
            var p = Project;

            Money -= r.Wage;
            Day = r.Day;
            Market.AdvanceTo(Day);
            Calculate(r);
            Money += r.Income;

            Market.Released.Add(new MarketGame
            {
                Company = PlayerName, Genre = p.Design.Genre, Size = p.Design.Size, Day = Day,
                Power = ReleaseMarket.Power(p.Design.Size, p.Score), Score = p.Score, IsPlayer = true,
            });
            Fame = ReleaseMarket.Clamp(Fame + ReleaseMarket.FameChange(p.Design.Size, p.Score), 0, GameConfig.MaxFame);
            LastGenre = p.Design.Genre;
            lastScore = p.Score;
            GamesReleased++;
            LastRelease = r;
            ExpireCandidates();
            reviewed = false;
            News?.Invoke($"{p.Design.Name} çıktı: {p.Score:0.0}, {r.Copies:N0} kopya");
            Go(Phase.Sonuc);
            return true;
        }

        void Calculate(ReleaseResult r)
        {
            var d = Project.Design;
            float score = Project.Score, hypeFactor = 1;
            if (GameConfig.CampaignsEnabled)
            {
                hypeFactor = GameConfig.HypeBase + (r.Hype + Fame) / 100;
                float expected = GameConfig.ExpectationBase + r.Hype / GameConfig.HypePerExpectation;
                r.Refund = Math.Min(GameConfig.MaxRefund, GameConfig.RefundPerPoint * Math.Max(0, expected - score));
            }
            r.Share = Market.Share(PlayerName, d.Genre, r.Day, ReleaseMarket.Power(d.Size, score));
            r.Income = d.SizeInfo.Income * d.Interest * score / GameConfig.NormalScore * d.PriceMultiplier(score)
                       * hypeFactor * (1 - r.Refund) * r.Share;
            r.Copies = (int)(r.Income / d.Price);
        }

        /// <summary>Sonuç ekranındaki Devam. Büyük oyunda 8+ alındıysa oyun kazanılır.</summary>
        public void Continue()
        {
            if (Phase != Phase.Sonuc) return;
            bool won = Project.Design.Size == GameSize.Buyuk && Project.Score >= GameConfig.WinScore;
            Go(won ? Phase.Kazandi : Phase.ProjeSec);
        }

        // ---- Şirketler tablosu ----

        /// <summary>Kasaya göre sıralı.</summary>
        public List<CompanyRow> Companies()
        {
            var rows = new List<CompanyRow> { new CompanyRow { Name = PlayerName, Cash = Money, Fame = Fame, Released = GamesReleased, LastScore = lastScore, IsPlayer = true } };
            if (GameConfig.RivalsEnabled)
                foreach (var r in Market.Rivals)
                    rows.Add(new CompanyRow { Name = r.Info.Name, Cash = r.Cash, Fame = r.Fame, Released = r.Released, LastScore = r.LastScore });
            rows.Sort((a, b) => b.Cash.CompareTo(a.Cash));
            return rows;
        }

        public int PlayerRank => Companies().FindIndex(c => c.IsPlayer) + 1;

        // ---- Demo tuşları ----

        public void CheatMoney() => Refund(5000);                                   // F1

        public void CheatTeam()                                                     // F2
        {
            while (!Over && TeamSize < GameConfig.MaxTeam) JoinAverage(Programmers <= Designers ? Role.Programci : Role.Tasarimci);
        }

        public void SkipToEvent() { while (Phase == Phase.Uretim) Tick(0.5f); }     // F3

        void AddEnergy(float v) => Energy = Math.Min(GameConfig.MaxEnergy, Energy + v);
        void Go(Phase phase) { Phase = phase; PhaseChanged?.Invoke(phase); }
    }
}
