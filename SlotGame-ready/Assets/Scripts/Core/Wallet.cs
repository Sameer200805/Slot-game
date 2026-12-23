using System;

namespace SlotGame.Core
{
    /// <summary>Holds the player's simulated credits.</summary>
    public class Wallet
    {
        public int Balance { get; private set; }
        public event Action<int> Changed;

        public Wallet(int startingBalance) => Balance = startingBalance;

        public bool TrySpend(int amount)
        {
            if (amount <= 0 || amount > Balance) return false;
            Balance -= amount;
            Changed?.Invoke(Balance);
            return true;
        }

        public void Add(int amount)
        {
            if (amount <= 0) return;
            Balance += amount;
            Changed?.Invoke(Balance);
        }
    }
}
