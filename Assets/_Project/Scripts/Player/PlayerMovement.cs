using UnityEngine;
using UnityEngine.InputSystem;

namespace AimDuel.Player
{
    /// <summary>
    /// First-person movement: WASD strafing, jump (Space), crouch (Left Ctrl, hold).
    /// No sprint or slide — the game is about aim, so movement stays simple and readable.
    /// Needs a CharacterController on the same object. Pairs with PlayerLook for rotation.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public class PlayerMovement : MonoBehaviour
    {
        [Header("Speed")]
        [SerializeField] private float moveSpeed = 6f;
        [SerializeField] private float crouchSpeed = 3f;
        [Tooltip("How fast you reach full speed on the ground. Higher = snappier strafes.")]
        [SerializeField] private float groundAcceleration = 60f;
        [Tooltip("Steering control while in the air (0 = none, 1 = same as ground).")]
        [Range(0f, 1f)] [SerializeField] private float airControl = 0.3f;

        [Header("Jump & gravity")]
        [SerializeField] private float jumpHeight = 1.2f;
        [SerializeField] private float gravity = -20f;

        [Header("Crouch")]
        [SerializeField] private float standHeight = 2f;
        [SerializeField] private float crouchHeight = 1.2f;
        [Tooltip("Camera holder, moved down when crouching.")]
        [SerializeField] private Transform cameraPivot;
        [SerializeField] private float standCameraY = 1.7f;
        [SerializeField] private float crouchCameraY = 1.0f;
        [SerializeField] private float crouchTransitionSpeed = 12f;
        [Tooltip("What counts as a ceiling. Exclude the Player layer.")]
        [SerializeField] private LayerMask obstacleMask = ~0;

        private CharacterController controller;
        private Vector3 horizontalVelocity;
        private float verticalVelocity;
        private bool isCrouching;

        public bool IsGrounded => controller.isGrounded;
        public bool IsCrouching => isCrouching;
        public Vector3 Velocity => horizontalVelocity + Vector3.up * verticalVelocity;

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
            controller.height = standHeight;
            controller.center = new Vector3(0f, standHeight / 2f, 0f);
        }

        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null) return;

            HandleCrouch(keyboard);
            HandleHorizontal(keyboard);
            HandleVertical(keyboard);

            Vector3 velocity = horizontalVelocity + Vector3.up * verticalVelocity;
            controller.Move(velocity * Time.deltaTime);
        }

        private void HandleHorizontal(Keyboard keyboard)
        {
            Vector2 input = Vector2.zero;
            if (keyboard.wKey.isPressed) input.y += 1f;
            if (keyboard.sKey.isPressed) input.y -= 1f;
            if (keyboard.dKey.isPressed) input.x += 1f;
            if (keyboard.aKey.isPressed) input.x -= 1f;
            input = Vector2.ClampMagnitude(input, 1f);

            float speed = isCrouching ? crouchSpeed : moveSpeed;
            Vector3 wishVelocity = (transform.right * input.x + transform.forward * input.y) * speed;

            float accel = controller.isGrounded ? groundAcceleration : groundAcceleration * airControl;
            horizontalVelocity = Vector3.MoveTowards(horizontalVelocity, wishVelocity, accel * Time.deltaTime);
        }

        private void HandleVertical(Keyboard keyboard)
        {
            if (controller.isGrounded && verticalVelocity < 0f)
                verticalVelocity = -2f; // keeps us stuck to the floor

            if (controller.isGrounded && !isCrouching && keyboard.spaceKey.wasPressedThisFrame)
                verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);

            verticalVelocity += gravity * Time.deltaTime;
        }

        private void HandleCrouch(Keyboard keyboard)
        {
            bool wantsCrouch = keyboard.leftCtrlKey.isPressed;

            if (wantsCrouch)
            {
                isCrouching = true;
            }
            else if (isCrouching && CanStandUp())
            {
                isCrouching = false;
            }

            float targetHeight = isCrouching ? crouchHeight : standHeight;
            controller.height = Mathf.Lerp(controller.height, targetHeight, crouchTransitionSpeed * Time.deltaTime);
            controller.center = new Vector3(0f, controller.height / 2f, 0f);

            if (cameraPivot != null)
            {
                float targetY = isCrouching ? crouchCameraY : standCameraY;
                Vector3 local = cameraPivot.localPosition;
                local.y = Mathf.Lerp(local.y, targetY, crouchTransitionSpeed * Time.deltaTime);
                cameraPivot.localPosition = local;
            }
        }

        /// <summary>Don't stand up into a ceiling.</summary>
        private bool CanStandUp()
        {
            // Cast upward from the top of the current (crouched) capsule. Rays don't hit the
            // collider they start inside, so our own CharacterController is ignored.
            Vector3 origin = transform.position + Vector3.up * (controller.height - 0.05f);
            float distance = standHeight - controller.height + 0.1f;
            return !Physics.SphereCast(origin, controller.radius * 0.9f, Vector3.up, out _,
                distance, obstacleMask, QueryTriggerInteraction.Ignore);
        }
    }
}
