namespace Assets.Scripts.Items.Utilities
{
    public interface IPickable
    {
        public Item Item { get; }
        public void Pick();
        public void BackToPool();
    }
}
