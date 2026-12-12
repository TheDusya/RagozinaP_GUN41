using System.Collections.Generic;
using LitMotion;
using LitMotion.Extensions;
using UnityEngine;
using UnityEngine.Pool;

namespace EcsWebinar.Shared.Beacon
{
    // Пул видов маячка. ECS-сущности не пулим — их переиспользует сам фреймворк; пулим GameObject.
    // Наружу отдаём число-ключ, а не GameObject: его можно хранить и в unmanaged-компоненте DOTS.
    public sealed class BeaconViewPool : MonoBehaviour
    {
        [SerializeField]
        private GameObject prefab;

        [SerializeField, Min(0)]
        private int defaultCapacity = 8;

        [SerializeField, Min(1)]
        private int maxSize = 64;

        [Tooltip("Секунды на появление")]
        [SerializeField, Min(0.01f)]
        private float popDuration = 0.25f;

        [SerializeField]
        private Ease popEase = Ease.OutBack;

        private readonly Dictionary<int, Shown> shown = new();
        private ObjectPool<GameObject> pool;
        private int nextHandle;

        public int ActiveCount => shown.Count;
        public int InactiveCount => pool?.CountInactive ?? 0;

        private void Awake()
        {
            pool = new ObjectPool<GameObject>(
                () => Instantiate(prefab, transform),
                view => view.SetActive(true),
                view => view.SetActive(false),
                Destroy,
                collectionCheck: true,
                defaultCapacity,
                maxSize);
        }

        public int Show(Vector3 position)
        {
            var view = pool.Get();
            view.transform.position = position;
            var pop = LMotion.Create(Vector3.zero, Vector3.one, popDuration)
                .WithEase(popEase)
                .BindToLocalScale(view.transform)
                .AddTo(view);

            var handle = ++nextHandle;
            shown.Add(handle, new Shown(view, pop));
            return handle;
        }

        public void Hide(int handle)
        {
            if (!shown.Remove(handle, out var entry))
                return;

            entry.Pop.TryCancel();
            pool.Release(entry.View);
        }

        private readonly struct Shown
        {
            public readonly GameObject View;
            public readonly MotionHandle Pop;

            public Shown(GameObject view, MotionHandle pop)
            {
                View = view;
                Pop = pop;
            }
        }
    }
}
