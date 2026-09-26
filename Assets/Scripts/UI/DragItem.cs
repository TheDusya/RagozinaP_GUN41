using Assets.Scripts.Items.Utilities;
using Assets.Scripts.Parameters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets.Scripts.UI
{
    public class DragItem : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        float _snapDistance;

        RectTransform _rectTransform;
        CanvasGroup _canvasGroup;
        Canvas _canvas;
        Transform _originalParent;
        DragNDropSlot _currentSlot;
        Item _item;

        private void Inject(GameParameters gameParameters)
        {
            _snapDistance = gameParameters.SnapDistance;
        }

        private void Awake()
        {
            _rectTransform = GetComponent<RectTransform>();
            _canvasGroup = GetComponent<CanvasGroup>();
            _canvas = GetComponentInParent<Canvas>();
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            _originalParent = transform.parent;

            if (_currentSlot != null)
            {
                _currentSlot.ExtractItem(_item); //TODO: take 1!!!
                _currentSlot = null;
            }
            transform.SetParent(_canvas.transform, true);
            transform.SetAsLastSibling();

            _canvasGroup.blocksRaycasts = false;
        }

        public void OnDrag(PointerEventData eventData) => _rectTransform.anchoredPosition += eventData.delta / _canvas.scaleFactor;

        public void OnEndDrag(PointerEventData eventData)
        {
            _canvasGroup.blocksRaycasts = true;

            DragNDropSlot nearest = FindNearestSlot();
            if (nearest != null && nearest.IsEmpty)
                PlaceInSlot(nearest);
            else
                ReturnToParent();
        }

        public void PlaceInSlot(DragNDropSlot slot)
        {
            _currentSlot = slot;
            slot.SetItem(_item);
            transform.SetParent(slot.transform, true);
            _rectTransform.anchoredPosition = Vector2.zero;
        }

        private DragNDropSlot FindNearestSlot()
        {
            DragNDropSlot best = null;
            float bestDist = _snapDistance;

            foreach (var slot in FindObjectsOfType<DragNDropSlot>()) //TODO: keep List
            {
                float dist = Vector2.Distance(_rectTransform.position, slot.transform.position);
                if (dist < bestDist)
                {
                    bestDist = dist;
                    best = slot;
                }
            }
            return best;
        }

        private void ReturnToParent() => transform.SetParent(_originalParent, true);
    }
}
