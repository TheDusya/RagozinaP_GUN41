using EcsWebinar.Shared;
using Leopotam.EcsProto;
using UnityEngine;

namespace EcsWebinar.Proto.Movement
{
    public struct MoveSpeed { public float Value; }

    // Фактическая скорость, м/с (0, пока стоит); MoveSpeed — заданная.
    public struct Velocity { public float Value; }

    // Есть компонент — юнит идёт, нет — стоит.
    // Массив переиспользуется: обработчик сброса не обнуляет его при повторном Add.
    public struct MovePath : IProtoHandlers<MovePath>
    {
        public Vector3[] Corners;
        public int Count;
        public int Index;

        public void SetHandlers(IProtoPool<MovePath> pool) => pool.SetResetHandler(OnReset);

        private static void OnReset(ref MovePath path)
        {
            path.Corners ??= new Vector3[PathService.InitialCornersCapacity];
            path.Count = 0;
            path.Index = 0;
        }
    }

    // Запросы и события живут один кадр: их удаляет DelHere.

    public struct MoveOrder { public Vector3 Point; }
    public struct StopOrder { }
    public struct Arrived { }
}
