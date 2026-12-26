using System;
using System.Collections.Generic;
using Random = UnityEngine.Random;

/// <summary>Rastgele adaylar üretir. Aynı listede ad ve kişilik tekrar etmez.</summary>
public static class CandidateGenerator
{
    // Maaş 40 ile 120 arasında çıkar, iyi aday pahalıdır.
    const int BaseSalary = 20;
    const int SalaryPerPoint = 10;

    static readonly string[] FirstNames =
    {
        "Ada", "Arda", "Aslı", "Baran", "Burcu", "Can", "Ceren", "Deniz", "Derya", "Ece", "Efe", "Elif",
        "Emre", "Gizem", "Kaan", "Kerem", "Lara", "Mert", "Naz", "Onur", "Pelin", "Selin", "Tuna", "Zeynep"
    };

    static readonly string[] LastNames =
    {
        "Acar", "Aksoy", "Arslan", "Aydın", "Bulut", "Çelik", "Demir", "Doğan", "Erdem", "Güneş",
        "Kaplan", "Kaya", "Koç", "Korkmaz", "Özkan", "Polat", "Şahin", "Tekin", "Yalçın", "Yıldız"
    };

    static readonly (string name, string description)[] Traits =
    {
        ("Mükemmeliyetçi", "Son pikseli düzeltmeden işi teslim etmez."),
        ("Neşeli", "Ofisin moralini yüksek tutar, şakası bitmez."),
        ("İçine kapanık", "Kulaklığını takar, sessizce çok iş çıkarır."),
        ("Gece kuşu", "En iyi fikirleri gece yarısından sonra gelir."),
        ("Hırslı", "Hep daha büyük projelerin peşinde koşar."),
        ("Dağınık", "Masası karışıktır ama aradığını hep bulur."),
        ("Planlı", "Her gününü yapılacaklar listesiyle yönetir."),
        ("Meraklı", "Yeni çıkan her aracı ilk o dener."),
        ("İnatçı", "Fikrini değiştirmek için iyi bir sebep ister."),
        ("Takım oyuncusu", "Kendi işi bitince arkadaşlarına yardım eder."),
        ("Kahve bağımlısı", "Üçüncü fincandan önce konuşmaz."),
        ("Hayalperest", "Uçuk fikirleri vardır, bazıları gerçekten tutar.")
    };

    public static int RollAge() => Random.Range(20, 46);

    /// <summary>Kullanılmamış bir kişilik seçer. Hepsi kullanıldıysa tekrar edebilir.</summary>
    public static (string name, string description) PickTrait(ICollection<string> usedTraits)
    {
        var traits = Shuffled(Traits);
        foreach (var trait in traits)
            if (!usedTraits.Contains(trait.name)) return trait;
        return traits[0];
    }

    public static Candidate[] Create(WorkArea area, int count, ICollection<string> usedNames)
    {
        string[] firstNames = Shuffled(FirstNames);
        (string name, string description)[] traits = Shuffled(Traits);
        var candidates = new Candidate[count];

        for (int i = 0; i < count; i++)
        {
            int speed = Random.Range(1, 6);
            int quality = Random.Range(1, 6);
            candidates[i] = new Candidate
            {
                Area = area,
                Name = CreateName(firstNames[i], usedNames),
                Age = RollAge(),
                Trait = traits[i].name,
                TraitDescription = traits[i].description,
                Speed = speed,
                Quality = quality,
                MonthlySalary = BaseSalary + (speed + quality) * SalaryPerPoint
            };
        }
        return candidates;
    }

    /// <summary>Kullanılmamış bir soyadı arar. Hepsi doluysa ad tekrar edebilir.</summary>
    static string CreateName(string firstName, ICollection<string> usedNames)
    {
        int start = Random.Range(0, LastNames.Length);
        for (int i = 0; i < LastNames.Length; i++)
        {
            string name = $"{firstName} {LastNames[(start + i) % LastNames.Length]}";
            if (!usedNames.Contains(name)) return name;
        }
        return $"{firstName} {LastNames[start]}";
    }

    static T[] Shuffled<T>(T[] source)
    {
        var result = (T[])source.Clone();
        for (int i = result.Length - 1; i > 0; i--)
        {
            int other = Random.Range(0, i + 1);
            (result[i], result[other]) = (result[other], result[i]);
        }
        return result;
    }
}
