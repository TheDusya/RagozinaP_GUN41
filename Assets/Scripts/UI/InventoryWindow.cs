using Assets.Scripts.Text;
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
        [Inject]
        TextManager _textManager;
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
        }

        private void OnEnable()
        {
            _signalBus.PickSlot += PickSlot;
            _signalBus.JustUnpickSlot += JustUnpickSlot;

            SetNulls();
        }

        private void SetNulls()
        {
            _confirmButtonImage.sprite = _badSprite;
            _currentItemImage.enabled = false;
            _currentItemText.text = _textManager.GetDefault(); //TODO: better text management
            _currentItemImage.sprite = null;
        }

        private void PickSlot(InventorySlot slot)
        {
            _currentSlot = slot;
            _currentItemImage.enabled = true;
            _currentItemImage.sprite = slot.Item.Sprite;
            _confirmButtonImage.sprite = slot.IsEquippable ? _goodSprite : _badSprite;
            _currentItemText.text = slot.Item.Description ;
        }
        private void JustUnpickSlot(InventorySlot slot) => SetNulls();

        private void OnDisable()
        {
            _signalBus.PickSlot -= PickSlot;
            _signalBus.JustUnpickSlot -= JustUnpickSlot;
        }

    }
}
