using System;
using System.Collections;
using UnityEngine;

namespace SlotGame.Core
{
    /// <summary>Coordinates a round: take bet, pick results, animate, pay out.</summary>
    public class SlotMachine : MonoBehaviour
    {
        [SerializeField] private Reel[] reels;
        [SerializeField] private SymbolData[] symbols;
        [SerializeField] private int startingBalance = 1000;
        [SerializeField] private int[] betOptions = { 10, 50, 100 };
        [SerializeField] private int steps = 20;
        [SerializeField] private float spinDuration = 1.5f;
        [SerializeField] private float reelStopDelay = 0.3f;

        private SlotRandom random;
        private int betIndex;

        public Wallet Wallet { get; private set; }
        public int Bet => betOptions[betIndex];
        public bool IsSpinning { get; private set; }
        public bool CanSpin => !IsSpinning && Wallet.Balance >= Bet;
        public bool IsBroke => !IsSpinning && Wallet.Balance < betOptions[0];

        public event Action SpinStarted;
        public event Action BetChanged;
        public event Action<int> SpinFinished; // argument: amount won

        private void Awake()
        {
            random = new SlotRandom();
            Wallet = new Wallet(startingBalance);
            foreach (var reel in reels) reel.Initialise(symbols);
        }

        private void OnDestroy() => random?.Dispose();

        public void Spin()
        {
            if (!CanSpin || !Wallet.TrySpend(Bet)) return;
            StartCoroutine(SpinRoutine());
        }

        /// <summary>Moves up (+1) or down (-1) through the bet options. Locked while spinning.</summary>
        public void ChangeBet(int direction)
        {
            if (IsSpinning) return;
            betIndex = Mathf.Clamp(betIndex + direction, 0, betOptions.Length - 1);
            BetChanged?.Invoke();
        }

        /// <summary>Restores the starting credits once the player cannot afford any bet.</summary>
        public void Restart()
        {
            if (!IsBroke) return;
            betIndex = 0;
            Wallet.Add(startingBalance - Wallet.Balance);
            BetChanged?.Invoke();
        }

        private IEnumerator SpinRoutine()
        {
            IsSpinning = true;
            SpinStarted?.Invoke();

            var results = new SymbolData[reels.Length];
            var running = new Coroutine[reels.Length];

            for (int i = 0; i < reels.Length; i++)
            {
                results[i] = random.Pick(symbols);
                // Later reels spin longer, so they stop left to right.
                running[i] = StartCoroutine(reels[i].Spin(
                    symbols, results[i], steps + i * 4, spinDuration + i * reelStopDelay));
            }

            foreach (var routine in running) yield return routine;

            int win = PayoutEvaluator.Evaluate(results, Bet);
            Wallet.Add(win);
            IsSpinning = false;
            SpinFinished?.Invoke(win);
        }
    }
}
