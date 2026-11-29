using AimDuel.Core;
using UnityEngine;

namespace AimDuel.Weapons
{
    /// <summary>
    /// Hitscan weapon. Put on the player and assign the camera as the aim origin.
    /// Head hitboxes need the tag "Head"; any collider under an object with Health counts as body.
    /// Uses the old Input Manager for now; switch to the Input System in Milestone 1 if you prefer.
    /// </summary>
    public class Weapon : MonoBehaviour
    {
        [SerializeField] private WeaponDefinition definition;
        [SerializeField] private Transform aimOrigin;
        [SerializeField] private LayerMask hitMask = ~0;

        private float nextShotTime;

        public WeaponDefinition Definition => definition;

        public void SetDefinition(WeaponDefinition newDefinition)
        {
            definition = newDefinition;
            nextShotTime = 0f;
        }

        private void Update()
        {
            if (definition == null || aimOrigin == null) return;

            switch (definition.fireMode)
            {
                case FireMode.Beam:
                    if (Input.GetMouseButton(0))
                        FireRay(definition.bodyDamage * Time.deltaTime);
                    break;

                case FireMode.SemiAuto:
                    if (Input.GetMouseButtonDown(0) && Time.time >= nextShotTime)
                    {
                        FireRay(definition.bodyDamage);
                        nextShotTime = Time.time + definition.SecondsBetweenShots;
                    }
                    break;

                case FireMode.FullAuto:
                    if (Input.GetMouseButton(0) && Time.time >= nextShotTime)
                    {
                        FireRay(definition.bodyDamage);
                        nextShotTime = Time.time + definition.SecondsBetweenShots;
                    }
                    break;
            }
        }

        private void FireRay(float baseDamage)
        {
            Vector3 direction = ApplySpread(aimOrigin.forward, definition.spreadDegrees);

            if (!Physics.Raycast(aimOrigin.position, direction, out RaycastHit hit,
                    definition.range, hitMask, QueryTriggerInteraction.Ignore))
                return;

            Health target = hit.collider.GetComponentInParent<Health>();
            if (target == null || target.gameObject == gameObject) return;

            bool headshot = hit.collider.CompareTag("Head");
            float damage = headshot ? baseDamage * definition.headMultiplier : baseDamage;
            target.TakeDamage(damage, headshot);
        }

        private static Vector3 ApplySpread(Vector3 forward, float degrees)
        {
            if (degrees <= 0f) return forward;

            Vector2 offset = Random.insideUnitCircle * degrees;
            Quaternion spread = Quaternion.Euler(offset.y, offset.x, 0f);
            return (Quaternion.LookRotation(forward) * spread) * Vector3.forward;
        }
    }
}
