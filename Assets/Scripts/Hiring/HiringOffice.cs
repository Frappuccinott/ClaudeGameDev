using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

/// <summary>
/// Aday listelerini ve işe alınan ekibi tutar, maaşları öder.
/// Sahneye elle eklemek gerekmez, PointerInput olan her sahnede kendini kurar.
/// </summary>
public class HiringOffice : MonoBehaviour
{
    public const int CandidateCount = 5;

    readonly Dictionary<WorkArea, Candidate[]> candidates = new Dictionary<WorkArea, Candidate[]>();
    readonly List<Candidate> team = new List<Candidate>();
    HiringUI ui;
    BuildMode buildMode;
    GameFlow flow;

    public IReadOnlyList<Candidate> Team => team;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Register()
    {
        SceneManager.sceneLoaded -= Install;
        SceneManager.sceneLoaded += Install;
    }

    static void Install(Scene scene, LoadSceneMode mode)
    {
        // GameManager olan sahnede takvim, maaş ve işe alma GameManager'dadır.
        if (FindAnyObjectByType<StartGate.GameManager>() != null) return;
        if (FindAnyObjectByType<PointerInput>() == null || FindAnyObjectByType<HiringOffice>() != null) return;
        new GameObject("HiringOffice").AddComponent<HiringOffice>();
    }

    void Awake()
    {
        ui = gameObject.AddComponent<HiringUI>();
        ui.Create();
        ui.SearchRequested += Search;
        ui.RefreshRequested += Refresh;
        ui.HireRequested += Hire;
        ui.ShowTeam(team);
    }

    void Start()
    {
        // İkisi de bu bileşenle aynı koşulda kurulur, Start'ta hazırdır.
        buildMode = FindAnyObjectByType<BuildMode>();
        flow = FindAnyObjectByType<GameFlow>();
        buildMode.MoneyChanged += ui.SetMoney;
        ui.SetMoney(buildMode.Money);
    }

    void Update()
    {
        // Eşya yerleştirirken işe alım açılmasın.
        ui.SetButtonVisible(!buildMode.IsBuilding);
        PaySalaries();

        Keyboard keyboard = Keyboard.current;
        if (keyboard != null && keyboard.escapeKey.wasPressedThisFrame) ui.Close();
    }

    /// <summary>Ayı dolan herkesin maaşını öder. Alanı biten kişiye maaş işlemez.</summary>
    void PaySalaries()
    {
        foreach (Candidate member in team)
        {
            if (flow.Now < member.NextPayday) continue;
            member.NextPayday = member.NextPayday.AddMonths(1);
            if (flow.GetProgress(member.Area) < 1f) buildMode.ChangeMoney(-member.MonthlySalary);
        }
    }

    /// <summary>Alanın listesi varsa aynısını gösterir. Yeni kişiler yalnızca Yenile ile gelir.</summary>
    void Search(WorkArea area)
    {
        if (candidates.ContainsKey(area)) Show(area);
        else Refresh(area);
    }

    void Refresh(WorkArea area)
    {
        var usedNames = new HashSet<string>(team.Select(member => member.Name));
        // Eski liste ve diğer alanların adayları da sayılır, aynı ad iki kişide çıkmaz.
        foreach (Candidate[] list in candidates.Values)
            usedNames.UnionWith(list.Select(candidate => candidate.Name));

        candidates[area] = CandidateGenerator.Create(area, CandidateCount, usedNames);
        Show(area);
    }

    /// <summary>İlk maaş işe alırken peşin ödenir. Para yetmiyorsa kişi alınmaz.</summary>
    void Hire(Candidate candidate)
    {
        if (team.Contains(candidate) || buildMode.Money < candidate.MonthlySalary) return;
        candidate.NextPayday = flow.Now.AddMonths(1);
        team.Add(candidate);
        flow.AddWorker(candidate);
        buildMode.ChangeMoney(-candidate.MonthlySalary);
        ui.ShowTeam(team);
        Show(candidate.Area);
    }

    void Show(WorkArea area)
    {
        ui.ShowCandidates(candidates[area], team);
    }
}
