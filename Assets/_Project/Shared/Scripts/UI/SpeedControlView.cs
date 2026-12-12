using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EcsWebinar.Shared.UI
{
    public sealed class SpeedControlView : MonoBehaviour, ISpeedControlView
    {
        private const string SpeedFormat = "Скорость: {0},{1} м/с";

        [SerializeField] private Slider slider;
        [SerializeField] private TMP_Text label;

        private bool changed;
        private int shownTenths = TenthsText.NotShown;

        private void Awake()
        {
            slider.onValueChanged.AddListener(_ => changed = true);
        }

        // Без onValueChanged: это значение из данных, а не действие игрока.
        public void ShowSpeed(float speed)
        {
            var tenths = TenthsText.ToTenths(speed);
            if (tenths == shownTenths)
                return;

            shownTenths = tenths;
            slider.SetValueWithoutNotify(speed);
            TenthsText.Set(label, SpeedFormat, tenths);
        }

        public bool TryConsumeSpeedChange(out float speed)
        {
            speed = slider.value;
            var wasChanged = changed;
            changed = false;
            return wasChanged;
        }
    }
}
