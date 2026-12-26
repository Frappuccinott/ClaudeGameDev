using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// Sol tıklanan noktaya NavMesh üzerinden yürütür.
/// Karakter "Ignore Raycast" katmanında durmalı, yoksa tıklama kendisine çarpar.
/// </summary>
[RequireComponent(typeof(NavMeshAgent))]
public class ClickToMove : MonoBehaviour
{
    [SerializeField] PointerInput pointer;
    [SerializeField] Camera worldCamera;
    [SerializeField] LayerMask clickMask = Physics.DefaultRaycastLayers;
    [Tooltip("Tıklanan yer yürünebilir değilse en yakın zemin bu mesafe içinde aranır.")]
    [SerializeField] float snapDistance = 1f;

    const float MaxRayDistance = 200f;

    NavMeshAgent agent;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    void OnEnable()
    {
        pointer.Clicked += MoveTo;
    }

    void OnDisable()
    {
        pointer.Clicked -= MoveTo;
    }

    void MoveTo(Vector2 screenPosition)
    {
        Ray ray = worldCamera.ScreenPointToRay(screenPosition);
        if (!Physics.Raycast(ray, out RaycastHit hit, MaxRayDistance, clickMask, QueryTriggerInteraction.Ignore)) return;
        if (!NavMesh.SamplePosition(hit.point, out NavMeshHit target, snapDistance, agent.areaMask)) return;

        agent.SetDestination(target.position);
    }
}
