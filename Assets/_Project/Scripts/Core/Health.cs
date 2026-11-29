using System;
using UnityEngine;

namespace AimDuel.Core
{
    /// <summary>
    /// HP pool for a player or bot. Put on the root object, with hitbox colliders on children.
    /// </summary>
    public class Health : MonoBehaviour
    {
        [SerializeField] private int maxHp = 4000;

        public int MaxHp => maxHp;
        public float CurrentHp { get; private set; }
        public bool IsDead => CurrentHp <= 0f;

        /// <summary>(damage dealt, was headshot)</summary>
        public event Action<float, bool> Damaged;
        public event Action Died;

        private void Awake()
        {
            CurrentHp = maxHp;
        }

        public void SetMaxHp(int value, bool refill = true)
        {
            maxHp = Mathf.Max(1, value);
            if (refill) CurrentHp = maxHp;
        }

        public void TakeDamage(float amount, bool headshot = false)
        {
            if (IsDead || amount <= 0f) return;

            CurrentHp = Mathf.Max(0f, CurrentHp - amount);
            Damaged?.Invoke(amount, headshot);

            if (IsDead) Died?.Invoke();
        }

        public void ResetHealth()
        {
            CurrentHp = maxHp;
        }
    }
}
