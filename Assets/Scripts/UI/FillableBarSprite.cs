using UnityEngine;
using UnityEngine.UI;

namespace Assets.Scripts.UI
{
    [RequireComponent(typeof(Image))]
    public class FillableBarSprite : MonoBehaviour
    {
        private Image _image;

        public void OnEnable() => _image = GetComponent<Image>();

        public void SetFilling(float amount)
        {
            if (amount < 0 || amount > 1) 
                Debug.LogError("Wrong percentage!");
            else 
                _image.fillAmount = amount;
        }
    }
}
