using UnityEngine;

namespace AimDuel.Core
{
    public enum HpPreset
    {
        Hp2K = 2000,
        Hp4K = 4000,
        Hp8K = 8000,
        Hp10K = 10000
    }

    public enum OpponentType
    {
        Bot,
        Friend
    }

    /// <summary>
    /// Settings chosen before a match. Create via Assets > Create > AimDuel > Match Settings.
    /// </summary>
    [CreateAssetMenu(fileName = "MatchSettings", menuName = "AimDuel/Match Settings")]
    public class MatchSettings : ScriptableObject
    {
        public HpPreset hp = HpPreset.Hp4K;
        public Weapons.WeaponDefinition weapon;
        public OpponentType opponent = OpponentType.Bot;

        [Tooltip("Rounds needed to win (1 = Bo1, 2 = Bo3, 3 = Bo5).")]
        [Range(1, 3)] public int roundsToWin = 2;

        public int MaxHp => (int)hp;
    }
}
