using UnityEngine;

public class BossAI : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private float chaseRange = 6f;
    [SerializeField] private float attackRange = 1.5f;
    private BossState currentState = BossState.Idle;
    public bool IsChasing => currentState == BossState.Chase;
    private BossCombat bossCombat;
    public Transform Player => player;

    private void Awake()
    {
        bossCombat = GetComponent<BossCombat>();
        if (player == null)
        {
            GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
            if (playerObject != null)
            {
                player = playerObject.transform;
            }
        }
    }

    private void ChangeState(BossState newState)
    {
        if (currentState == newState) return;
        currentState = newState;
        Debug.Log(gameObject.name + " State: " + currentState);
    }

    private void UpdateState()
    {
        float distance = Vector2.Distance(transform.position, player.position);

        if (distance > chaseRange)
        {
            ChangeState(BossState.Idle);
        }
        else if (distance <= attackRange)
        {
            ChangeState(BossState.Attack);
        }
        else
        {
            ChangeState(BossState.Chase);
        }
    }

    private void Update()
    {
        if (player == null)
        {
            ChangeState(BossState.Idle);
            return;
        }
        UpdateState();

        switch (currentState)
        {
            case BossState.Idle:
                HandleIdle();
                break;

            case BossState.Chase:
                HandleChase();
                break;

            case BossState.Attack:
                HandleAttack();
                break;
        }
    }

    private void HandleIdle() { }
    private void HandleChase() { }

    private void HandleAttack()
    {
        if (bossCombat != null)
        {
            bossCombat.TryAttack(player);
        }
    }

#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        UnityEditor.Handles.color = Color.yellow;
        UnityEditor.Handles.DrawWireDisc(
        transform.position,
        Vector3.forward,
        chaseRange
        );

        UnityEditor.Handles.color = Color.red;
        UnityEditor.Handles.DrawWireDisc(
        transform.position,
        Vector3.forward,
        attackRange
        );
    }
#endif
}
