using System;
using EcsWebinar.Proto.Assets._Project.Proto.Scripts.Selection;
using EcsWebinar.Proto.Core;
using EcsWebinar.Proto.Movement;
using EcsWebinar.Proto.Steps;
using Leopotam.EcsProto;
using UnityEditor;

namespace EcsWebinar.Proto.Presentation
{
    // Зависит от всех фич, а фичи от него — нет: игру можно запустить без представления (в тесте).
    public sealed class PresentationModule : IProtoModule
    {
        public void Init(IProtoSystems systems)
        {
            systems
                .AddSystem(new ViewSyncSystem(), FramePoint.Presentation)
                .AddSystem(new HudSystem(), FramePoint.Presentation)
                .AddSystem(new ClickMarkerSystem(), FramePoint.Presentation);
        }

        public IProtoAspect[] Aspects() => null;

        public Type[] Dependencies() => new[] { typeof(CoreModule), typeof(MovementModule), typeof(StepsModule), typeof(SelectionModule) };
    }
}
