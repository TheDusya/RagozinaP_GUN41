using EcsWebinar.Shared;
using UnityEngine;

namespace EcsWebinar.Dots.Bridge
{
    // Колбэк Animator приходит, когда могут работать задачи ECS: писать в мир отсюда нельзя.
    // Копим здесь, UnitViewSyncSystem забирает накопленное в свой ход.
    public sealed class FootstepCounter : MonoBehaviour
    {
        private int pending;

        // Имя метода задано в событиях клипа Unit_Run.
        public void Footstep(AnimationEvent animationEvent)
        {
            if (animationEvent.animatorClipInfo.weight < UnitAnimator.MinEventClipWeight)
                return;

            pending++;
        }

        public int Take()
        {
            var count = pending;
            pending = 0;
            return count;
        }
    }
}
