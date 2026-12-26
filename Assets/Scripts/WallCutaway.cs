using UnityEngine;

/// <summary>
/// Kamera ile odanın arasında kalan duvarları gizler.
/// Collider da kapanır ki tıklama görünmeyen duvara çarpmasın.
/// Duvarın odanın hangi tarafında olduğu konumundan bulunur, bu yüzden bu bileşen odanın merkezinde durmalı.
/// </summary>
public class WallCutaway : MonoBehaviour
{
    [SerializeField] Transform cameraTransform;
    [SerializeField] Renderer[] walls;

    void LateUpdate()
    {
        foreach (Renderer wall in walls)
        {
            Vector3 outward = wall.transform.position - transform.position;
            outward.y = 0f;
            SetVisible(wall, Vector3.Dot(cameraTransform.forward, outward) > 0f);
        }
    }

    static void SetVisible(Renderer wall, bool visible)
    {
        if (wall.enabled == visible) return;

        wall.enabled = visible;
        if (wall.TryGetComponent(out Collider wallCollider)) wallCollider.enabled = visible;
    }
}
