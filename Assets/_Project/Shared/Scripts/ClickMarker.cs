using UnityEngine;

namespace EcsWebinar.Shared
{
    public sealed class ClickMarker : MonoBehaviour
    {
        [SerializeField] private MarkerVisual visual;
        [SerializeField] private float heightOffset = 0.02f;

        private bool isShown;
        private Vector3 shownPoint;

        private void Awake()
        {
            visual.SetVisible(false);
        }

        public void Show(Vector3 point)
        {
            if (isShown && shownPoint == point)
                return;

            isShown = true;
            shownPoint = point;
            transform.position = point + Vector3.up * heightOffset;
            visual.SetVisible(true);
        }

        public void Hide()
        {
            if (!isShown)
                return;

            isShown = false;
            visual.SetVisible(false);
        }
    }
}
