using UnityEngine;

namespace EcsWebinar.Shared.UI
{
    // Компоновщик: держит виджеты, а не тексты и кнопки. Новый элемент HUD — новый виджет.
    public sealed class UnitHud : MonoBehaviour
    {
        [SerializeField] private AllUnitsStatusView status;
        [SerializeField] private SpeedControlView speed;
        [SerializeField] private StopButtonView stop;
        [SerializeField] private SpawnButtonView spawn;
        [SerializeField] private DespawnButtonView despawn;

        public AllUnitsStatusView Status => status;
        public SpeedControlView Speed => speed;
        public StopButtonView Stop => stop;
        public SpawnButtonView Spawn => spawn;
        public DespawnButtonView Despawn => despawn;
    }
}
