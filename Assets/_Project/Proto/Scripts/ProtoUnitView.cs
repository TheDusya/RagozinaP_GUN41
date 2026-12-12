using EcsWebinar.Shared;
using Leopotam.EcsProto.QoL;
using UnityEngine;

namespace EcsWebinar.Proto
{
    public sealed class ProtoUnitView : MonoBehaviour
    {
        [SerializeField] private float moveSpeed = 3.5f;
        [SerializeField] private UnitAnimator unitAnimator;

        // Упакованная ссылка (id + поколение): удалённую сущность TryUnpack не вернёт.
        public ProtoPackedEntity Entity { get; set; }

        public float MoveSpeed => moveSpeed;
        public UnitAnimator Animator => unitAnimator;
    }
}
