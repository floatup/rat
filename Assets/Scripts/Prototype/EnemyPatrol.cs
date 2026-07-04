using UnityEngine;

namespace RatGame.Prototype
{
    public sealed class EnemyPatrol : MonoBehaviour
    {
        public float MinX;
        public float MaxX;

        [SerializeField] private float speed = 2.0f;

        private int direction = 1;

        private void Update()
        {
            var position = transform.position;
            position.x += direction * speed * Time.deltaTime;

            if (position.x >= MaxX)
            {
                position.x = MaxX;
                direction = -1;
            }
            else if (position.x <= MinX)
            {
                position.x = MinX;
                direction = 1;
            }

            transform.position = position;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            var player = other.GetComponent<PrototypePlayerController>();
            if (player == null)
            {
                return;
            }

            if (player.transform.position.y > transform.position.y + 0.2f && player.VerticalVelocity <= 0f)
            {
                player.BounceFromEnemy();
                Destroy(gameObject);
            }
            else
            {
                player.Die(MarioPrototypeBootstrap.FailureReason.Enemy);
            }
        }
    }
}
