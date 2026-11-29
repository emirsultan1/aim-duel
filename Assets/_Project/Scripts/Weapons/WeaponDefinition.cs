using UnityEngine;

namespace AimDuel.Weapons
{
    public enum FireMode
    {
        Beam,      // laser: continuous damage while held and on target
        SemiAuto,  // revolver: one shot per click
        FullAuto   // AR: fires while held at fireRate
    }

    /// <summary>
    /// Weapon stats as data. Create via Assets > Create > AimDuel > Weapon.
    /// Make three assets: Laser, Revolver, AR.
    /// </summary>
    [CreateAssetMenu(fileName = "Weapon", menuName = "AimDuel/Weapon")]
    public class WeaponDefinition : ScriptableObject
    {
        public string displayName = "Laser";
        public FireMode fireMode = FireMode.Beam;

        [Header("Damage")]
        [Tooltip("Beam: damage per second. Others: damage per shot.")]
        public float bodyDamage = 200f;
        public float headMultiplier = 2f;

        [Header("Fire rate (ignored for Beam)")]
        [Tooltip("Shots per second.")]
        public float fireRate = 10f;

        [Header("Accuracy")]
        public float range = 100f;
        [Tooltip("Random spread cone in degrees. 0 = perfectly accurate.")]
        public float spreadDegrees = 0f;

        public float SecondsBetweenShots => fireRate > 0f ? 1f / fireRate : 0f;
    }
}
