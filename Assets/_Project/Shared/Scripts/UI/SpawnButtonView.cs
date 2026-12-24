using UnityEngine;
using UnityEngine.UI;

namespace EcsWebinar.Shared.UI
{
    public sealed class SpawnButtonView : MonoBehaviour, ISpawnCommandView
    {
        [SerializeField] private Button button;

        private bool clicked;

        private void Awake()
        {
            button.onClick.AddListener(() => clicked = true);
        }

        public bool ConsumeSpawnClick()
        {
            var wasClicked = clicked;
            clicked = false;
            return wasClicked;
        }
    }
}
