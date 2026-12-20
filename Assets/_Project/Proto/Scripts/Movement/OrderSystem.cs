using EcsWebinar.Proto.Core;
using EcsWebinar.Shared;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;
using UnityEngine;

namespace EcsWebinar.Proto.Movement
{
    // Добавить или удалить компонент в Proto дёшево — так и меняется поведение (есть MovePath — идёт).
    public sealed class OrderSystem : IProtoRunSystem
    {
        [DI] private readonly CoreAspect core = default;
        [DI] private readonly MovementAspect move = default;
        [DI] private readonly PathService pathService = default;

        [DI] private readonly ProtoIt stopIt = new(It.Inc<StopOrder, Velocity>());
        [DI] private readonly ProtoIt moveIt = new(It.Inc<MoveOrder, Position>());

        public void Run()
        {
            foreach (var e in stopIt)
            {
                move.MovePathPool.DelIfExists(e);
                move.VelocityPool.Get(e).Value = 0f;
            }
             
            foreach (var e in moveIt)
            {
                var from = core.PositionPool.Get(e).Value;
                var to = move.MoveOrderPool.Get(e).Point;

                ref var path = ref move.MovePathPool.GetOrAdd(e);
                path.Count = pathService.Calculate(from, to, ref path.Corners);
                path.Index = path.Count > 1 ? 1 : 0; // угол 0 — там, где юнит стоит сейчас

                if (path.Count == 0)
                {
                    // Точка недостижима: не висим вечно, а сразу «пришли».
                    Debug.Log("[Proto] точка вне NavMesh — приказ отменён");
                    move.MovePathPool.Del(e);
                    move.ArrivedPool.GetOrAdd(e);
                }
            }
        }
    }
}
