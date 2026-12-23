using UnityEngine;

namespace SlotGame.Core
{
    /// <summary>One reel symbol. Create assets via Create > Slot Game > Symbol.</summary>
    [CreateAssetMenu(menuName = "Slot Game/Symbol", fileName = "Symbol")]
    public class SymbolData : ScriptableObject
    {
        [SerializeField] private Sprite sprite;

        [Tooltip("Relative chance of landing. Higher means more common.")]
        [SerializeField, Min(1)] private int weight = 10;

        [Tooltip("Total return as a multiple of the bet when the whole line matches.")]
        [SerializeField, Min(0)] private int payoutMultiplier = 5;

        public Sprite Sprite => sprite;
        public int Weight => weight;
        public int PayoutMultiplier => payoutMultiplier;
    }
}
