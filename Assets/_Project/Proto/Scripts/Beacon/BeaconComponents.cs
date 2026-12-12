namespace EcsWebinar.Proto.Beacon
{
    public struct BeaconLifetime { public float Remaining; }

    // Ключ вида в BeaconViewPool: GameObject живёт в пуле, сущность хранит только число.
    public struct BeaconView { public int Handle; }

    // Время вышло: система вида вернёт GameObject в пул и удалит сущность.
    public struct Despawn { }
}
