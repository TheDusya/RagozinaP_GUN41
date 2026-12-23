using UnityEngine;
using UnityEngine.UI;

namespace EcsWebinar.Shared
{
    public class SelectionBox : MonoBehaviour
    {
        private RectTransform rtransform;
        private Image image;
        void Awake()
        {
            rtransform = GetComponent<RectTransform>();
            image = GetComponent<Image>();
            image.enabled = false;
        }

        public void Set(Rect rect)
        {
            image.enabled = true;

            rtransform.anchorMin = Vector2.zero;
            rtransform.anchorMax = Vector2.zero;
            rtransform.pivot = Vector2.zero;

            rtransform.anchoredPosition = new Vector2(rect.xMin, rect.yMin);
            rtransform.sizeDelta = new Vector2(rect.width, rect.height);
        }
        public void Hide()
        {
            image.enabled = false;
        }
    }
}
