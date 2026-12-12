using TMPro;
using UnityEngine;

namespace EcsWebinar.Shared.UI
{
    // Текст меняется только при изменении значения.
    public sealed class UnitStatusView : MonoBehaviour, IUnitStatusView
    {
        private const string StateMoving = "Состояние: идёт";
        private const string StateIdle = "Состояние: стоит";
        private const string DistanceFormat = "Осталось: {0},{1} м";
        private const string StepsFormat = "Шагов: {0}";

        [SerializeField] private TMP_Text stateText;
        [SerializeField] private TMP_Text distanceText;
        [SerializeField] private TMP_Text stepsText;

        private bool stateShown;
        private bool shownMoving;
        private int shownDistanceTenths = TenthsText.NotShown;
        private int shownSteps = TenthsText.NotShown;

        public void Show(bool moving, float distanceLeft, int steps)
        {
            if (!stateShown || moving != shownMoving)
            {
                stateShown = true;
                shownMoving = moving;
                stateText.SetText(moving ? StateMoving : StateIdle);
            }

            var distanceTenths = moving ? TenthsText.ToTenths(distanceLeft) : 0;
            if (distanceTenths != shownDistanceTenths)
            {
                shownDistanceTenths = distanceTenths;
                TenthsText.Set(distanceText, DistanceFormat, distanceTenths);
            }

            if (steps != shownSteps)
            {
                shownSteps = steps;
                stepsText.SetText(StepsFormat, steps);
            }
        }
    }
}
