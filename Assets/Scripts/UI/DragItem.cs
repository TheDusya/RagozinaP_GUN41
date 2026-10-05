using Assets.Scripts.Items.Utilities;
using Assets.Scripts.Parameters;
using Assets.Scripts.Utilities.Buses;
using Assets.Scripts.Utilities.Dictionaries;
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
    public class DragItem : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        float _snapDistance;

        [Inject]
        TextManager _textManager;
        [Inject]
        UISignalBus _UISignalBus;
        RectTransform _rectTransform;
        Canvas _canvas;
        DragNDropSlot _currentSlot;
        DragNDropSlot _originalSlot;
        Item _item;
        Image _image;
        int _siblingIndex;
        Vector3 _originalScale;
        SpriteRenderer _renderer;
        bool _wasInCraft;

        [Inject]
        private void Inject(GameParameters gameParameters)
        {
            _snapDistance = gameParameters.SnapDistance;
        }
        private void OnEnable()
        {
            _UISignalBus.RemoveItem += OnRemoveItem;
        }

        private void Start()
        {
            _currentSlot = GetComponentInParent<DragNDropSlot>();
            _originalSlot = _currentSlot;
            SetItem(_currentSlot.Item);
            _rectTransform = GetComponent<RectTransform>();
            _canvas = GetComponentInParent<Canvas>();
            _siblingIndex = transform.GetSiblingIndex();
            _wasInCraft = false;
        }

        public void SetItem(Item item)
        {
            _item = item;
            if (_item != null)
            {
                _image = GetComponent<Image>();
                _image.enabled = true;
                _originalScale = _image.rectTransform.localScale;
                _image.sprite = _item.Sprite;
            }
            else
                _image.enabled = false;
        }

        public void OnBeginDrag(PointerEventData eventData) //TODO: сорздавать dragItem здесь
        {
            if (_currentSlot != null)
                _currentSlot.ExtractItem(_item); //TODO: take 1!!!
            transform.SetParent(_canvas.transform, true);
            _textManager.AskForTextAbout(_item.EntityType);
        }

        public void OnDrag(PointerEventData eventData) => _rectTransform.anchoredPosition += eventData.delta / _canvas.scaleFactor;

        public void OnEndDrag(PointerEventData eventData)
        {
            DragNDropSlot nearest = FindNearestSlot(eventData.position);
            if (nearest != null && (nearest.IsEmpty || nearest.Equals(_originalSlot)))
            {
                PlaceInSlotWithAdding(nearest);

                if (nearest.IsCraftSlot && !_wasInCraft)
                    _UISignalBus.OnAddItemToCraft(_item);
                else if (!nearest.IsCraftSlot && _wasInCraft)
                    _UISignalBus.OnRemoveItemFromCraft(_item);
            }
            else
                PlaceInSlotWithAdding(_currentSlot);
            _wasInCraft = _currentSlot.IsCraftSlot;
        }

        public void JustPlaceInSlot(DragNDropSlot slot)
        {
            _currentSlot = slot;
            transform.SetParent(slot.transform, true);

            if (slot == _originalSlot)
                transform.SetSiblingIndex(_siblingIndex);
            else
                transform.SetAsLastSibling();

            _rectTransform.anchoredPosition = Vector2.zero;
        }

        public void PlaceInSlotWithAdding(DragNDropSlot slot)
        {
            JustPlaceInSlot(slot);
            _currentSlot.AddItem(_item);
        }

        private DragNDropSlot FindNearestSlot(Vector2 position)
        {
            static float CountDist(Vector2 position, Slot slot)
            {
                var slotRect = (RectTransform)slot.transform;
                return Vector2.Distance(position, slotRect.TransformPoint(slotRect.rect.center));
            }
            DragNDropSlot best = null;
            float bestDist = _snapDistance;
            var options = FindObjectsOfType<CraftSlot>();
            foreach (var slot in options) //TODO: keep List
            {
                var dist = CountDist(position, slot);
                if (dist < bestDist)
                {
                    bestDist = dist;
                    best = slot;
                }
            }
            if (CountDist(position, _originalSlot) < bestDist)
                return _originalSlot;
            else
                return best;
        }

        private void OnRemoveItem(InventoryItem item)
        {
            if (item.Item.EntityType == _item.EntityType)
            {
                _currentSlot.SetEmpty();
                JustPlaceInSlot(_originalSlot);
                //TODO: FIX THIS!!!!
            }
        }

        private void OnDisable()
        {
            _UISignalBus.RemoveItem -= OnRemoveItem;

        }
    }
}
