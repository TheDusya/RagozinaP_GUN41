using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

namespace EcsWebinar.Proto.UnitLifecycle
{
    public sealed class UnitViewPool : MonoBehaviour
    {
        [SerializeField] private ProtoUnitView prefab;
        [SerializeField] private int prewarmCount = 20;
        [SerializeField] private int maxSize = 100;

        private ObjectPool<ProtoUnitView> pool;
        private Transform root;
        private readonly Dictionary<int, ProtoUnitView> active = new();
        private int nextHandle = 1;

        public int CountInactive => pool?.CountInactive ?? 0;
        public int CountAll => pool?.CountAll ?? 0;
        public int CountActive => active.Count;

        private void Awake()
        {
            root = new GameObject("UnitViews").transform;
            root.SetParent(transform, false);

            pool = new ObjectPool<ProtoUnitView>(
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
            var warm = new List<ProtoUnitView>(prewarmCount);
            for (var i = 0; i < prewarmCount; i++)
                warm.Add(pool.Get());

            foreach (var view in warm)
                pool.Release(view);
        }

        public int Show(Vector3 position)
        {
            if (pool.CountInactive == 0 && pool.CountAll >= maxSize)
            {
                Debug.LogWarning($"UnitViewPool is full ({maxSize})");
                return 0;
            }

            var view = pool.Get();
            view.transform.position = position;

            var handle = nextHandle++;
            active[handle] = view;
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

        public int RegisterExisting(ProtoUnitView view)
        {
            if (view == null)
                return 0;

            var handle = nextHandle++;
            active[handle] = view;
            return handle;
        }
        public bool TryGetView(int handle, out ProtoUnitView view)
        {
            return active.TryGetValue(handle, out view);
        }
    }
}