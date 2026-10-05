using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Scripts.UI
{
    public abstract class Bar : MonoBehaviour
    {
        float _maxValue;
        float _currentValue;
        List<FillableBarSprite> _barElements;
        int _elemCount;

        protected void Init(float maxValue, float currentValue)
        {
            _maxValue = maxValue;
            _currentValue = currentValue;
            _barElements = gameObject.GetComponentsInChildren<FillableBarSprite>().OrderBy(el => el.transform.position.x).ToList();
            if (_barElements == null || !_barElements.Any())
                Debug.Log("Bar not found!");
            _elemCount = _barElements.Count;
        }

        protected void Init(float maxValue) => Init(maxValue, maxValue);
        public void Set(float value)
        {
            if (value >= _maxValue && value < 0)
                Debug.LogError("Wrong value in bar!!!");
            _currentValue = value;
            float wholePercentage = _currentValue / _maxValue;
            float barFilling = wholePercentage * _elemCount;
            for (int i = 0; i < _elemCount; i++)
                _barElements[i].SetFilling(Mathf.Clamp01(barFilling - i));
            if (value == 0)
                BarEnd();

        }

        public void Add(float value) => Set(Mathf.Min(_maxValue, _currentValue + value));
        public void Subtract(float value)
        {
            if (_currentValue > value)
                Set(_currentValue - value);
            else
                Set(0);
        }
        protected abstract void BarEnd();
    }
}
