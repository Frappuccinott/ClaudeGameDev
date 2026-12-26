using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Ekip butonu ve işe alım penceresi: alan seç, ara, adayı işe al. Hepsi kodla kurulur.</summary>
public class HiringUI : MonoBehaviour
{
    static readonly (WorkArea area, string label)[] Areas =
    {
        (WorkArea.Code, "Programcı"),
        (WorkArea.SceneDesign, "Sahne tasarımcısı"),
        (WorkArea.Animation, "Animasyoncu"),
        (WorkArea.CharacterDesign, "Karakter tasarımcısı")
    };

    static readonly Color CloseColor = new Color(0.8f, 0.3f, 0.28f);
    static readonly Color HireColor = new Color(0.25f, 0.6f, 0.35f);
    static readonly Color BackdropColor = new Color(0f, 0f, 0f, 0.35f);
    static readonly Vector2 TopLeft = new Vector2(0f, 1f);

    const float Width = 1000f;
    const float Gap = 16f;
    const float HeaderHeight = 64f;
    const float ButtonHeight = 44f;
    const float RowHeight = 76f;
    const float RowGap = 8f;
    const float ListTop = HeaderHeight + ButtonHeight + Gap;
    const float ListHeight = HiringOffice.CandidateCount * (RowHeight + RowGap);

    class Row
    {
        public Text Info;
        public Text Stats;
        public Button HireButton;
        public Text HireLabel;
        public Candidate Candidate;
        public bool Hired;
    }

    readonly Image[] areaButtons = new Image[Areas.Length];
    readonly Row[] rows = new Row[HiringOffice.CandidateCount];
    GameObject openButton;
    GameObject window;
    GameObject list;
    GameObject hint;
    Button searchButton;
    Button refreshButton;
    Text teamText;
    WorkArea? selectedArea;
    int money;

    public event Action<WorkArea> SearchRequested;
    public event Action<WorkArea> RefreshRequested;
    public event Action<Candidate> HireRequested;

    public void Create()
    {
        // Buton marketin altında, pencere ise bütün arayüzün üstünde kalır.
        Transform buttonRoot = UIFactory.CreateCanvas("HiringButtonCanvas", transform, -1);
        openButton = UIFactory.CreateButton("HiringButton", buttonRoot, "Ekibe alım", UIFactory.AccentColor,
            new Vector2(1f, 0f), new Vector2(-20f, 86f), new Vector2(170f, 56f), Open).gameObject;

        Transform root = UIFactory.CreateCanvas("HiringCanvas", transform, 1);
        window = root.gameObject;
        CreateWindow(root);

        SelectArea(null);
        Close();
    }

    void CreateWindow(Transform root)
    {
        // Dışarı tıklanınca pencereyi kapatır ve tıklamayı oyuna geçirmez.
        Button backdrop = UIFactory.CreateButton("Backdrop", root, "", BackdropColor, Vector2.zero, Vector2.zero, Vector2.zero, Close);
        backdrop.transition = Selectable.Transition.None;
        ((RectTransform)backdrop.transform).anchorMax = Vector2.one;

        const float height = ListTop + ListHeight + ButtonHeight + Gap;
        var center = new Vector2(0.5f, 0.5f);
        RectTransform panel = UIFactory.CreateBox("Hiring", root, UIFactory.PanelColor, center, Vector2.zero, new Vector2(Width, height));

        RectTransform title = UIFactory.CreateBox("Title", panel, Color.clear, TopLeft, Vector2.zero, new Vector2(Width, HeaderHeight));
        UIFactory.CreateText(title, "Ekibe alım", 26);
        UIFactory.CreateButton("Close", panel, "X", CloseColor, Vector2.one, new Vector2(-14f, -14f), new Vector2(36f, 36f), Close);

        const float areaWidth = 195f;
        for (int i = 0; i < Areas.Length; i++)
        {
            WorkArea area = Areas[i].area;
            areaButtons[i] = UIFactory.CreateButton(area.ToString(), panel, Areas[i].label, UIFactory.CardColor, TopLeft,
                new Vector2(Gap + i * (areaWidth + RowGap), -HeaderHeight), new Vector2(areaWidth, ButtonHeight),
                () => SelectArea(area)).image;
        }

        searchButton = UIFactory.CreateButton("Search", panel, "Ara", HireColor, Vector2.one,
            new Vector2(-Gap, -HeaderHeight), new Vector2(130f, ButtonHeight), () => SearchRequested?.Invoke(selectedArea.Value));

        var listPosition = new Vector2(Gap, -ListTop);
        var listSize = new Vector2(Width - 2f * Gap, ListHeight);
        RectTransform hintBox = UIFactory.CreateBox("Hint", panel, Color.clear, TopLeft, listPosition, listSize);
        UIFactory.CreateText(hintBox, "Önce bir alan seç, sonra Ara'ya bas.", 20);
        hint = hintBox.gameObject;

        RectTransform listBox = UIFactory.CreateBox("List", panel, Color.clear, TopLeft, listPosition, listSize);
        list = listBox.gameObject;
        for (int i = 0; i < rows.Length; i++) rows[i] = CreateRow(listBox, i, listSize.x);

        RectTransform teamBox = UIFactory.CreateBox("Team", panel, Color.clear, Vector2.zero, new Vector2(Gap, Gap * 0.5f),
            new Vector2(800f, ButtonHeight));
        teamText = UIFactory.CreateText(teamBox, "", 16);
        teamText.alignment = TextAnchor.MiddleLeft;

        refreshButton = UIFactory.CreateButton("Refresh", panel, "Yenile", UIFactory.AccentColor, new Vector2(1f, 0f),
            new Vector2(-Gap, Gap * 0.5f), new Vector2(130f, ButtonHeight), () => RefreshRequested?.Invoke(selectedArea.Value));
    }

    Row CreateRow(Transform parent, int index, float width)
    {
        const float statsWidth = 120f;
        const float hireWidth = 120f;
        const float padding = 12f;

        RectTransform card = UIFactory.CreateBox($"Candidate{index}", parent, UIFactory.CardColor, TopLeft,
            new Vector2(0f, -index * (RowHeight + RowGap)), new Vector2(width, RowHeight));

        var row = new Row();
        row.Info = UIFactory.CreateText(card, "", 16);
        row.Info.alignment = TextAnchor.MiddleLeft;
        row.Info.rectTransform.offsetMin = new Vector2(padding, 0f);
        row.Info.rectTransform.offsetMax = new Vector2(-(statsWidth + hireWidth + 3f * padding), 0f);

        RectTransform stats = UIFactory.CreateBox("Stats", card, Color.clear, new Vector2(1f, 0.5f),
            new Vector2(-(hireWidth + 2f * padding), 0f), new Vector2(statsWidth, RowHeight));
        row.Stats = UIFactory.CreateText(stats, "", 16);

        row.HireButton = UIFactory.CreateButton("Hire", card, "İşe al", HireColor, new Vector2(1f, 0.5f),
            new Vector2(-padding, 0f), new Vector2(hireWidth, ButtonHeight), () => HireRequested?.Invoke(row.Candidate));
        row.HireLabel = row.HireButton.GetComponentInChildren<Text>();
        return row;
    }

    void SelectArea(WorkArea? area)
    {
        selectedArea = area;
        for (int i = 0; i < Areas.Length; i++)
            areaButtons[i].color = Areas[i].area == area ? UIFactory.AccentColor : UIFactory.CardColor;

        // Alan değişince eski alanın adayları ekranda kalmasın.
        searchButton.interactable = area.HasValue;
        refreshButton.gameObject.SetActive(false);
        list.SetActive(false);
        hint.SetActive(true);
    }

    public void ShowCandidates(IReadOnlyList<Candidate> candidates, IReadOnlyCollection<Candidate> team)
    {
        for (int i = 0; i < rows.Length; i++)
        {
            Row row = rows[i];
            Candidate candidate = candidates[i];
            row.Candidate = candidate;
            row.Hired = team.Contains(candidate);
            row.Info.text = $"<b>{candidate.Name}</b>, {candidate.Age}\n<b>{candidate.Trait}:</b> {candidate.TraitDescription}";
            row.Stats.text = $"Hız {candidate.Speed}/5\nKalite {candidate.Quality}/5\nMaaş {candidate.MonthlySalary}/ay";
            row.HireLabel.text = row.Hired ? "Ekipte" : "İşe al";
        }
        RefreshHireButtons();
        hint.SetActive(false);
        list.SetActive(true);
        refreshButton.gameObject.SetActive(true);
    }

    /// <summary>Parası yetmeyen adayların butonu kapanır.</summary>
    public void SetMoney(int value)
    {
        money = value;
        RefreshHireButtons();
    }

    void RefreshHireButtons()
    {
        foreach (Row row in rows)
        {
            if (row.Candidate != null)
                row.HireButton.interactable = !row.Hired && money >= row.Candidate.MonthlySalary;
        }
    }

    public void ShowTeam(IReadOnlyCollection<Candidate> team)
    {
        IEnumerable<string> counts = Areas.Select(entry => $"{entry.label}: {team.Count(member => member.Area == entry.area)}");
        teamText.text = "Ekip   " + string.Join("   |   ", counts)
            + $"\nToplam maaş: {team.Sum(member => member.MonthlySalary)}/ay";
    }

    public void SetButtonVisible(bool visible)
    {
        if (openButton.activeSelf != visible) openButton.SetActive(visible);
    }

    void Open()
    {
        window.SetActive(true);
    }

    public void Close()
    {
        window.SetActive(false);
    }
}
