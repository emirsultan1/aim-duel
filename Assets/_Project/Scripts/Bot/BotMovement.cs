using UnityEngine;

namespace AimDuel.Bot
{
    /// <summary>
    /// Random strafing target bot. Needs a CharacterController on the same object.
    /// Picks a random direction for a random duration, sometimes jumps or crouches,
    /// and stays inside the arena radius.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public class BotMovement : MonoBehaviour
    {
        [Header("Difficulty")]
        [SerializeField] private float moveSpeed = 6f;
        [SerializeField] private Vector2 directionDuration = new Vector2(0.2f, 1.2f);
        [Range(0f, 1f)] [SerializeField] private float jumpChance = 0.15f;
        [Range(0f, 1f)] [SerializeField] private float crouchChance = 0.1f;

        [Header("Physics")]
        [SerializeField] private float jumpHeight = 1.2f;
        [SerializeField] private float gravity = -20f;
        [SerializeField] private float standHeight = 2f;
        [SerializeField] private float crouchHeight = 1.2f;

        [Header("Arena")]
        [SerializeField] private Vector3 arenaCenter = Vector3.zero;
        [SerializeField] private float arenaRadius = 18f;

        [Tooltip("Optional: the player, so the bot faces them and strafes sideways.")]
        [SerializeField] private Transform target;

        private CharacterController controller;
        private Vector3 moveDirection;
        private float verticalVelocity;
        private float changeTimer;

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
        }

        private void Update()
        {
            FaceTarget();

            changeTimer -= Time.deltaTime;
            if (changeTimer <= 0f) PickNewMove();

            KeepInsideArena();

            if (controller.isGrounded && verticalVelocity < 0f)
                verticalVelocity = -2f;
            verticalVelocity += gravity * Time.deltaTime;

            Vector3 velocity = moveDirection * moveSpeed + Vector3.up * verticalVelocity;
            controller.Move(velocity * Time.deltaTime);
        }

        private void PickNewMove()
        {
            changeTimer = Random.Range(directionDuration.x, directionDuration.y);

            // Strafe relative to the player if we have one, otherwise any direction.
            Vector3 right = target != null ? transform.right : Vector3.right;
            Vector3 forward = target != null ? transform.forward : Vector3.forward;

            float side = Random.Range(-1f, 1f);
            float depth = Random.Range(-0.3f, 0.3f); // mostly sideways, a bit in/out
            moveDirection = (right * side + forward * depth).normalized;

            if (controller.isGrounded && Random.value < jumpChance)
                verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);

            controller.height = Random.value < crouchChance ? crouchHeight : standHeight;
        }

        private void KeepInsideArena()
        {
            Vector3 flatOffset = transform.position - arenaCenter;
            flatOffset.y = 0f;

            if (flatOffset.magnitude > arenaRadius)
            {
                moveDirection = -flatOffset.normalized;
                changeTimer = Mathf.Max(changeTimer, 0.3f);
            }
        }

        private void FaceTarget()
        {
            if (target == null) return;

            Vector3 look = target.position - transform.position;
            look.y = 0f;
            if (look.sqrMagnitude > 0.01f)
                transform.rotation = Quaternion.LookRotation(look);
        }
    }
}
