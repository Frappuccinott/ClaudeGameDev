using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using static UIFactory;

/// <summary>Para yazısı, Market butonu, filtreli market penceresi ve inşaat modu çubuğu. Hepsi kodla kurulur.</summary>
public class BuildUI : MonoBehaviour
{
    // Renkler UISkin'de
    static readonly Color WindowColor = UISkin.Face, TitleColor = UISkin.Teal, RowColor = UISkin.Lite, ShadeColor = UISkin.Shade, InkColor = UISkin.Ink;
    static readonly Color DimColor = UISkin.Dim, HighlightColor = UISkin.Yellow, GoodColor = UISkin.Teal, CancelColor = UISkin.Red;
    static readonly Color BackdropColor = new Color(0f, 0f, 0f, 0.35f);
    static readonly Vector2 Center = new Vector2(0.5f, 0.5f);
    static readonly Vector2 TopLeft = new Vector2(0f, 1f);

    const string AllGroups = "Hepsi";
    const string OtherGroup = "Dekor";
    static readonly string[] Tabs = { AllGroups, "Bilgisayar", "Masa", "Sandalye", OtherGroup };

    const int Columns = 6;
    const float CardWidth = 180f;
    const float CardHeight = 150f;
    const float Gap = 12f;
    const float TitleHeight = 40f;
    const float FilterHeight = 36f;
    const float ListTop = TitleHeight + FilterHeight + 2f * Gap;

    class Card
    {
        public FurnitureItem Item;
        public Button Button;
        public Image Picture;
        public Text Price;
    }

    readonly List<Card> cards = new List<Card>();
    readonly Image[] tabImages = new Image[Tabs.Length];
    Text moneyText;
    Text marketMoneyText;
    Text buildText;
    Text emptyText;
    Image affordableImage;
    GameObject backdrop;
    GameObject marketButton;
    GameObject marketPanel;
    GameObject marketFrame;
    GameObject buildBar;

    int money;
    string group = AllGroups;
    bool onlyAffordable;

    public event Action<FurnitureItem> BuyRequested;
    public event Action CancelRequested;

    /// <summary>Para dışındaki şart: yükseltilecek masa kaldı mı.</summary>
    public Func<FurnitureItem, bool> CanBuy;

    public void Create()
    {
        // GameManager varken market oyun ekranlarının üstünde açılır ve para üst çubukta yazar.
        bool inGame = StartGate.GameManager.Instance != null;
        Transform root = CreateCanvas("BuildCanvas", transform, inGame ? 5 : 0);

        // Market açıkken arkayı karartır, dışarı tıklanınca marketi kapatır ve tıklamayı oyuna geçirmez.
        Button backdropButton = CreateButton("Backdrop", root, "", BackdropColor, Vector2.zero, Vector2.zero, Vector2.zero, CloseMarket);
        backdropButton.transition = Selectable.Transition.None;
        ((RectTransform)backdropButton.transform).anchorMax = Vector2.one;
        backdrop = backdropButton.gameObject;

        RectTransform moneyBox = CreateBox("Money", root, TitleColor, TopLeft, new Vector2(20f, -20f), new Vector2(190f, 48f));
        moneyText = CreateText(moneyBox, "", 22);
        moneyBox.gameObject.SetActive(!inGame);

        Button market = CreateButton("MarketButton", root, "Market", inGame ? RowColor : HighlightColor, new Vector2(1f, 0f),
            inGame ? new Vector2(-8f, 5f) : new Vector2(-20f, 20f), new Vector2(170f, inGame ? 30f : 56f), OpenMarket);
        SetLabel(market, inGame ? 13 : 20, InkColor);
        if (inGame)
        {
            // GameUI'nin çizdiği Ofis grubunun içindeki tuş
            var place = (RectTransform)market.transform;
            place.anchorMin = place.anchorMax = place.pivot = Vector2.zero;
            place.anchoredPosition = new Vector2(304f, 4f);
            place.sizeDelta = new Vector2(54f, 52f);
            market.GetComponentInChildren<Text>().rectTransform.offsetMax = new Vector2(0f, -30f);
            UISkin.Icon(market.transform, "chair", 27f, 18f, 26f, InkColor);
        }
        marketButton = market.gameObject;

        CreateMarket(root);

        RectTransform bar = CreateBox("BuildBar", root, TitleColor, new Vector2(0.5f, 0f), new Vector2(0f, inGame ? 100f : 20f), new Vector2(820f, 56f));
        UISkin.MakeRound(bar, 10);
        buildBar = bar.gameObject;
        buildText = CreateText(bar, "", 18);
        buildText.rectTransform.offsetMax = new Vector2(-130f, 0f);
        CreateButton("Cancel", bar, "Vazgeç", CancelColor, new Vector2(1f, 0.5f), new Vector2(-8f, 0f),
            new Vector2(115f, 40f), () => CancelRequested?.Invoke());

        ShowNormalMode();
    }

    void CreateMarket(Transform root)
    {
        int rows = Mathf.CeilToInt(FurnitureCatalog.Items.Length / (float)Columns);
        var size = new Vector2(Columns * (CardWidth + Gap) + Gap, ListTop + rows * (CardHeight + Gap));

        RectTransform panel = CreateBox("Market", root, WindowColor, Center, Vector2.zero, size);
        UISkin.MakeRound(panel, 11);
        // Kalın dış kenar: pencerenin arkasında 3 birim büyük koyu kutu
        RectTransform frame = CreateBox("Frame", root, UISkin.Line, Center, Vector2.zero, size + new Vector2(6f, 6f));
        UISkin.MakeRound(frame, 14);
        frame.SetSiblingIndex(panel.GetSiblingIndex());
        marketFrame = frame.gameObject;
        marketPanel = panel.gameObject;

        RectTransform title = CreateBox("Title", panel, TitleColor, TopLeft, Vector2.zero, new Vector2(size.x, TitleHeight));
        UISkin.MakeRound(title, 11);
        CreateBox("Square", title, TitleColor, Vector2.zero, Vector2.zero, new Vector2(size.x, TitleHeight / 2f));
        UISkin.Icon(title, "chair", 24f, TitleHeight / 2f, 26f, Color.white);
        Text titleText = CreateText(title, "Market", 20);
        titleText.alignment = TextAnchor.MiddleLeft;
        titleText.rectTransform.offsetMin = new Vector2(44f, 0f);
        marketMoneyText = CreateText(title, "", 18);
        marketMoneyText.alignment = TextAnchor.MiddleRight;
        marketMoneyText.rectTransform.offsetMax = new Vector2(-TitleHeight - Gap, 0f);
        CreateButton("Close", title, "X", CancelColor, new Vector2(1f, 0.5f), new Vector2(-5f, 0f), new Vector2(30f, 30f), CloseMarket);

        CreateFilters(panel);
        // Kartlar koyu rafta durur
        UISkin.MakeRound(CreateBox("Shelf", panel, UISkin.Coal, TopLeft, new Vector2(Gap / 2f, -ListTop + Gap / 2f), new Vector2(size.x - Gap, size.y - ListTop)), 8);
        foreach (FurnitureItem item in FurnitureCatalog.Items) cards.Add(CreateCard(panel, item));

        RectTransform empty = CreateBox("Empty", panel, Color.clear, TopLeft, new Vector2(0f, -ListTop), new Vector2(size.x, CardHeight));
        emptyText = CreateText(empty, "Bu filtrede eşya yok.", 18);
        emptyText.color = Color.white;
    }

    void CreateFilters(RectTransform panel)
    {
        const float tabWidth = 130f;
        const float tabGap = 4f;
        for (int i = 0; i < Tabs.Length; i++)
        {
            string tab = Tabs[i];
            Button button = CreateButton("Tab " + tab, panel, tab, RowColor, TopLeft,
                new Vector2(Gap + i * (tabWidth + tabGap), -TitleHeight - Gap), new Vector2(tabWidth, FilterHeight), () => SetGroup(tab));
            SetLabel(button, 16, InkColor);
            tabImages[i] = button.image;
        }

        Button affordable = CreateButton("Affordable", panel, "Param yetenler", RowColor, Vector2.one,
            new Vector2(-Gap, -TitleHeight - Gap), new Vector2(180f, FilterHeight), ToggleAffordable);
        SetLabel(affordable, 16, InkColor);
        affordableImage = affordable.image;
    }

    Card CreateCard(Transform panel, FurnitureItem item)
    {
        Button button = CreateButton(item.Name, panel, item.Name, RowColor, TopLeft, Vector2.zero,
            new Vector2(CardWidth, CardHeight), () => BuyRequested?.Invoke(item));
        ColorBlock colors = button.colors;
        colors.highlightedColor = new Color(1f, 0.94f, 0.78f);
        colors.disabledColor = new Color(0.93f, 0.93f, 0.92f);
        button.colors = colors;

        SetLabel(button, 16, InkColor);
        RectTransform label = button.GetComponentInChildren<Text>().rectTransform;
        label.offsetMin = new Vector2(0f, 28f);
        label.offsetMax = new Vector2(0f, -96f);

        Text price = CreateText(button.transform, "", 15);
        price.rectTransform.offsetMin = new Vector2(0f, 6f);
        price.rectTransform.offsetMax = new Vector2(0f, -120f);

        // Beyaz eşyalar beyaz kartta kaybolmasın.
        RectTransform shade = CreateBox("Shade", button.transform, ShadeColor, new Vector2(0.5f, 1f), new Vector2(0f, -4f), new Vector2(CardWidth - 8f, 92f));
        UISkin.MakeRound(shade, 5);
        shade.GetComponent<Image>().raycastTarget = false;

        Sprite icon = StartGate.ShopModels.Icon(item.Name);
        RectTransform picture = CreateBox("Picture", button.transform, icon != null ? Color.white : item.Color, new Vector2(0.5f, 1f),
            new Vector2(0f, icon != null ? -4f : -20f), icon != null ? new Vector2(90f, 90f) : new Vector2(54f, 54f));
        var image = picture.GetComponent<Image>();
        image.sprite = icon;
        image.raycastTarget = false;

        return new Card { Item = item, Button = button, Picture = image, Price = price };
    }

    static void SetLabel(Button button, int fontSize, Color color)
    {
        Text label = button.GetComponentInChildren<Text>();
        label.fontSize = fontSize;
        label.color = color;
    }

    static string GroupOf(FurnitureItem item)
    {
        StartGate.ShopItem shopItem = StartGate.ShopModels.Find(item.Name);
        return shopItem != null ? shopItem.Group : OtherGroup;
    }

    public void SetGroup(string value)
    {
        group = value;
        Refresh();
    }

    public void ToggleAffordable()
    {
        onlyAffordable = !onlyAffordable;
        Refresh();
    }

    public void SetMoney(int value)
    {
        money = value;
        moneyText.text = marketMoneyText.text = $"Para: {money}";
        Refresh();
    }

    /// <summary>Filtreye uyan kartları baştan dizer, alınamayanları soluklaştırır.</summary>
    void Refresh()
    {
        for (int i = 0; i < Tabs.Length; i++) tabImages[i].color = Tabs[i] == group ? HighlightColor : RowColor;
        affordableImage.color = onlyAffordable ? HighlightColor : RowColor;

        int shown = 0;
        foreach (Card card in cards)
        {
            FurnitureItem item = card.Item;
            bool enoughMoney = money >= item.Price;
            bool hasPlace = CanBuy == null || CanBuy(item);
            bool available = enoughMoney && hasPlace;

            card.Button.interactable = available;
            card.Price.text = hasPlace ? item.Price.ToString() : "Takılacak masa yok";
            card.Price.color = !hasPlace ? DimColor : enoughMoney ? GoodColor : CancelColor;
            Color picture = card.Picture.sprite != null ? Color.white : item.Color;
            picture.a = available ? 1f : 0.45f;
            card.Picture.color = picture;

            bool visible = (group == AllGroups || GroupOf(item) == group) && (available || !onlyAffordable);
            card.Button.gameObject.SetActive(visible);
            if (!visible) continue;
            ((RectTransform)card.Button.transform).anchoredPosition = new Vector2(
                Gap + shown % Columns * (CardWidth + Gap),
                -ListTop - shown / Columns * (CardHeight + Gap));
            shown++;
        }
        emptyText.gameObject.SetActive(shown == 0);
    }

    void OpenMarket()
    {
        Refresh();
        marketFrame.SetActive(true);
        marketPanel.SetActive(true);
        backdrop.SetActive(true);
    }

    public void CloseMarket()
    {
        marketFrame.SetActive(false);
        marketPanel.SetActive(false);
        backdrop.SetActive(false);
    }

    public void ShowBuildMode(FurnitureItem item)
    {
        buildText.text = $"{item.Name}:  Sol tık yerleştir   |   R / sağ tık döndür   |   Esc vazgeç";
        CloseMarket();
        marketButton.SetActive(false);
        buildBar.SetActive(true);
    }

    public void ShowNormalMode()
    {
        CloseMarket();
        buildBar.SetActive(false);
        marketButton.SetActive(true);
    }
}
