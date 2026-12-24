using EcsWebinar.Proto.Assets._Project.Proto.Scripts.Selection;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

namespace EcsWebinar.Proto.UnitLifecycle
{
    public sealed class UnitViewPool : MonoBehaviour
    {
        [SerializeField] private SelectableUnitView prefab;
        [SerializeField] private int prewarmCount = 10;
        [SerializeField] private int maxSize = 20;

        private ObjectPool<SelectableUnitView> pool;
        private Transform root;
        private readonly Dictionary<int, SelectableUnitView> active = new();
        private int nextHandle = 1;
        private int precreated = 0;

        public int CountInactive => pool?.CountInactive ?? 0;
        public int CountAll => pool?.CountAll ?? 0;
        public int CountActive => active.Count;
        public int LeftCount => maxSize - CountActive + precreated;

        private void Awake()
        {
            root = new GameObject("UnitViews").transform;
            root.SetParent(transform, false);

            pool = new ObjectPool<SelectableUnitView>(
                createFunc: () => Instantiate(prefab, root),
                actionOnGet: view => view.gameObject.SetActive(true),
                actionOnRelease: view =>
                {
                    view.gameObject.SetActive(false);
                    view.transform.SetParent(root, false);
                },
                actionOnDestroy: view => Destroy(view.gameObject),
                collectionCheck: false,
                defaultCapacity: prewarmCount,
                maxSize: maxSize);

            Prewarm();
        }

        private void Prewarm()
        {
            var warm = new List<SelectableUnitView>(prewarmCount);
            for (var i = 0; i < prewarmCount; i++)
                warm.Add(pool.Get());

            foreach (var view in warm)
                pool.Release(view);
        }

        public int Show(Vector3 position, out SelectableUnitView view)
        {
            view = null;
            if (pool.CountInactive == 0 && pool.CountAll >= maxSize)
            {
                Debug.LogWarning($"UnitViewPool is full ({maxSize})");
                return 0;
            }

            view = pool.Get();
            view.transform.position = position;

            var handle = nextHandle++;
            active[handle] = view;
            view.SelectOff();
            return handle;
        }

        public void Hide(int handle)
        {
            if (handle == 0)
                return;

            if (!active.TryGetValue(handle, out var view))
            {
                Debug.LogWarning($"[UnitViewPool] Handle {handle} not found");
                return;
            }

            active.Remove(handle);
            pool.Release(view);
        }

        public int RegisterExisting(SelectableUnitView view)
        {
            if (view == null)
                return 0;

            var handle = nextHandle++;
            active[handle] = view;
            precreated++;
            return handle;
        }
        public bool TryGetView(int handle, out SelectableUnitView view)
        {
            return active.TryGetValue(handle, out view);
        }
    }
}