using System.Collections.Generic;

namespace SlotGame.Core
{
    /// <summary>Pure win logic: every reel must show the same symbol.</summary>
    public static class PayoutEvaluator
    {
        public static int Evaluate(IReadOnlyList<SymbolData> line, int bet)
        {
            foreach (var symbol in line)
                if (symbol != line[0]) return 0;
            return bet * line[0].PayoutMultiplier;
        }
    }
}
