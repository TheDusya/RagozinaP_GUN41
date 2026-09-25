using Assets.Scripts.Parameters;
using Assets.Scripts.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Zenject;

namespace Assets.Scripts.Inventory
{
    public abstract class Slot : MonoBehaviour, IPointerClickHandler
    {
        protected InventorySignalBus _signalBus;
        protected Image _spriteImage;
        public InventoryItem Item { get; private set; }

        [Inject]
        private void OnInject(InventorySignalBus signalBus, GameParameters gameParameters)
        {
            _signalBus = signalBus;
        }

        private void OnEnable()
        {
            _spriteImage = gameObject.GetComponentsInChildren<Image>().Where(el => el.gameObject.CompareTag(Constants.TagNames.SpriteTag)).FirstOrDefault();
            if (_spriteImage == null)
                Debug.LogError("Sprite not found!");
        }

        public abstract void OnPointerClick(PointerEventData eventData);

        public void SetItem(InventoryItem item)
        {
            Item = item;
            _spriteImage.sprite = item.Item.Sprite;
        }

        public void UnsetItem()
        {
            Item = null;
            _spriteImage.sprite = null;
        }
    }
}
