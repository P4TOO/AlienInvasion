using UnityEngine;

namespace TopDown.Shooting
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class Projectile : MonoBehaviour
    {
        [Header("Movement Stats")]
        [SerializeField] private float speed = 10f;
        [SerializeField] private float lifetime = 2f;

        private Rigidbody2D body;
        private float lifeTimer;

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
        }

        public void ShootBullet(Transform shootPoint)
        {
            lifeTimer = 0;
            body.linearVelocity = Vector2.zero;
            transform.position = shootPoint.position;
            transform.rotation = shootPoint.rotation;
            gameObject.SetActive(true);

            body.AddForce(-transform.up * speed, ForceMode2D.Impulse);
        }

        private void OnTriggerEnter2D(Collider2D collision)
        {
            Debug.Log("Bullet hit: " + collision.name);

            // 1. Ignore collectables
            if (collision.GetComponent<Collectable>())
                return; // Do nothing, let the bullet pass through

            // 2. Enemy hit
            if (collision.GetComponent<EnemyMovement>())
            {
                HealthController healthController = collision.GetComponent<HealthController>();
                healthController.TakeDamage(10);
                Destroy(gameObject);
                return;
            }

            // 3. Anything else -> bullet dies
            Destroy(gameObject);
        }

    

        private void Update()
        {
            lifeTimer += Time.deltaTime;
            if (lifeTimer >= lifetime)
                gameObject.SetActive(false);
        }
    }
}
