using System;
using System.Collections.Generic;
using System.Security.Cryptography;

namespace SlotGame.Core
{
    /// <summary>Weighted, unbiased random symbol selection.</summary>
    public sealed class SlotRandom : IDisposable
    {
        private readonly RandomNumberGenerator rng = RandomNumberGenerator.Create();
        private readonly byte[] buffer = new byte[4];

        /// <summary>Returns a value in [0, max). Rejection sampling avoids modulo bias.</summary>
        private int Next(int max)
        {
            uint limit = uint.MaxValue - (uint.MaxValue % (uint)max);
            uint value;
            do
            {
                rng.GetBytes(buffer);
                value = BitConverter.ToUInt32(buffer, 0);
            } while (value >= limit);
            return (int)(value % (uint)max);
        }

        public SymbolData Pick(IReadOnlyList<SymbolData> symbols)
        {
            int total = 0;
            foreach (var s in symbols) total += s.Weight;

            int roll = Next(total);
            foreach (var s in symbols)
            {
                if (roll < s.Weight) return s;
                roll -= s.Weight;
            }
            throw new InvalidOperationException("Symbol list is empty.");
        }

        public void Dispose() => rng.Dispose();
    }
}
