using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>Arayüzün görünüşü: renkler, yazı tipi, yuvarlak köşe, ikonlar ve basılan tuş. Renkler ofisteki CREATE / CODE / PLAY / PEOPLE bloklarından.</summary>
public static class UISkin
{
    public static readonly Color Ink = Rgb(0x23242E), Coal = Rgb(0x34343F), Line = Rgb(0x1B1C24), Face = Rgb(0xC9C8CF), Shade = Rgb(0xB7B5BF), Mute = Rgb(0x9C99A6);
    public static readonly Color Lite = Rgb(0xF1F0F3), Dim = Rgb(0x4C4A56), Yellow = Rgb(0xF7C331), Teal = Rgb(0x1E8C71), Magenta = Rgb(0xC2337F), Blue = Rgb(0x4A5DC4);
    public static readonly Color Purple = Rgb(0x7B3295), Red = Rgb(0xC0392F), Mint = Rgb(0x8FD18A);

    // ikonlar.png: 8 sütun, 6 satır
    static readonly string[] Icons = ("payments event star bolt pause play_arrow fast_forward description newspaper person_add groups coffee apartment calendar_month chair code "
        + "brush campaign movie article flag explore castle gps_fixed shield widgets close help remove add check sports_soccer auto_fix_high music_note public computer "
        + "table_restaurant yard grid_view refresh favorite trending_up mic speed emoji_events lock").Split(' ');

    static readonly Dictionary<int, Sprite> rounds = new Dictionary<int, Sprite>();
    static Font font;
    static Texture2D atlas;

    public static Color Rgb(int hex) => new Color((hex >> 16 & 255) / 255f, (hex >> 8 & 255) / 255f, (hex & 255) / 255f);

    public static Font Font
    {
        get
        {
            if (font == null) font = Resources.Load<Font>("Fonts/Dosis-Bold");
            if (font == null) font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            return font;
        }
    }

    /// <summary>Her boya uyan, köşesi radius birim yuvarlak beyaz kutu.</summary>
    public static Sprite Round(int radius)
    {
        if (rounds.TryGetValue(radius, out var sprite) && sprite != null) return sprite;
        int r = radius * 2, size = r * 2 + 2;                  // iki kat çözünürlük, kenar pürüzsüz
        var texture = new Texture2D(size, size, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.HideAndDontSave };
        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float dx = Mathf.Max(r - x - 0.5f, x + 0.5f - (size - r), 0), dy = Mathf.Max(r - y - 0.5f, y + 0.5f - (size - r), 0);
                texture.SetPixel(x, y, new Color(1, 1, 1, Mathf.Clamp01(r - Mathf.Sqrt(dx * dx + dy * dy) + 0.5f)));
            }
        texture.Apply();
        sprite = Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 200, 0, SpriteMeshType.FullRect, Vector4.one * r);
        rounds[radius] = sprite;
        return sprite;
    }

    public static void MakeRound(Component box, int radius)
    {
        var image = box.GetComponent<Image>();
        image.sprite = Round(radius);
        image.type = Image.Type.Sliced;
    }

    /// <summary>Ortası (x, y) olan ikon. Konum üst sol köşeden, y aşağı doğru.</summary>
    public static RawImage Icon(Transform parent, string name, float x, float y, float size, Color color)
    {
        if (atlas == null) atlas = Resources.Load<Texture2D>("UI/ikonlar");
        var icon = new GameObject("İkon " + name, typeof(RawImage)).GetComponent<RawImage>();
        icon.texture = atlas;
        SetIcon(icon, name);
        icon.color = color;
        icon.raycastTarget = false;
        var r = icon.rectTransform;
        r.SetParent(parent, false);
        r.anchorMin = r.anchorMax = new Vector2(0, 1);
        r.pivot = new Vector2(0.5f, 0.5f);
        r.anchoredPosition = new Vector2(x, -y);
        r.sizeDelta = new Vector2(size, size);
        return icon;
    }

    public static void SetIcon(RawImage icon, string name)
    {
        int i = Mathf.Max(0, Array.IndexOf(Icons, name));
        icon.uvRect = new Rect(i % 8 / 8f, 1 - (i / 8 + 1) / 6f, 1 / 8f, 1 / 6f);
    }

    /// <summary>Koyu zeminde beyaz, açık zeminde koyu yazı.</summary>
    public static Color On(Color background) => background.grayscale < 0.55f ? Color.white : Ink;

    public static void Paint(Button button)
    {
        var colors = button.colors;
        colors.highlightedColor = new Color(0.92f, 0.92f, 0.94f);
        colors.pressedColor = new Color(0.8f, 0.8f, 0.84f);
        colors.selectedColor = Color.white;
        colors.disabledColor = new Color(0.78f, 0.78f, 0.8f);
        colors.fadeDuration = 0.05f;
        button.colors = colors;
    }
}

/// <summary>Tuşun altındaki kalın kenar: rengi yüzü izler, basınca tuş iner.</summary>
public class KeyCap : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    Image face, edge;
    Vector2 rest;

    public void Init(Image keyFace, Image keyEdge)
    {
        face = keyFace;
        edge = keyEdge;
        rest = face.rectTransform.anchoredPosition;
        LateUpdate();
    }

    void LateUpdate()
    {
        var c = face.color * 0.62f;
        c.a = 1;
        if (edge.color != c) edge.color = c;
    }

    public void OnPointerDown(PointerEventData e) { if (GetComponent<Button>().interactable) face.rectTransform.anchoredPosition = rest + Vector2.down * 2; }
    public void OnPointerUp(PointerEventData e) => face.rectTransform.anchoredPosition = rest;
}
