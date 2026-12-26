using System;

/// <summary>İşe alınabilecek bir kişi.</summary>
public class Candidate
{
    public WorkArea Area;
    public string Name;
    public int Age;
    public string Trait;
    public string TraitDescription;
    // 1 ile 5 arası.
    public int Speed;
    public int Quality;
    // İşe alınırken ve sonra her ay ödenir.
    public int MonthlySalary;
    // Bir sonraki maaşın oyun tarihi. Yalnızca işe alınınca anlamlıdır.
    public DateTime NextPayday;
}
