namespace EcsWebinar.Proto
{
    // Вес в AddSystem: меньший идёт раньше, равный — в порядке добавления.
    // Так модули фич встраиваются в общий конвейер кадра, не зная друг о друге.
    public static class FramePoint
    {
        public const int Simulation = 0;      // ввод, приказы, движение, события анимации
        public const int Presentation = 100;  // данные -> Transform, Animator, HUD, метка
        public const int Cleanup = 1000;      // удаление однокадровых запросов и событий
    }
}
