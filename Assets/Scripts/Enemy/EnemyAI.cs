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
    private RangeEnemy rangeEnemy;

    public float AttackRange => attackRange;
    public EnemyState CurrentState => currentState;
    public bool IsChasing => currentState == EnemyState.Chase;
    public bool IsAttacking => currentState == EnemyState.Attack;
    public Transform Player => player;

    private void Awake()
    {
        enemyCombat = GetComponent<EnemyCombat>();
        enemyMovement = GetComponent<EnemyMovement>();
        rangeEnemy = GetComponent<RangeEnemy>();

        SyncAttackRange();
        EnsurePlayerReference();
    }

    private void OnValidate()
    {
        if (attackRange < 0f) attackRange = 0f;
        if (chaseRange < attackRange) chaseRange = attackRange;

        enemyCombat = GetComponent<EnemyCombat>();
        rangeEnemy = GetComponent<RangeEnemy>();
        SyncAttackRange();
    }

    public void SyncAttackRange()
    {
        enemyCombat?.SetAttackRange(attackRange);
        rangeEnemy?.SetAttackRange(attackRange);
    }

    private void Update()
    {
        if (!EnsurePlayerReference())
        {
            ChangeState(EnemyState.Idle);
            SetMovementLock(true);
            return;
        }

        UpdateState();

        switch (currentState)
        {
            case EnemyState.Idle:
                SetMovementLock(true);
                break;

            case EnemyState.Chase:
                if (enemyCombat == null || !enemyCombat.IsAttacking)
                {
                    SetMovementLock(false);
                }
                break;

            case EnemyState.Attack:
                SetMovementLock(true);
                enemyCombat?.TryStartAttack(player);
                break;
        }
    }

    private bool EnsurePlayerReference()
    {
        if (player != null) return true;

        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
        if (playerObject == null) return false;

        player = playerObject.transform;
        return true;
    }

    private void UpdateState()
    {
        float sqrDistance = ((Vector2)player.position - (Vector2)transform.position).sqrMagnitude;

        if (sqrDistance <= attackRange * attackRange)
        {
            ChangeState(EnemyState.Attack);
        }
        else if (sqrDistance <= chaseRange * chaseRange)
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
        SetMovementLock(newState == EnemyState.Attack);
    }

    private void SetMovementLock(bool locked)
    {
        enemyMovement?.SetAttackLock(locked);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1f, 0.9f, 0f, 0.2f);
        Gizmos.DrawWireSphere(transform.position, chaseRange);

        Gizmos.color = new Color(1f, 0.2f, 0.2f, 0.35f);
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}