using System;
using System.Globalization;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Orta üstteki akış butonları, sağ üstteki tarih ile müzik düğmesi ve sağdaki dört ilerleme çubuğu. Hepsi kodla kurulur.</summary>
public class FlowUI : MonoBehaviour
{
    // Sıralar FlowSpeed ve WorkArea ile aynı olmalı.
    static readonly string[] SpeedLabels = { "Durdur", "Normal", "Hızlı" };
    static readonly (string label, Color color)[] Areas =
    {
        ("Kod", new Color(0.3f, 0.65f, 0.95f)),
        ("Karakter tasarımı", new Color(0.93f, 0.45f, 0.6f)),
        ("Sahne tasarımı", new Color(0.4f, 0.8f, 0.45f)),
        ("Animasyon", new Color(0.7f, 0.5f, 0.95f))
    };

    static readonly CultureInfo Turkish = new CultureInfo("tr-TR");

    readonly Image[] speedButtons = new Image[SpeedLabels.Length];
    readonly RectTransform[] fills = new RectTransform[Areas.Length];
    readonly Text[] percentTexts = new Text[Areas.Length];
    readonly int[] shownPercents = new int[Areas.Length];

    Text dateText;
    DateTime shownDate;

    public event Action<FlowSpeed> SpeedRequested;

    public void Create()
    {
        // Market açılınca bu arayüzün üstünde kalsın.
        Transform root = UIFactory.CreateCanvas("FlowCanvas", transform, -1);
        CreateSpeedButtons(root);
        CreateProgressPanel(root);

        RectTransform dateBox = UIFactory.CreateBox("Date", root, UIFactory.PanelColor, Vector2.one,
            new Vector2(-20f, -20f), new Vector2(240f, 48f));
        dateText = UIFactory.CreateText(dateBox, "", 20);
        CreateMusicButton(root);
    }

    void CreateMusicButton(Transform root)
    {
        Text label = null;
        Button button = UIFactory.CreateButton("Music", root, "", UIFactory.CardColor, Vector2.one,
            new Vector2(-20f, -76f), new Vector2(240f, 36f), () =>
            {
                MusicPlayer.Muted = !MusicPlayer.Muted;
                label.text = MusicLabel();
            });
        label = button.GetComponentInChildren<Text>();
        label.text = MusicLabel();
    }

    static string MusicLabel() => MusicPlayer.Muted ? "Müzik: Kapalı" : "Müzik: Açık";

    void CreateSpeedButtons(Transform root)
    {
        const float width = 100f;
        const float height = 40f;
        const float gap = 8f;

        var size = new Vector2(SpeedLabels.Length * (width + gap) + gap, height + 2f * gap);
        RectTransform bar = UIFactory.CreateBox("SpeedBar", root, UIFactory.PanelColor, new Vector2(0.5f, 1f),
            new Vector2(0f, -20f), size);

        for (int i = 0; i < SpeedLabels.Length; i++)
        {
            var speed = (FlowSpeed)i;
            Button button = UIFactory.CreateButton(speed.ToString(), bar, SpeedLabels[i], UIFactory.CardColor,
                new Vector2(0f, 0.5f), new Vector2(gap + i * (width + gap), 0f), new Vector2(width, height),
                () => SpeedRequested?.Invoke(speed));
            speedButtons[i] = button.image;
        }
    }

    void CreateProgressPanel(Transform root)
    {
        const float width = 240f;
        const float padding = 16f;
        const float rowHeight = 54f;
        const float labelHeight = 24f;
        const float barHeight = 16f;
        const float barWidth = width - 2f * padding;
        var topLeft = new Vector2(0f, 1f);

        RectTransform panel = UIFactory.CreateBox("Progress", root, UIFactory.PanelColor, new Vector2(1f, 0.5f),
            new Vector2(-20f, 0f), new Vector2(width, 2f * padding + Areas.Length * rowHeight));

        for (int i = 0; i < Areas.Length; i++)
        {
            float top = -padding - i * rowHeight;
            RectTransform header = UIFactory.CreateBox(Areas[i].label, panel, Color.clear, topLeft,
                new Vector2(padding, top), new Vector2(barWidth, labelHeight));
            UIFactory.CreateText(header, Areas[i].label, 16).alignment = TextAnchor.MiddleLeft;
            percentTexts[i] = UIFactory.CreateText(header, "%0", 16);
            percentTexts[i].alignment = TextAnchor.MiddleRight;

            RectTransform track = UIFactory.CreateBox("Track", panel, UIFactory.CardColor, topLeft,
                new Vector2(padding, top - labelHeight - 2f), new Vector2(barWidth, barHeight));
            RectTransform fill = UIFactory.CreateBox("Fill", track, Areas[i].color, Vector2.zero, Vector2.zero, Vector2.zero);
            fill.anchorMax = new Vector2(0f, 1f);
            fills[i] = fill;
        }
    }

    public void SetSpeed(FlowSpeed speed)
    {
        for (int i = 0; i < speedButtons.Length; i++)
            speedButtons[i].color = i == (int)speed ? UIFactory.AccentColor : UIFactory.CardColor;
    }

    public void SetDate(DateTime date)
    {
        // Yazı yalnızca saat değişince yenilenir.
        if (date == shownDate) return;
        shownDate = date;
        dateText.text = date.ToString("d MMMM yyyy   HH:mm", Turkish);
    }

    public void SetProgress(WorkArea area, float value)
    {
        int index = (int)area;
        fills[index].anchorMax = new Vector2(value, 1f);

        // Yazı yalnızca yüzde değişince yenilenir, her karede metin üretilmez.
        int percent = Mathf.FloorToInt(value * 100f);
        if (percent == shownPercents[index]) return;
        shownPercents[index] = percent;
        percentTexts[index].text = $"%{percent}";
    }
}
