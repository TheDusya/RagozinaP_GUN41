using Leopotam.EcsProto.QoL;

namespace EcsWebinar.Proto.Steps
{
    public struct StepCounter { public int Value; }

    // Сущность-событие от FootstepEventSender, живёт один кадр.
    public struct FootstepEvent { public ProtoPackedEntity Unit; }
}
