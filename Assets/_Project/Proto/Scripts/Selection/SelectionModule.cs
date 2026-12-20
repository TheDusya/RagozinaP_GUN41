using EcsWebinar.Proto.Core;
using EcsWebinar.Proto.Movement;
using EcsWebinar.Shared;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;
using System;

namespace EcsWebinar.Proto.Assets._Project.Proto.Scripts.Selection
{
    public sealed class SelectionAspect : ProtoAspectInject
    {
        public ProtoPool<Selected> SelectedPool;
    }
    public sealed class SelectionModule : IProtoModule
    {
        public void Init(IProtoSystems systems)
        {
            systems
                .AddSystem(new SelectionSystem(), FramePoint.Simulation)
                .DelHere<Selected>(default, FramePoint.Cleanup);
        }

        public IProtoAspect[] Aspects() => new IProtoAspect[] { new SelectionAspect() };

        public Type[] Dependencies() => new[] { typeof(CoreModule) };
    }
}