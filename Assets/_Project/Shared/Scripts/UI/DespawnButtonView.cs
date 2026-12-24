using EcsWebinar.Shared.UI;
using UnityEngine;
using UnityEngine.UI;

namespace EcsWebinar.Shared.UI
{
    public class DespawnButtonView : MonoBehaviour, IDespawnCommandView
    {
        [SerializeField] private Button button;

        private bool clicked;

        private void Awake()
        {
            button.onClick.AddListener(() => clicked = true);
        }

        public bool ConsumeDespawnClick()
        {
            var wasClicked = clicked;
            clicked = false;
            return wasClicked;
        }
    }
}
