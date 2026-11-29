using AimDuel.Core;
using AimDuel.Weapons;
using UnityEngine;
using UnityEngine.UI;

namespace AimDuel.UI
{
    /// <summary>
    /// Hit marker + hit sound when your shots land. Headshots get their own colour and sound.
    /// The laser hits every frame, so the sound is rate-limited and the marker simply stays
    /// visible while you're on target.
    /// </summary>
    public class HitFeedback : MonoBehaviour
    {
        [SerializeField] private Weapon weapon;

        [Header("Hit marker")]
        [Tooltip("An X-shaped image at the screen centre. Optional.")]
        [SerializeField] private Image hitMarker;
        [SerializeField] private Color bodyColor = Color.white;
        [SerializeField] private Color headColor = new Color(1f, 0.25f, 0.25f);
        [SerializeField] private float markerDuration = 0.12f;

        [Header("Sound")]
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private AudioClip bodyHitClip;
        [SerializeField] private AudioClip headHitClip;
        [Tooltip("Minimum seconds between hit sounds (stops the laser spamming).")]
        [SerializeField] private float minSoundInterval = 0.08f;
        [Range(0f, 1f)] [SerializeField] private float volume = 0.8f;

        private float markerTimer;
        private float lastSoundTime = -1f;

        private void OnEnable()
        {
            if (weapon != null) weapon.Hit += OnHit;
        }

        private void OnDisable()
        {
            if (weapon != null) weapon.Hit -= OnHit;
        }

        private void Start()
        {
            if (hitMarker != null)
            {
                hitMarker.raycastTarget = false;
                hitMarker.enabled = false;
            }
        }

        private void Update()
        {
            if (hitMarker == null || !hitMarker.enabled) return;

            markerTimer -= Time.deltaTime;
            if (markerTimer <= 0f) hitMarker.enabled = false;
        }

        private void OnHit(Health target, float damage, bool headshot, Vector3 point)
        {
            if (hitMarker != null)
            {
                hitMarker.color = headshot ? headColor : bodyColor;
                hitMarker.enabled = true;
                markerTimer = markerDuration;
            }

            if (audioSource == null || Time.time - lastSoundTime < minSoundInterval) return;

            AudioClip clip = headshot && headHitClip != null ? headHitClip : bodyHitClip;
            if (clip == null) return;

            audioSource.PlayOneShot(clip, volume);
            lastSoundTime = Time.time;
        }
    }
}
