using UnityEngine;

namespace RatGame.Prototype
{
    public sealed class HazardTrigger : MonoBehaviour
    {
        private void OnTriggerEnter2D(Collider2D other)
        {
            other.GetComponent<PrototypePlayerController>()?.Die(MarioPrototypeBootstrap.FailureReason.Spike);
        }
    }

    public sealed class DoorTrigger : MonoBehaviour
    {
        public PrototypeDoorUnlockSequence UnlockSequence;

        private void OnTriggerEnter2D(Collider2D other)
        {
            TryUnlock(other);
        }

        public void TryUnlock(Collider2D other)
        {
            if (other.GetComponent<PrototypePlayerController>() == null)
            {
                return;
            }

            var state = PrototypeGameState.Instance;
            if (state?.TryBeginDoorUnlock() != true)
            {
                return;
            }

            if (UnlockSequence != null)
            {
                UnlockSequence.Play(state);
            }
            else
            {
                state.FinishDoorUnlock();
            }
        }
    }

    public sealed class GoalTrigger : MonoBehaviour
    {
        private void OnTriggerEnter2D(Collider2D other)
        {
            var doorTrigger = GetComponent<DoorTrigger>();
            if (doorTrigger != null)
            {
                doorTrigger.TryUnlock(other);
            }
        }
    }
}
