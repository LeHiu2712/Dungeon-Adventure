using UnityEngine;
public enum EnemyState { Idle, Chase, Attack }
public class EnemyAI : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private float chaseRange = 6f;
    [SerializeField] private float attackRange = 1.5f;
    private EnemyState currentState = EnemyState.Idle;
    public bool IsChasing => currentState == EnemyState.Chase;
    private EnemyCombat enemyCombat;
    public Transform Player => player;
    private void Awake()
    {
        enemyCombat = GetComponent<EnemyCombat>();
        if (player == null)
        {
            GameObject playerObject =
            GameObject.FindGameObjectWithTag("Player");

            if (playerObject != null)
            {
                player = playerObject.transform;
            }
        }
    }
    private void ChangeState(EnemyState newState)
    {
        if (currentState == newState) return;
        currentState = newState;
        Debug.Log(gameObject.name + " State: " + currentState);
    }
    private void UpdateState()
    {
        if (player == null) return;
        float distanceToPlayer = Vector2.Distance(transform.position, player.position);
        if (distanceToPlayer <= attackRange)
        {
            ChangeState(EnemyState.Attack);
            enemyCombat.TryAttackPlayer(new Collision2D());
        }
        else if (distanceToPlayer <= chaseRange)
        {
            ChangeState(EnemyState.Chase);
        }
        else
        {
            ChangeState(EnemyState.Idle);
        }
    }
    private void Update()
    {
        if (player == null)
        {
            ChangeState(EnemyState.Idle);
            return;
        }
        UpdateState();

        switch (currentState)
        {
            case EnemyState.Idle:
                //HandleIdle();
                break;

            case EnemyState.Chase:
                //HandleChase();
                break;

            case EnemyState.Attack:
                //HandleAttack();
                break;
        }
    }
}
