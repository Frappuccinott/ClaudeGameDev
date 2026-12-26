using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

/// <summary>
/// Sol tuşta tıklama ile sürüklemeyi ayırır.
/// Basılıyken imleç eşiği geçerse sürüklemedir, geçmeden bırakılırsa tıklamadır.
/// Fare tekerleğini de buradan duyurur.
/// </summary>
public class PointerInput : MonoBehaviour
{
    [Tooltip("İmleç bu kadar piksel oynayınca tıklama sürüklemeye dönüşür.")]
    [SerializeField] float dragThreshold = 10f;

    /// <summary>Tıklanan ekran konumu (piksel).</summary>
    public event Action<Vector2> Clicked;

    /// <summary>Son kareden bu yana sürükleme miktarı (piksel).</summary>
    public event Action<Vector2> Dragged;

    /// <summary>Tekerlek hareketi, bir diş 1 birim. İleri çevirince artıdır.</summary>
    public event Action<float> Scrolled;

    enum State { Idle, Pressed, Dragging }

    State state;
    Vector2 pressPosition;
    Vector2 lastPosition;

    void Update()
    {
        Mouse mouse = Mouse.current;
        if (mouse == null) return;

        Vector2 position = mouse.position.ReadValue();

        if (mouse.leftButton.wasPressedThisFrame && !IsOverUI())
        {
            state = State.Pressed;
            pressPosition = position;
        }

        if (state == State.Pressed && (position - pressPosition).sqrMagnitude > dragThreshold * dragThreshold)
        {
            state = State.Dragging;
            lastPosition = position;
        }

        if (state == State.Dragging && position != lastPosition)
        {
            Dragged?.Invoke(position - lastPosition);
            lastPosition = position;
        }

        float scroll = mouse.scroll.ReadValue().y;
        if (scroll != 0f && !IsOverUI()) Scrolled?.Invoke(scroll);

        if (!mouse.leftButton.isPressed)
        {
            bool clicked = state == State.Pressed;
            state = State.Idle;
            if (clicked) Clicked?.Invoke(position);
        }
    }

    void OnDisable()
    {
        state = State.Idle;
    }

    static bool IsOverUI()
    {
        return EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
    }
}
