using TMPro;
using UnityEngine;

namespace EcsWebinar.Shared.UI
{
    // Текст меняется только при изменении значения.
    public sealed class AllUnitsStatusView : MonoBehaviour, IUnitStatusView
    {
        private const string StateMoving = "Состояние: идёт";
        private const string StateIdle = "Состояние: стоит";
        private const string DistanceFormat = "Осталось: {0},{1} м";
        private const string SelectedFormat = "Выделено юнитов: {0}";
        private const string MovingFormat = "Движется юнитов: {0}";
        private const string LeftInPoolCountFormat = "Осталось юнитов в пуле: {0}";
        private const string StepsFormat = "Шагов: {0}";

        [SerializeField] private TMP_Text stateText;
        [SerializeField] private TMP_Text distanceText;
        [SerializeField] private TMP_Text selectedCountText;
        [SerializeField] private TMP_Text movingCountText;
        [SerializeField] private TMP_Text leftInPoolCountText;
        [SerializeField] private TMP_Text stepsText;

        private bool stateShown;
        private bool shownMoving;
        private int shownDistanceTenths = TenthsText.NotShown;
        private int shownSelectedCount = TenthsText.NotShown;
        private int shownMovingCount = TenthsText.NotShown;
        private int shownLeftInPoolCount = TenthsText.NotShown;
        private int shownSteps = TenthsText.NotShown;

        private void CheckAndShow(int actual, TMP_Text text, string template, ref int shown)
        {
            if (shown != actual)
            {
                shown = actual;
                text.SetText(template, actual);
            }
        }

        public void Show(bool moving, float distanceLeft, int movingCount, int selectedCount, int steps, int leftInPoolCount)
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
            CheckAndShow(steps, stepsText, StepsFormat, ref shownSteps);
            CheckAndShow(movingCount, movingCountText, MovingFormat, ref shownMovingCount);
            CheckAndShow(selectedCount, selectedCountText, SelectedFormat, ref shownSelectedCount);
            CheckAndShow(leftInPoolCount, leftInPoolCountText, LeftInPoolCountFormat, ref shownLeftInPoolCount);
        }
    }
}
