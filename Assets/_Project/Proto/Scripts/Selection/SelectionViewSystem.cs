using EcsWebinar.Proto.Core;
using Leopotam.EcsProto;
using Leopotam.EcsProto.QoL;
using UnityEngine;
using static UnityEngine.UI.CanvasScaler;

namespace EcsWebinar.Proto.Assets._Project.Proto.Scripts.Selection
{
    public sealed class SelectionViewSystem : IProtoRunSystem, IProtoInitSystem
    {
        [DI] private readonly CoreAspect core = default;

        [DI] private readonly ProtoIt selectedIt = new(It.Inc<Selected, UnitViewRef>());
        [DI] private readonly ProtoItExc unselectedIt = new(It.Inc<UnitViewRef>(), It.Exc<Selected>());

        public void Init(IProtoSystems systems)
        {
            foreach (var e in core.ViewPool)
            {
                ref var unit = ref core.ViewPool.Get(e);
                var unitView = unit.Value;
                if (!unitView.gameObject.TryGetComponent<SelectionView>(out var selectionView))
                    Debug.LogError("No selectionView components found!");
                selectionView.SelectOn();
                unit.SelectionView = selectionView;
            }
        }

        public void Run()
        {
            foreach (var e in selectedIt)
            {
                var view = core.ViewPool.Get(e);
                view.SelectionView.SelectOn();
            }

            foreach (var e in unselectedIt)
            {
                var view = core.ViewPool.Get(e);
                view.SelectionView.SelectOff();
            }
        }
    }
}
