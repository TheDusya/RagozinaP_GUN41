namespace Assets.Scripts.Scenery
{
    public interface ISceneryState
    {
        public EntityType Entity { get; }
        public void Activate();
        public void Deactivate();
        public void SendMessage(string message);
    }
}
