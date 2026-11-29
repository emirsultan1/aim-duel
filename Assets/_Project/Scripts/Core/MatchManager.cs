using System;
using System.Collections;
using AimDuel.Weapons;
using UnityEngine;

namespace AimDuel.Core
{
    public enum MatchState
    {
        Countdown,
        Fighting,
        RoundOver,
        MatchOver
    }

    /// <summary>One side of the duel (the player, or the bot / other player).</summary>
    [Serializable]
    public class Combatant
    {
        public string displayName = "Player";
        public Health health;
        public Transform spawnPoint;

        [Tooltip("Optional. The bot has no weapon in v1.")]
        public Weapon weapon;

        [Tooltip("Scripts frozen during the countdown and between rounds (e.g. PlayerMovement, BotMovement).")]
        public Behaviour[] freezeBetweenRounds;

        [HideInInspector] public int roundsWon;
    }

    /// <summary>
    /// Runs a 1v1: applies the match settings, spawns both sides, counts down, detects
    /// who died, awards rounds and ends the match at the rounds-to-win target.
    /// Put one in the scene and drag in both combatants.
    /// </summary>
    public class MatchManager : MonoBehaviour
    {
        [SerializeField] private MatchSettings settings;
        [SerializeField] private Combatant player = new Combatant { displayName = "You" };
        [SerializeField] private Combatant opponent = new Combatant { displayName = "Bot" };

        [Header("Timing")]
        [SerializeField] private int countdownSeconds = 3;
        [SerializeField] private float roundOverDelay = 2.5f;

        public MatchState State { get; private set; }
        public int RoundNumber { get; private set; }
        public Combatant Player => player;
        public Combatant Opponent => opponent;
        public MatchSettings Settings => settings;

        /// <summary>Raised whenever the match state changes.</summary>
        public event Action<MatchState> StateChanged;

        /// <summary>Seconds left in the countdown (3, 2, 1, then 0 = "FIGHT").</summary>
        public event Action<int> CountdownTick;

        /// <summary>(round winner, round loser)</summary>
        public event Action<Combatant, Combatant> RoundEnded;

        /// <summary>(match winner)</summary>
        public event Action<Combatant> MatchEnded;

        private Action playerDiedHandler;
        private Action opponentDiedHandler;
        private Coroutine flow;

        private void OnEnable()
        {
            playerDiedHandler = () => OnCombatantDied(player, opponent);
            opponentDiedHandler = () => OnCombatantDied(opponent, player);

            if (player.health != null) player.health.Died += playerDiedHandler;
            if (opponent.health != null) opponent.health.Died += opponentDiedHandler;
        }

        private void OnDisable()
        {
            if (player.health != null) player.health.Died -= playerDiedHandler;
            if (opponent.health != null) opponent.health.Died -= opponentDiedHandler;
        }

        private void Start()
        {
            StartMatch();
        }

        /// <summary>Start (or restart) a full match from round 1.</summary>
        public void StartMatch()
        {
            if (settings == null)
            {
                Debug.LogError("MatchManager: no MatchSettings assigned.", this);
                return;
            }

            ApplySettings(player);
            ApplySettings(opponent);

            player.roundsWon = 0;
            opponent.roundsWon = 0;
            RoundNumber = 0;

            StartNextRound();
        }

        /// <summary>Hook this to a "Rematch" button.</summary>
        public void Rematch()
        {
            StartMatch();
        }

        private void ApplySettings(Combatant c)
        {
            if (c.health != null) c.health.SetMaxHp(settings.MaxHp);
            if (c.weapon != null && settings.weapon != null) c.weapon.SetDefinition(settings.weapon);
        }

        private void StartNextRound()
        {
            if (flow != null) StopCoroutine(flow);
            flow = StartCoroutine(RoundRoutine());
        }

        private IEnumerator RoundRoutine()
        {
            RoundNumber++;

            ResetCombatant(player);
            ResetCombatant(opponent);
            SetFrozen(true);
            SetState(MatchState.Countdown);

            for (int i = countdownSeconds; i > 0; i--)
            {
                CountdownTick?.Invoke(i);
                yield return new WaitForSeconds(1f);
            }

            CountdownTick?.Invoke(0); // "FIGHT"
            SetFrozen(false);
            SetState(MatchState.Fighting);
            flow = null;
        }

        private void OnCombatantDied(Combatant loser, Combatant winner)
        {
            if (State != MatchState.Fighting) return;

            winner.roundsWon++;
            SetFrozen(true);
            SetState(MatchState.RoundOver);
            RoundEnded?.Invoke(winner, loser);

            if (flow != null) StopCoroutine(flow);
            flow = StartCoroutine(AfterRoundRoutine(winner));
        }

        private IEnumerator AfterRoundRoutine(Combatant roundWinner)
        {
            yield return new WaitForSeconds(roundOverDelay);
            flow = null;

            if (roundWinner.roundsWon >= settings.roundsToWin)
            {
                SetState(MatchState.MatchOver);
                MatchEnded?.Invoke(roundWinner);
                // Stay frozen; the results screen calls Rematch().
            }
            else
            {
                StartNextRound();
            }
        }

        private static void ResetCombatant(Combatant c)
        {
            if (c.health != null) c.health.ResetHealth();
            if (c.weapon != null) c.weapon.Stats.Reset();

            if (c.spawnPoint != null && c.health != null)
                Teleport(c.health.transform, c.spawnPoint);
        }

        /// <summary>CharacterController overrides transform changes unless it's disabled first.</summary>
        private static void Teleport(Transform target, Transform spawn)
        {
            var controller = target.GetComponent<CharacterController>();
            if (controller != null) controller.enabled = false;

            target.SetPositionAndRotation(spawn.position, spawn.rotation);

            if (controller != null) controller.enabled = true;

            var look = target.GetComponent<AimDuel.Player.PlayerLook>();
            if (look != null) look.SetView(spawn.eulerAngles.y);
        }

        private void SetFrozen(bool frozen)
        {
            Freeze(player, frozen);
            Freeze(opponent, frozen);
        }

        private static void Freeze(Combatant c, bool frozen)
        {
            if (c.weapon != null) c.weapon.SetInputEnabled(!frozen);

            if (c.freezeBetweenRounds == null) return;
            foreach (Behaviour b in c.freezeBetweenRounds)
            {
                if (b != null) b.enabled = !frozen;
            }
        }

        private void SetState(MatchState newState)
        {
            State = newState;
            StateChanged?.Invoke(newState);
        }
    }
}
