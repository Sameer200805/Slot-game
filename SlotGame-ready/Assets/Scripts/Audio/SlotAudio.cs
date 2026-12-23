using SlotGame.Core;
using UnityEngine;

namespace SlotGame.Audio
{
    /// <summary>Optional spin and win sounds.</summary>
    [RequireComponent(typeof(AudioSource))]
    public class SlotAudio : MonoBehaviour
    {
        [SerializeField] private SlotMachine machine;
        [SerializeField] private AudioClip spinClip;
        [SerializeField] private AudioClip winClip;

        private AudioSource source;

        private void Awake() => source = GetComponent<AudioSource>();

        private void OnEnable()
        {
            machine.SpinStarted += PlaySpin;
            machine.SpinFinished += PlayResult;
        }

        private void OnDisable()
        {
            machine.SpinStarted -= PlaySpin;
            machine.SpinFinished -= PlayResult;
        }

        private void PlaySpin()
        {
            if (spinClip) source.PlayOneShot(spinClip);
        }

        private void PlayResult(int win)
        {
            if (win > 0 && winClip) source.PlayOneShot(winClip);
        }
    }
}
