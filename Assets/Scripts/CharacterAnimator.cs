using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// Yürüme hızını Animator'daki "Speed" parametresine yazar (0 = duruyor, 1 = tam hız).
/// Animasyonlu model gelince "Visual" altına konur ve Animator'ı buraya atanır. O zamana kadar boş kalabilir.
/// </summary>
[RequireComponent(typeof(NavMeshAgent))]
public class CharacterAnimator : MonoBehaviour
{
    static readonly int SpeedParameter = Animator.StringToHash("Speed");

    [SerializeField] Animator animator;
    [SerializeField] float dampTime = 0.1f;

    NavMeshAgent agent;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    void Update()
    {
        if (animator == null) return;
        animator.SetFloat(SpeedParameter, agent.velocity.magnitude / agent.speed, dampTime, Time.deltaTime);
    }
}
