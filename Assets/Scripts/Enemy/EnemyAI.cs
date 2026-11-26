using UnityEngine;

public enum EnemyState { Idle, Chase, Attack }

public class EnemyAI : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private float chaseRange = 6f;
    [SerializeField] private float attackRange = 1.5f;

    private EnemyState currentState = EnemyState.Idle;
    private EnemyCombat enemyCombat;
    private EnemyMovement enemyMovement;

    public EnemyState CurrentState => currentState;
    public bool IsChasing => currentState == EnemyState.Chase;
    public bool IsAttacking => currentState == EnemyState.Attack;
    public Transform Player => player;

    private void Awake()
    {
        enemyCombat = GetComponent<EnemyCombat>();
        enemyMovement = GetComponent<EnemyMovement>();

        if (player == null)
        {
            GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
            if (playerObject != null)
            {
                player = playerObject.transform;
            }
        }
    }

    private void Update()
    {
        if (player == null)
        {
            GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
            if (playerObject != null)
            {
                player = playerObject.transform;
            }
            else
            {
                ChangeState(EnemyState.Idle);
                HandleIdle();
                return;
            }
        }

        UpdateState();

        switch (currentState)
        {
            case EnemyState.Idle:
                HandleIdle();
                break;

            case EnemyState.Chase:
                HandleChase();
                break;

            case EnemyState.Attack:
                HandleAttack();
                break;
        }
    }

    private void UpdateState()
    {
        if (player == null) return;

        float sqrDistance = ((Vector2)player.position - (Vector2)transform.position).sqrMagnitude;
        float attackSqrRange = attackRange * attackRange;
        float chaseSqrRange = chaseRange * chaseRange;

        if (sqrDistance <= attackSqrRange)
        {
            ChangeState(EnemyState.Attack);
        }
        else if (sqrDistance <= chaseSqrRange)
        {
            ChangeState(EnemyState.Chase);
        }
        else
        {
            ChangeState(EnemyState.Idle);
        }
    }

    private void ChangeState(EnemyState newState)
    {
        if (currentState == newState) return;
        currentState = newState;

        if (enemyMovement != null)
        {
            enemyMovement.SetAttackLock(newState == EnemyState.Attack);
        }

        Debug.Log(gameObject.name + " State: " + currentState);
    }

    private void HandleIdle()
    {
        if (enemyMovement != null)
        {
            enemyMovement.SetAttackLock(true);
        }
    }

    private void HandleChase()
{
    if (enemyMovement != null && (enemyCombat == null || !enemyCombat.IsAttacking))
    {
        enemyMovement.SetAttackLock(false);
    }
}

    private void HandleAttack()
    {
        if (enemyMovement != null)
        {
            enemyMovement.SetAttackLock(true);
        }

        if (enemyCombat != null && player != null)
        {
            enemyCombat.TryStartAttack(player);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1f, 0.9f, 0f, 0.2f);
        Gizmos.DrawWireSphere(transform.position, chaseRange);

        Gizmos.color = new Color(1f, 0.2f, 0.2f, 0.35f);
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}