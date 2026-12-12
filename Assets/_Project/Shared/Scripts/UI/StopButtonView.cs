using UnityEngine;
using UnityEngine.UI;

namespace EcsWebinar.Shared.UI
{
    // Колбэк кнопки только ставит флаг: система забирает его в свой ход.
    public sealed class StopButtonView : MonoBehaviour, IStopCommandView
    {
        [SerializeField] private Button button;

        private bool clicked;

        private void Awake()
        {
            button.onClick.AddListener(() => clicked = true);
        }

        public bool ConsumeStopClick()
        {
            var wasClicked = clicked;
            clicked = false;
            return wasClicked;
        }
    }
}
