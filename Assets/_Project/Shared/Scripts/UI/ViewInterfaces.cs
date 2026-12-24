namespace EcsWebinar.Shared.UI
{
    // Узкие интерфейсы: система-презентер видит только свой виджет.

    public interface IUnitStatusView
    {
        void Show(bool moving, float distanceLeft, int movingCount, int selectedCount, int steps, int leftInPool);
    }

    public interface ISpeedControlView
    {
        void ShowSpeed(float speed);                  // Presenter -> View
        bool TryConsumeSpeedChange(out float speed);  // View -> Presenter, в ход системы
    }

    public interface IStopCommandView
    {
        bool ConsumeStopClick();
    }

    public interface ISpawnCommandView
    {
        bool ConsumeSpawnClick();
    }

    public interface IDespawnCommandView
    {
        bool ConsumeDespawnClick();
    }
}
