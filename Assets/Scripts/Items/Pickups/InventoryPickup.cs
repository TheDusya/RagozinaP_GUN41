using Assets.Scripts.Items.Utilities;
using Assets.Scripts.Player;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using Zenject;

namespace Assets.Scripts.Items.Pickups
{
    public abstract class InventoryPickup : MonoBehaviour, IPickable, IPointerClickHandler, IExaminable
    {
        PlayerBaseController _player;
        protected Outline _outline;
        public bool IsReachable { get; set; }
         
        [Inject]
        private void OnInject(PlayerBaseController player)
        {
            _player = player;
            _outline = GetComponent<Outline>();
            IsReachable = false;
        }
        public void SetOutline(bool value)
        {
            if (_outline != null)
                _outline.enabled = value;
        }
        public abstract Item Item { get; }
        public void Pick()
        {
            _player.Obtain(Item);
            BackToPool();
        }
        public abstract string GetDescription();
        public void OnPointerClick(PointerEventData eventData)
        {
            if (!IsReachable)
                return;
            Pick();
        }
        public void OnPointerEnter(PointerEventData eventData) => SetOutline(true);
        public void OnPointerExit(PointerEventData eventData) => SetOutline(false);
        public void BackToPool()
        {
            this.gameObject.SetActive(false); //placeholder
        }
    }
}
