using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace SlotGame.Core
{
    /// <summary>
    /// One vertical reel. Cells scroll down and wrap to the top. The result is chosen
    /// before the spin starts, so the animation never influences the outcome.
    /// </summary>
    public class Reel : MonoBehaviour
    {
        [Tooltip("At least 3 cells, ordered top to bottom. Index 1 sits on the payline at y = 0.")]
        [SerializeField] private Image[] cells;
        [SerializeField] private float cellHeight = 200f;
        [SerializeField] private float overshoot = 1.2f;

        private const int PaylineIndex = 1;

        /// <summary>Fills every cell with a symbol, for the idle screen.</summary>
        public void Initialise(IReadOnlyList<SymbolData> symbols)
        {
            for (int i = 0; i < cells.Length; i++)
                cells[i].sprite = symbols[i % symbols.Count].Sprite;
            Layout(0f);
        }

        public IEnumerator Spin(IReadOnlyList<SymbolData> symbols, SymbolData result,
                                int steps, float duration)
        {
            int applied = 0;
            for (float t = 0f; t < duration; t += Time.deltaTime)
            {
                // Ease-out-back: fast start, slow finish, small bounce past the stop.
                float p = t / duration - 1f;
                float eased = 1f + (overshoot + 1f) * p * p * p + overshoot * p * p;
                float travelled = Mathf.Min(eased * steps, steps + 0.5f);

                while (applied < Mathf.FloorToInt(travelled))
                    Shift(symbols, result, ++applied, steps);

                Layout(travelled - applied);
                yield return null;
            }

            while (applied < steps) Shift(symbols, result, ++applied, steps);
            Layout(0f);
        }

        // Moves each sprite down one cell and feeds a new one in at the top.
        private void Shift(IReadOnlyList<SymbolData> symbols, SymbolData result, int step, int steps)
        {
            for (int i = cells.Length - 1; i > 0; i--)
                cells[i].sprite = cells[i - 1].sprite;

            // The symbol inserted at step (steps - PaylineIndex) ends up on the payline.
            // Other symbols are cosmetic only, so UnityEngine.Random is fine here.
            cells[0].sprite = step == steps - PaylineIndex
                ? result.Sprite
                : symbols[Random.Range(0, symbols.Count)].Sprite;
        }

        // A negative offset happens during the bounce, when travel drops back below 'applied'.
        private void Layout(float offset)
        {
            for (int i = 0; i < cells.Length; i++)
                cells[i].rectTransform.anchoredPosition =
                    new Vector2(0f, (PaylineIndex - i - offset) * cellHeight);
        }
    }
}
