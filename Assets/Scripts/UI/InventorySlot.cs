using Assets.Scripts.Items.Utilities;
using Assets.Scripts.Parameters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Zenject;

namespace Assets.Scripts.UI
{
    internal class InventorySlot : MonoBehaviour, IPointerClickHandler
    {
        [Inject]
        UISignalBus _signalBus;
        private Image _border;
        private Image _sprite;
        private Item _item;

        private void OnEnable()
        {
            _border = gameObject.GetComponents<Image>().Where(el => el.gameObject.CompareTag(NameConstants.TagNames.BorderTag)).FirstOrDefault();
            if (_border == null)
                Debug.LogError("Border not found!");
            _sprite = gameObject.GetComponents<Image>().Where(el => el.gameObject.CompareTag(NameConstants.TagNames.SpriteTag)).FirstOrDefault();
            if (_sprite == null)
                Debug.LogError("Sprite not found!");
        }

        public void SetItem(Item item)
        {
            _item = item;
            _sprite.sprite = item.Sprite;
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            _border.gameObject.SetActive(true);
            _signalBus.OnClickSlot(this);
        }

        public void OnOutsideClick(InventorySlot slot)
        {
            if (slot != this)
                _border.gameObject.SetActive(false);
        }
        private void OnDisable()
        {
            _signalBus.ClickSlot -= OnOutsideClick;
        }
    }
}
