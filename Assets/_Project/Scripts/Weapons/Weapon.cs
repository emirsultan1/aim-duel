using System;
using AimDuel.Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace AimDuel.Weapons
{
    /// <summary>
    /// Hitscan weapon driven by the new Input System (left mouse button).
    /// Put on the player and assign the camera as the aim origin.
    /// Head hitboxes need the tag "Head"; any collider under an object with Health counts as body.
    /// Also tracks accuracy stats for the end-of-round screen.
    /// </summary>
    public class Weapon : MonoBehaviour
    {
        [SerializeField] private WeaponDefinition definition;
        [SerializeField] private Transform aimOrigin;
        [Tooltip("What shots can hit. Exclude the shooter's own layer.")]
        [SerializeField] private LayerMask hitMask = ~0;

        private float nextShotTime;
        private bool inputEnabled = true;

        /// <summary>Fired once per shot (every frame while the beam is held).</summary>
        public event Action Fired;

        /// <summary>(target hit, damage dealt, was headshot, hit point)</summary>
        public event Action<Health, float, bool, Vector3> Hit;

        public WeaponDefinition Definition => definition;
        public WeaponStats Stats { get; } = new WeaponStats();

        /// <summary>True on frames where the beam is held down (for drawing the laser).</summary>
        public bool IsBeamActive { get; private set; }

        public void SetDefinition(WeaponDefinition newDefinition)
        {
            definition = newDefinition;
            nextShotTime = 0f;
            Stats.Reset();
        }

        /// <summary>Turn off shooting during menus, countdowns and the results screen.</summary>
        public void SetInputEnabled(bool enabled)
        {
            inputEnabled = enabled;
            if (!enabled) IsBeamActive = false;
        }

        private void Update()
        {
            IsBeamActive = false;

            if (!inputEnabled || definition == null || aimOrigin == null) return;
            if (Mouse.current == null) return;
            if (Cursor.lockState != CursorLockMode.Locked) return; // don't shoot while in menus

            var trigger = Mouse.current.leftButton;

            switch (definition.fireMode)
            {
                case FireMode.Beam:
                    if (trigger.isPressed)
                    {
                        IsBeamActive = true;
                        bool onTarget = FireRay(definition.bodyDamage * Time.deltaTime);
                        Stats.AddBeamTime(Time.deltaTime, onTarget);
                    }
                    break;

                case FireMode.SemiAuto:
                    if (trigger.wasPressedThisFrame && Time.time >= nextShotTime)
                    {
                        Stats.AddShot(FireRay(definition.bodyDamage));
                        nextShotTime = Time.time + definition.SecondsBetweenShots;
                    }
                    break;

                case FireMode.FullAuto:
                    if (trigger.isPressed && Time.time >= nextShotTime)
                    {
                        Stats.AddShot(FireRay(definition.bodyDamage));
                        nextShotTime = Time.time + definition.SecondsBetweenShots;
                    }
                    break;
            }
        }

        /// <returns>True if the shot hit something with Health.</returns>
        private bool FireRay(float baseDamage)
        {
            Fired?.Invoke();

            Vector3 direction = ApplySpread(aimOrigin.forward, definition.spreadDegrees);

            if (!Physics.Raycast(aimOrigin.position, direction, out RaycastHit hit,
                    definition.range, hitMask, QueryTriggerInteraction.Ignore))
                return false;

            Health target = hit.collider.GetComponentInParent<Health>();
            if (target == null || target.gameObject == gameObject || target.IsDead) return false;

            bool headshot = hit.collider.CompareTag("Head");
            float damage = headshot ? baseDamage * definition.headMultiplier : baseDamage;

            target.TakeDamage(damage, headshot);
            Stats.AddDamage(damage, headshot);
            Hit?.Invoke(target, damage, headshot, hit.point);
            return true;
        }

        private static Vector3 ApplySpread(Vector3 forward, float degrees)
        {
            if (degrees <= 0f) return forward;

            Vector2 offset = UnityEngine.Random.insideUnitCircle * degrees;
            Quaternion spread = Quaternion.Euler(offset.y, offset.x, 0f);
            return (Quaternion.LookRotation(forward) * spread) * Vector3.forward;
        }
    }

    /// <summary>Per-round accuracy numbers for the results screen.</summary>
    public class WeaponStats
    {
        public int ShotsFired { get; private set; }
        public int ShotsHit { get; private set; }
        public float BeamTimeHeld { get; private set; }
        public float BeamTimeOnTarget { get; private set; }
        public float TotalDamage { get; private set; }
        public float HeadshotDamage { get; private set; }

        /// <summary>0–1. Uses time-on-target for the beam, hits/shots for guns.</summary>
        public float Accuracy
        {
            get
            {
                if (BeamTimeHeld > 0f) return BeamTimeOnTarget / BeamTimeHeld;
                return ShotsFired > 0 ? (float)ShotsHit / ShotsFired : 0f;
            }
        }

        public void AddShot(bool hit)
        {
            ShotsFired++;
            if (hit) ShotsHit++;
        }

        public void AddBeamTime(float seconds, bool onTarget)
        {
            BeamTimeHeld += seconds;
            if (onTarget) BeamTimeOnTarget += seconds;
        }

        public void AddDamage(float damage, bool headshot)
        {
            TotalDamage += damage;
            if (headshot) HeadshotDamage += damage;
        }

        public void Reset()
        {
            ShotsFired = 0;
            ShotsHit = 0;
            BeamTimeHeld = 0f;
            BeamTimeOnTarget = 0f;
            TotalDamage = 0f;
            HeadshotDamage = 0f;
        }
    }
}
