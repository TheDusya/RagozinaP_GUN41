using UnityEngine.EventSystems;

namespace Assets.Scripts.Items.Utilities
{
    public interface IExaminable : IPointerEnterHandler, IPointerExitHandler
    {
        public string GetDescription();
    }
}
