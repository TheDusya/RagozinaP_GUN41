using UnityEngine;

namespace Assets.Scripts.Scenery
{
    public class Volcano : MonoBehaviour
    {
        public void On() => gameObject.SetActive(true);
        public void Off() => gameObject.SetActive(false);
    }
}
