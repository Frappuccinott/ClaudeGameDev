using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

/// <summary>Kodla kurulan arayüzlerin ortak parçaları: canvas, kutu, yazı, buton.</summary>
public static class UIFactory
{
    public static readonly Color PanelColor = new Color(0.12f, 0.13f, 0.18f, 0.96f);
    public static readonly Color CardColor = new Color(0.22f, 0.24f, 0.32f);
    public static readonly Color AccentColor = new Color(0.95f, 0.7f, 0.15f);

    public static Transform CreateCanvas(string name, Transform parent, int sortingOrder)
    {
        if (UnityEngine.Object.FindAnyObjectByType<EventSystem>() == null)
            new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));

        var canvasObject = new GameObject(name, typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvasObject.transform.SetParent(parent, false);
        var canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = sortingOrder;
        var scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280f, 720f);
        scaler.matchWidthOrHeight = 0.5f;
        return canvasObject.transform;
    }

    public static RectTransform CreateBox(string name, Transform parent, Color color, Vector2 anchor, Vector2 position, Vector2 size)
    {
        var box = new GameObject(name, typeof(Image));
        box.GetComponent<Image>().color = color;
        var rect = (RectTransform)box.transform;
        rect.SetParent(parent, false);
        rect.anchorMin = rect.anchorMax = rect.pivot = anchor;
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        return rect;
    }

    public static Text CreateText(Transform parent, string content, int fontSize)
    {
        var text = new GameObject("Text", typeof(Text)).GetComponent<Text>();
        text.font = UISkin.Font;
        text.fontSize = fontSize;
        text.alignment = TextAnchor.MiddleCenter;
        text.color = Color.white;
        text.text = content;
        text.raycastTarget = false;
        RectTransform rect = text.rectTransform;
        rect.SetParent(parent, false);
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
        return text;
    }

    public static Button CreateButton(string name, Transform parent, string label, Color color, Vector2 anchor, Vector2 position,
        Vector2 size, Action onClick)
    {
        RectTransform rect = CreateBox(name, parent, color, anchor, position, size);
        var button = rect.gameObject.AddComponent<Button>();
        // Boşluk veya Enter son tıklanan butonu yeniden tetiklemesin.
        button.navigation = new Navigation { mode = Navigation.Mode.None };
        button.onClick.AddListener(() =>
        {
            EventSystem.current.SetSelectedGameObject(null);
            onClick();
        });
        if (size != Vector2.zero) UISkin.MakeRound(rect, 6);
        UISkin.Paint(button);
        CreateText(rect, label, 20);
        return button;
    }
}
