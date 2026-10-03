using UnityEngine;

namespace Assets.Scripts.UI
{
    public class Window : MonoBehaviour
    {
        public void SetActive(bool value) => gameObject.SetActive(value);
        public bool IsActive() => gameObject.activeSelf;
    }
}
