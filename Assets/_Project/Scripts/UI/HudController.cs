using System;
using System.Collections;
using AimDuel.Core;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace AimDuel.UI
{
    /// <summary>One HP bar: a filled Image plus optional text labels.</summary>
    [Serializable]
    public class HealthBarUI
    {
        [Tooltip("Image with Image Type = Filled, Fill Method = Horizontal.")]
        public Image fill;
        [Tooltip("Optional bar that drains slowly behind the main one, to show recent damage.")]
        public Image damageTrail;
        public TMP_Text hpText;
        public TMP_Text nameText;
    }

    /// <summary>
    /// Main in-match HUD: both HP bars, round score, countdown and round/match banners.
    /// Reads everything from the MatchManager, so it works the same against the bot or a player.
    /// Press R on the results screen to rematch (temporary until there's a proper menu).
    /// </summary>
    public class HudController : MonoBehaviour
    {
        [SerializeField] private MatchManager match;

        [Header("HP bars")]
        [SerializeField] private HealthBarUI playerBar;
        [SerializeField] private HealthBarUI opponentBar;
        [Tooltip("How fast the damage trail catches up (higher = faster).")]
        [SerializeField] private float trailSpeed = 2f;

        [Header("Texts")]
        [SerializeField] private TMP_Text scoreText;
        [SerializeField] private TMP_Text countdownText;
        [SerializeField] private TMP_Text bannerText;
        [SerializeField] private float fightTextDuration = 0.6f;

        [Header("Colors")]
        [SerializeField] private Color winColor = new Color(0.3f, 1f, 0.4f);
        [SerializeField] private Color loseColor = new Color(1f, 0.3f, 0.3f);
        [SerializeField] private Color neutralColor = Color.white;

        private Coroutine hideCountdown;

        private void OnEnable()
        {
            if (match == null) return;
            match.StateChanged += OnStateChanged;
            match.CountdownTick += OnCountdownTick;
            match.RoundEnded += OnRoundEnded;
            match.MatchEnded += OnMatchEnded;
        }

        private void OnDisable()
        {
            if (match == null) return;
            match.StateChanged -= OnStateChanged;
            match.CountdownTick -= OnCountdownTick;
            match.RoundEnded -= OnRoundEnded;
            match.MatchEnded -= OnMatchEnded;
        }

        private void Start()
        {
            if (match == null)
            {
                Debug.LogError("HudController: no MatchManager assigned.", this);
                enabled = false;
                return;
            }

            SetName(playerBar, match.Player.displayName);
            SetName(opponentBar, match.Opponent.displayName);
            Show(countdownText, false);
            Show(bannerText, false);
            UpdateScore();
        }

        private void Update()
        {
            UpdateBar(playerBar, match.Player.health);
            UpdateBar(opponentBar, match.Opponent.health);

            if (match.State == MatchState.MatchOver &&
                Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
            {
                match.Rematch();
            }
        }

        private void UpdateBar(HealthBarUI bar, Health health)
        {
            if (bar == null || health == null) return;

            float fraction = health.MaxHp > 0 ? health.CurrentHp / health.MaxHp : 0f;

            if (bar.fill != null) bar.fill.fillAmount = fraction;

            if (bar.damageTrail != null)
            {
                // Snap up instantly (respawn), drain down slowly (damage).
                bar.damageTrail.fillAmount = fraction > bar.damageTrail.fillAmount
                    ? fraction
                    : Mathf.MoveTowards(bar.damageTrail.fillAmount, fraction, trailSpeed * Time.deltaTime);
            }

            if (bar.hpText != null)
                bar.hpText.text = $"{Mathf.CeilToInt(health.CurrentHp)} / {health.MaxHp}";
        }

        private void OnStateChanged(MatchState state)
        {
            if (state == MatchState.Countdown)
            {
                Show(bannerText, false);
                UpdateScore();
            }
        }

        private void OnCountdownTick(int secondsLeft)
        {
            if (countdownText == null) return;

            if (hideCountdown != null) StopCoroutine(hideCountdown);
            Show(countdownText, true);

            if (secondsLeft > 0)
            {
                countdownText.text = secondsLeft.ToString();
            }
            else
            {
                countdownText.text = "FIGHT";
                hideCountdown = StartCoroutine(HideAfter(countdownText, fightTextDuration));
            }
        }

        private void OnRoundEnded(Combatant winner, Combatant loser)
        {
            bool youWon = winner == match.Player;
            ShowBanner(youWon ? "ROUND WON" : "ROUND LOST", youWon ? winColor : loseColor);
            UpdateScore();
        }

        private void OnMatchEnded(Combatant winner)
        {
            bool youWon = winner == match.Player;
            string stats = BuildStatsLine();
            ShowBanner($"{(youWon ? "VICTORY" : "DEFEAT")}\n<size=40%>{stats}\nPress R to rematch</size>",
                youWon ? winColor : loseColor);
        }

        private string BuildStatsLine()
        {
            var weapon = match.Player.weapon;
            if (weapon == null) return string.Empty;

            var s = weapon.Stats;
            return $"Accuracy {s.Accuracy * 100f:0}%   Damage {s.TotalDamage:0}   Headshot dmg {s.HeadshotDamage:0}";
        }

        private void UpdateScore()
        {
            if (scoreText == null || match.Settings == null) return;

            scoreText.text = $"{match.Player.roundsWon}  -  {match.Opponent.roundsWon}\n" +
                             $"<size=50%>First to {match.Settings.roundsToWin}</size>";
            scoreText.color = neutralColor;
        }

        private void ShowBanner(string text, Color color)
        {
            if (bannerText == null) return;
            bannerText.text = text;
            bannerText.color = color;
            Show(bannerText, true);
        }

        private static void SetName(HealthBarUI bar, string displayName)
        {
            if (bar != null && bar.nameText != null) bar.nameText.text = displayName;
        }

        private static void Show(TMP_Text text, bool visible)
        {
            if (text != null) text.gameObject.SetActive(visible);
        }

        private static IEnumerator HideAfter(TMP_Text text, float seconds)
        {
            yield return new WaitForSeconds(seconds);
            Show(text, false);
        }
    }
}
