using System.Collections;
using SlotGame.Core;
using UnityEngine;
using UnityEngine.UI;

namespace SlotGame.UI
{
    /// <summary>Displays credits, bet, results and the lever. Contains no game rules.</summary>
    public class SlotView : MonoBehaviour
    {
        [SerializeField] private SlotMachine machine;
        [SerializeField] private Button spinButton;
        [SerializeField] private Button leverButton;
        [SerializeField] private Button betDownButton;
        [SerializeField] private Button betUpButton;
        [SerializeField] private Button restartButton;
        [SerializeField] private GameObject restartPanel;
        [SerializeField] private Text balanceText;
        [SerializeField] private Text betText;
        [SerializeField] private Text messageText;
        [SerializeField] private Image lever;
        [SerializeField] private Sprite leverUp;
        [SerializeField] private Sprite leverDown;

        private void Start()
        {
            spinButton.onClick.AddListener(machine.Spin);
            leverButton.onClick.AddListener(machine.Spin);
            betDownButton.onClick.AddListener(() => machine.ChangeBet(-1));
            betUpButton.onClick.AddListener(() => machine.ChangeBet(1));
            restartButton.onClick.AddListener(machine.Restart);
            machine.SpinStarted += OnSpinStarted;
            machine.SpinFinished += OnSpinFinished;
            machine.BetChanged += Refresh;
            machine.Wallet.Changed += OnBalanceChanged;
            messageText.text = "Press SPIN or pull the lever";
            Refresh();
        }

        private void OnDestroy()
        {
            machine.SpinStarted -= OnSpinStarted;
            machine.SpinFinished -= OnSpinFinished;
            machine.BetChanged -= Refresh;
            machine.Wallet.Changed -= OnBalanceChanged;
        }

        private void OnBalanceChanged(int balance) => Refresh();

        private void Refresh()
        {
            balanceText.text = $"Credits: {machine.Wallet.Balance}";
            betText.text = $"Bet: {machine.Bet}";
            spinButton.interactable = leverButton.interactable = machine.CanSpin;
            betDownButton.interactable = betUpButton.interactable = !machine.IsSpinning;
            restartPanel.SetActive(machine.IsBroke);
        }

        private void OnSpinStarted()
        {
            messageText.text = "Spinning...";
            Refresh();
            StartCoroutine(PullLever());
        }

        private void OnSpinFinished(int win)
        {
            messageText.text = win > 0 ? $"You win {win}!"
                : machine.CanSpin ? "Try again" : "Not enough credits for this bet";
            Refresh();
        }

        private IEnumerator PullLever()
        {
            lever.sprite = leverDown;
            yield return new WaitForSeconds(0.35f);
            lever.sprite = leverUp;
        }
    }
}
