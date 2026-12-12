using EcsWebinar.Shared;
using Leopotam.EcsProto.Unity;
using UnityEngine;

namespace EcsWebinar.Proto.Steps
{
    // ProtoUnityAction превращает вызов из клипа в сущность-событие FootstepEvent.
    public sealed class FootstepEventSender : ProtoUnityAction<FootstepEvent>
    {
        private ProtoUnitView view;

        private void Awake()
        {
            view = GetComponentInParent<ProtoUnitView>();
        }

        // Имя метода задано в событиях клипа Unit_Run.
        public void Footstep(AnimationEvent animationEvent)
        {
            if (animationEvent.animatorClipInfo.weight < UnitAnimator.MinEventClipWeight || !IsValidForEvent())
                return;

            NewEvent().Unit = view.Entity;
        }
    }
}
