using UnityEngine;

/// <summary>
/// Sürükleyince kamerayı odanın merkezi etrafında yatayda döndürür. İzometrik eğim sabit kalır.
/// Fare tekerleği yakınlaştırır ve uzaklaştırır.
/// </summary>
[RequireComponent(typeof(Camera))]
public class CameraOrbit : MonoBehaviour
{
    [SerializeField] PointerInput pointer;
    [SerializeField] Vector3 pivot;
    [Tooltip("İmleç ekranı boydan boya geçince kamera kaç derece döner.")]
    [SerializeField] float degreesPerScreenWidth = 270f;

    [Tooltip("Tekerleğin bir dişi görüntüyü bu oranda büyütür.")]
    [SerializeField] float zoomStep = 1.1f;
    [Tooltip("En yakın görüntü. Kameranın orthographic size değeri.")]
    [SerializeField] float minSize = 2.5f;
    [Tooltip("En uzak görüntü. Kameranın orthographic size değeri.")]
    [SerializeField] float maxSize = 7f;

    Camera orbitCamera;

    void Awake()
    {
        orbitCamera = GetComponent<Camera>();
    }

    void OnEnable()
    {
        pointer.Scrolled += Zoom;
        pointer.Dragged += Rotate;
    }

    void OnDisable()
    {
        pointer.Scrolled -= Zoom;
        pointer.Dragged -= Rotate;
    }

    void Zoom(float scroll)
    {
        float size = orbitCamera.orthographicSize * Mathf.Pow(zoomStep, -scroll);
        orbitCamera.orthographicSize = Mathf.Clamp(size, minSize, maxSize);
    }

    void Rotate(Vector2 delta)
    {
        transform.RotateAround(pivot, Vector3.up, delta.x / Screen.width * degreesPerScreenWidth);
    }
}
