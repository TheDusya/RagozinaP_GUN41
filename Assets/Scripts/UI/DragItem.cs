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
    public class DragItem : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        float _snapDistance;

        RectTransform _rectTransform;
        Canvas _canvas;
        DragNDropSlot _currentSlot;
        DragNDropSlot _originalSlot;
        Item _item;
        Image _image;
        Vector3 _originalScale;
        SpriteRenderer _renderer;

        [Inject]
        private void Inject(GameParameters gameParameters)
        {
            _snapDistance = gameParameters.SnapDistance;
        }

        private void Awake()
        {
            _currentSlot = GetComponentInParent<DragNDropSlot>();
            _originalSlot = _currentSlot;
            _item = _currentSlot.Item;
            _image = GetComponent<Image>();
            _originalScale = _image.rectTransform.localScale;
            _image.sprite = _item.Sprite;
            _rectTransform = GetComponent<RectTransform>();
            _canvas = GetComponentInParent<Canvas>();
        }


        public void OnBeginDrag(PointerEventData eventData) //TODO: сорздавать dragItem здесь
        {
            if (_currentSlot != null)
                _currentSlot.ExtractItem(_item); //TODO: take 1!!!
            transform.SetParent(_canvas.transform, true);
        }

        public void OnDrag(PointerEventData eventData) => _rectTransform.anchoredPosition += eventData.delta / _canvas.scaleFactor;

        public void OnEndDrag(PointerEventData eventData)
        {
            DragNDropSlot nearest = FindNearestSlot(eventData.position);
            if (nearest != null && (nearest.IsEmpty || nearest.Equals(_originalSlot)))
                PlaceInSlot(nearest);
            else
                PlaceInSlot(_currentSlot);

        }

        public void PlaceInSlot(DragNDropSlot slot)
        {
            _currentSlot = slot;
            slot.AddItem(_item);
            transform.SetParent(slot.transform, true);
            _rectTransform.anchoredPosition = Vector2.zero;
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
    }
}
