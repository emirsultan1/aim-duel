using UnityEngine;
using UnityEngine.InputSystem;

namespace AimDuel.Player
{
    public enum SensitivityScale
    {
        CS2,       // 0.022 degrees per mouse count
        Valorant,  // 0.07 degrees per mouse count
        Overwatch  // 0.0066 degrees per mouse count
    }

    /// <summary>
    /// Raw mouse look. Uses raw mouse counts (no smoothing, no acceleration) so players can
    /// copy their sensitivity from CS2 / Valorant / Overwatch and get the same cm/360.
    /// Put this on the player root; assign the camera (child) as cameraPivot.
    /// </summary>
    public class PlayerLook : MonoBehaviour
    {
        [SerializeField] private Transform cameraPivot;
        [SerializeField] private SensitivityScale scale = SensitivityScale.Valorant;
        [SerializeField] private float sensitivity = 0.35f;
        [SerializeField] private bool invertY = false;
        [SerializeField] private float maxPitch = 89f;

        private float yaw;
        private float pitch;

        public float Sensitivity
        {
            get => sensitivity;
            set => sensitivity = Mathf.Max(0.001f, value);
        }

        public SensitivityScale Scale
        {
            get => scale;
            set => scale = value;
        }

        private void Start()
        {
            yaw = transform.eulerAngles.y;
            LockCursor(true);
        }

        private void Update()
        {
            if (Mouse.current == null) return;

            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
                LockCursor(Cursor.lockState != CursorLockMode.Locked);

            if (Cursor.lockState != CursorLockMode.Locked) return;

            // Raw counts since last frame. Do NOT multiply by deltaTime.
            Vector2 delta = Mouse.current.delta.ReadValue();
            float degreesPerCount = sensitivity * Yaw(scale);

            yaw += delta.x * degreesPerCount;
            pitch += (invertY ? delta.y : -delta.y) * degreesPerCount;
            pitch = Mathf.Clamp(pitch, -maxPitch, maxPitch);

            transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            if (cameraPivot != null)
                cameraPivot.localRotation = Quaternion.Euler(pitch, 0f, 0f);
        }

        /// <summary>
        /// Snap the view to a direction (used when respawning). Without this, the stored
        /// yaw would overwrite the spawn rotation on the next frame.
        /// </summary>
        public void SetView(float newYaw, float newPitch = 0f)
        {
            yaw = newYaw;
            pitch = Mathf.Clamp(newPitch, -maxPitch, maxPitch);

            transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            if (cameraPivot != null)
                cameraPivot.localRotation = Quaternion.Euler(pitch, 0f, 0f);
        }

        /// <summary>cm needed for a full 360 turn, for showing in the settings menu.</summary>
        public float Cm360(float dpi)
        {
            float countsPer360 = 360f / (sensitivity * Yaw(scale));
            return countsPer360 / dpi * 2.54f;
        }

        public static float Yaw(SensitivityScale s)
        {
            switch (s)
            {
                case SensitivityScale.CS2: return 0.022f;
                case SensitivityScale.Overwatch: return 0.0066f;
                default: return 0.07f;
            }
        }

        public static void LockCursor(bool locked)
        {
            Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !locked;
        }
    }
}
