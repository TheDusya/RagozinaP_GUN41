namespace Assets.Scripts.Items.Utilities
{
    public interface IPickable
    {
        public EntityType Item { get; }
        public void Pick();
        public void BackToPool();
    }
}
