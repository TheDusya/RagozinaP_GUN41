using UnityEngine;

namespace EcsWebinar.Shared.Beacon
{
    [CreateAssetMenu(menuName = "EcsWebinar/Beacon Config", fileName = "BeaconConfig")]
    public sealed class BeaconConfig : ScriptableObject
    {
        [Tooltip("Сколько секунд живёт маячок")]
        [SerializeField, Min(0.1f)]
        private float lifetime = 3f;

        public float Lifetime => lifetime;
    }
}
