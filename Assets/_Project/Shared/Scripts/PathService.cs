using UnityEngine;
using UnityEngine.AI;

namespace EcsWebinar.Shared
{
    // NavMesh — managed API главного потока: из ECS его зовут только не-Burst системы.
    public sealed class PathService
    {
        // Начальный размер буфера, не предел: длинный путь его расширит.
        public const int InitialCornersCapacity = 32;

        // Как далеко (м) искать ближайшую точку NavMesh от клика и от юнита.
        private const float SnapRadius = 2f;

        private readonly NavMeshPath navMeshPath = new();

        // 0 — недостижимо. Не влез путь — corners заменяется массивом нужного размера.
        public int Calculate(Vector3 from, Vector3 to, ref Vector3[] corners)
        {
            if (!NavMesh.SamplePosition(from, out var start, SnapRadius, NavMesh.AllAreas))
                return 0;

            if (!NavMesh.SamplePosition(to, out var end, SnapRadius, NavMesh.AllAreas))
                return 0;

            if (!NavMesh.CalculatePath(start.position, end.position, NavMesh.AllAreas, navMeshPath))
                return 0;

            if (navMeshPath.status == NavMeshPathStatus.PathInvalid)
                return 0;

            // GetCornersNonAlloc молча обрезает путь по длине массива, а в массив короче двух углов
            // не пишет ничего и возвращает 0. Заполнен целиком или 0 — берём полный путь.
            var count = navMeshPath.GetCornersNonAlloc(corners);
            if (count > 0 && count < corners.Length)
                return count;

            var all = navMeshPath.corners;
            if (all.Length <= corners.Length)
                return count;

            corners = all;
            return all.Length;
        }

        // На плоскости XZ: высота юнита и точки на земле разная — в 3D «дошёл» мог бы не наступить.
        public static float FlatDistance(Vector3 a, Vector3 b)
        {
            var dx = a.x - b.x;
            var dz = a.z - b.z;
            return Mathf.Sqrt(dx * dx + dz * dz);
        }
    }
}
