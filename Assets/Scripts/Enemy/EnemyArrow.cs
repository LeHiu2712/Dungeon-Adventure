using UnityEngine;

public class EnemyArrow : MonoBehaviour
{
    [SerializeField] private float speed = 8f;
    [SerializeField] private float lifeTime = 4f;

    private int damage = 25;
    private bool hasHit = false;

    private void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    private void Update()
    {
        // Mũi tên hướng sẵn sang phải nên chỉ cần tịnh tiến theo Vector3.right
        transform.Translate(Vector3.right * speed * Time.deltaTime);
    }

    public void Initialize(int arrowDamage, float arrowSpeed = -1f)
    {
        damage = arrowDamage;
        if (arrowSpeed > 0f) speed = arrowSpeed;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (hasHit) return;

        if (collision.CompareTag("Wall"))
        {
            hasHit = true;
            Destroy(gameObject);
            return;
        }

        if (collision.CompareTag("Player"))
        {
            hasHit = true;
            if (collision.TryGetComponent<PlayerHealth>(out var playerHealth))
            {
                playerHealth.TakeDamage(damage);
            }
            Destroy(gameObject);
        }
    }
}
