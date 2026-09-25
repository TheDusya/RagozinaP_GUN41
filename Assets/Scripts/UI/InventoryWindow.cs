using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace Assets.Scripts.UI
{
    internal class InventoryWindow : MonoBehaviour
    {
        [Inject]
        UISignalBus _signalBus;
        [SerializeField]
        Sprite _goodSprite;
        [SerializeField]
        Sprite _badSprite;
        [SerializeField]
        GameObject _confirmButton;
        [SerializeField]
        GameObject _currentItem;
        [SerializeField]
        TextMeshProUGUI _currentItemText;

        Image _confirmButtonImage;
        Image _currentItemImage;
        InventorySlot _currentSlot;

        [Inject]
        private void OnInject()
        {
            _signalBus.PickSlot += PickSlot;
            _signalBus.JustUnpickSlot += JustUnpickSlot;

            if (_confirmButton == null)
                Debug.LogError("No confirm button!");
            _confirmButtonImage = _confirmButton.GetComponent<Image>();
            if (_confirmButtonImage == null)
                Debug.LogError("No confirm button image!");

            if (_currentItem == null)
                Debug.LogError("No current item object");
            _currentItemImage = _currentItem.GetComponent<Image>();
            if (_currentItemImage == null)
                Debug.LogError("No current item image!");

            _confirmButtonImage.sprite = _badSprite;
            _currentItemText.text = "";
        }
        private void PickSlot(InventorySlot slot)
        {
            _currentSlot = slot;
            _currentItemImage.sprite = slot.Item.Sprite;
            _confirmButtonImage.sprite = slot.IsEquippable ? _goodSprite : _badSprite;
            _currentItemText.text = slot.Item.Description ;
        }
        private void JustUnpickSlot(InventorySlot slot)
        {
            _currentSlot = null;
            _currentItemImage.sprite = null;
            _confirmButtonImage.sprite = _badSprite;
            _currentItemText.text = "";

        }
        private void OnDestroy()
        {
            _signalBus.PickSlot -= PickSlot;
            _signalBus.JustUnpickSlot -= JustUnpickSlot;
        }

    }
}
