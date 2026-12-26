using UnityEngine;

/// <summary>
/// Sürükleyince kamerayı odanın merkezi etrafında yatayda döndürür. İzometrik eğim sabit kalır.
/// </summary>
public class CameraOrbit : MonoBehaviour
{
    [SerializeField] PointerInput pointer;
    [SerializeField] Vector3 pivot;
    [Tooltip("İmleç ekranı boydan boya geçince kamera kaç derece döner.")]
    [SerializeField] float degreesPerScreenWidth = 270f;

    void OnEnable()
    {
        pointer.Dragged += Rotate;
    }

    void OnDisable()
    {
        pointer.Dragged -= Rotate;
    }

    void Rotate(Vector2 delta)
    {
        transform.RotateAround(pivot, Vector3.up, delta.x / Screen.width * degreesPerScreenWidth);
    }
}
