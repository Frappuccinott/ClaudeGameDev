using System;

namespace StartGate
{
    public enum Offer { Dusuk, Istedigi, Comert }
    public enum OfferReply { Kabul, KarsiTeklif, Ret, Olmaz }   // Olmaz: para ya da masa yok
    public enum Wish { Kahve, Mola, IyiOyun }

    /// <summary>
    /// Bir aday ya da çalışan (kurucu hariç). İsim ve görünüşü TeamLooks verir, Id ile eşlenir.
    /// Beceri; isim, cinsiyet ve ten renginden bağımsız çekilir.
    /// </summary>
    public class Employee
    {
        public int Id, Desk;                // Desk: Workplaces sırası, 1-5. Adayken 0
        public string Name = "", Trait = "", TraitDescription = "";   // TeamLooks doldurur
        public int Age;
        public Role Role;
        public int Skill = 2;               // 1-3 yıldız
        public float Wage = GameConfig.WagePerDay, Morale = 70;
        public int Games, GamesSinceRaise;
        public Wish Wish;
        public bool HasWorkplace = true;    // masası, sandalyesi ve bilgisayarı var mı, Workplaces günceller. Yoksa çalışamaz
        public float GearSpeed = 1;         // masasındaki bilgisayar, GameState günceller
        public bool WishDone, InsistsOnWage; // InsistsOnWage: karşı teklif verdi, düşüğü artık kabul etmez

        public float Speed => !HasWorkplace ? 0 : TeamConfig.SkillSpeed[Skill - 1]
            * GearSpeed * (Morale >= TeamConfig.HappyFrom ? TeamConfig.HappySpeed : Unhappy ? TeamConfig.UnhappySpeed : 1);
        public bool Unhappy => Morale < TeamConfig.UnhappyBelow;    // ekranda kırmızı isim
        public bool WillLeave => Morale < TeamConfig.LeaveBelow;
        public bool WantsRaise => GamesSinceRaise >= TeamConfig.RaiseEvery;
        public float RaiseAsk => Math.Min(Wage * TeamConfig.RaiseCap, Math.Max(TeamConfig.RaiseMin, TeamConfig.Round(Wage * TeamConfig.RaiseRate)));
        public float WageFor(Offer offer) => TeamConfig.Round(Wage * TeamConfig.OfferRate[(int)offer]);

        public void AddMorale(float v) => Morale = ReleaseMarket.Clamp(Morale + v, 0, 100);
    }

    /// <summary>06-EKIP.md içindeki bütün sayılar.</summary>
    public static class TeamConfig
    {
        // Sıra: 1, 2, 3 yıldız
        public static readonly float[] SkillChance = { 0.45f, 0.40f, 0.15f };
        public static readonly float[] SkillSpeed = { 0.80f, 1.00f, 1.25f };
        public static readonly float[] SkillWage = { 0.75f, 1.00f, 1.35f };
        public const float ProgrammerWage = 1.05f, DesignerWage = 0.95f, WagePerTeammate = 0.03f, WageSpread = 0.05f;
        public const int Candidates = 3;
        public const float RerollCost = 50;

        // Sıra: Dusuk, Istedigi, Comert
        public static readonly float[] OfferRate = { 0.90f, 1.00f, 1.15f };
        public static readonly float[] OfferMorale = { 60, 70, 85 };
        public const float LowAccept = 0.50f, LowCounter = 0.35f;   // kalanı ret

        public const int RaiseEvery = 2;
        public const float RaiseRate = 0.10f, RaiseMin = 0.10f, RaiseCap = 0.25f, RaiseYes = 15, RaiseNo = -35;

        public const float HappyFrom = 85, HappySpeed = 1.05f, UnhappyBelow = 40, UnhappySpeed = 0.9f, LeaveBelow = 25;
        public const float GoodGameFrom = 8, GoodGame = 10, BadGameBelow = 5, BadGame = -10;
        public const float WishMet = 15, WishMissed = -5;
        public const int WishPatience = 2;                          // bu kadar oyun boyunca istek beklenir

        public static readonly string[] WishNames = { "Kahve makinesi", "Projede mola", "8 ve üstü puan" };

        public static float Round(float v) => (float)Math.Round(v * 20) / 20;

        public static Employee Roll(Role role, int paidTeam, bool atLeastTwoStars, Random r)
        {
            double x = r.NextDouble();
            int skill = x < SkillChance[0] ? 1 : x < SkillChance[0] + SkillChance[1] ? 2 : 3;
            if (atLeastTwoStars && skill < 2) skill = 2;
            float wage = SkillWage[skill - 1] * (role == Role.Programci ? ProgrammerWage : DesignerWage)
                * (1 + WagePerTeammate * paidTeam) * (1 + WageSpread * ((float)r.NextDouble() * 2 - 1));
            return new Employee { Role = role, Skill = skill, Wage = Round(wage), Wish = (Wish)r.Next(WishNames.Length) };
        }
    }
}
