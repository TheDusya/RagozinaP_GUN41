using UnityEngine;

namespace EcsWebinar.Shared.UI
{
    // Компоновщик: держит виджеты, а не тексты и кнопки. Новый элемент HUD — новый виджет.
    public sealed class UnitHud : MonoBehaviour
    {
        [SerializeField] private UnitStatusView status;
        [SerializeField] private SpeedControlView speed;
        [SerializeField] private StopButtonView stop;

        public UnitStatusView Status => status;
        public SpeedControlView Speed => speed;
        public StopButtonView Stop => stop;
    }
}
