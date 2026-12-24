using EcsWebinar.Proto.Assets._Project.Proto.Scripts.Selection;
using UnityEngine;

namespace EcsWebinar.Proto.Core
{
    // Позиция и поворот живут в ECS. Transform лишь показывает их (ViewSyncSystem).
    public struct Position { public Vector3 Value; }
    public struct Rotation { public Quaternion Value; }

    // Тег: пустая структура — признак для фильтра.
    public struct PlayerUnit { }

    // Ссылка на объект Unity в компоненте — нормально для Proto (в DOTS — только в managed-компоненте).
    public struct UnitViewRef { public ProtoUnitView Value; public SelectionView SelectionView; public int Handle; }
}
