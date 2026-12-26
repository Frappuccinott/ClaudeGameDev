using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using static UIFactory;

/// <summary>Para yazısı, Market butonu, market menüsü ve inşaat modu çubuğu. Hepsi kodla kurulur.</summary>
public class BuildUI : MonoBehaviour
{
    static readonly Color CancelColor = new Color(0.8f, 0.3f, 0.28f);
    static readonly Color BackdropColor = new Color(0f, 0f, 0f, 0.35f);
    static readonly Vector2 Center = new Vector2(0.5f, 0.5f);

    readonly List<(Button button, int price)> cards = new List<(Button, int)>();
    Text moneyText;
    Text buildText;
    GameObject backdrop;
    GameObject marketButton;
    GameObject marketPanel;
    GameObject buildBar;

    public event Action<FurnitureItem> BuyRequested;
    public event Action CancelRequested;

    public void Create()
    {
        Transform root = CreateCanvas("BuildCanvas", transform, 0);

        // Market açıkken arkayı karartır, dışarı tıklanınca marketi kapatır ve tıklamayı oyuna geçirmez.
        Button backdropButton = CreateButton("Backdrop", root, "", BackdropColor, Vector2.zero, Vector2.zero, Vector2.zero, CloseMarket);
        backdropButton.transition = Selectable.Transition.None;
        ((RectTransform)backdropButton.transform).anchorMax = Vector2.one;
        backdrop = backdropButton.gameObject;

        RectTransform moneyBox = CreateBox("Money", root, PanelColor, new Vector2(0f, 1f), new Vector2(20f, -20f), new Vector2(190f, 48f));
        moneyText = CreateText(moneyBox, "", 22);

        marketButton = CreateButton("MarketButton", root, "Market", AccentColor, new Vector2(1f, 0f),
            new Vector2(-20f, 20f), new Vector2(170f, 56f), OpenMarket).gameObject;

        CreateMarket(root);

        RectTransform bar = CreateBox("BuildBar", root, PanelColor, new Vector2(0.5f, 0f), new Vector2(0f, 20f), new Vector2(820f, 56f));
        buildBar = bar.gameObject;
        buildText = CreateText(bar, "", 18);
        buildText.rectTransform.offsetMax = new Vector2(-130f, 0f);
        CreateButton("Cancel", bar, "Vazgeç", CancelColor, new Vector2(1f, 0.5f), new Vector2(-8f, 0f),
            new Vector2(115f, 40f), () => CancelRequested?.Invoke());

        ShowNormalMode();
    }

    void CreateMarket(Transform root)
    {
        const int columns = 3;
        const float cardWidth = 180f;
        const float cardHeight = 150f;
        const float gap = 16f;
        const float header = 64f;

        FurnitureItem[] items = FurnitureCatalog.Items;
        int rows = Mathf.CeilToInt(items.Length / (float)columns);
        var size = new Vector2(columns * (cardWidth + gap) + gap, header + rows * (cardHeight + gap));
        var topLeft = new Vector2(0f, 1f);

        RectTransform panel = CreateBox("Market", root, PanelColor, Center, Vector2.zero, size);
        marketPanel = panel.gameObject;

        RectTransform title = CreateBox("Title", panel, Color.clear, topLeft, Vector2.zero, new Vector2(size.x, header));
        CreateText(title, "Market", 26);
        CreateButton("Close", panel, "X", CancelColor, Vector2.one, new Vector2(-14f, -14f), new Vector2(36f, 36f), CloseMarket);

        for (int i = 0; i < items.Length; i++)
        {
            FurnitureItem item = items[i];
            var position = new Vector2(
                gap + i % columns * (cardWidth + gap),
                -header - i / columns * (cardHeight + gap));

            Button card = CreateButton(item.Name, panel, $"{item.Name}\n{item.Price}", CardColor, topLeft, position,
                new Vector2(cardWidth, cardHeight), () => BuyRequested?.Invoke(item));
            card.GetComponentInChildren<Text>().rectTransform.offsetMax = new Vector2(0f, -70f);

            RectTransform swatch = CreateBox("Swatch", card.transform, item.Color, new Vector2(0.5f, 1f),
                new Vector2(0f, -18f), new Vector2(54f, 54f));
            swatch.GetComponent<Image>().raycastTarget = false;
            cards.Add((card, item.Price));
        }
    }

    public void SetMoney(int money)
    {
        moneyText.text = $"Para: {money}";
        foreach ((Button button, int price) in cards) button.interactable = money >= price;
    }

    void OpenMarket()
    {
        marketPanel.SetActive(true);
        backdrop.SetActive(true);
    }

    public void CloseMarket()
    {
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
