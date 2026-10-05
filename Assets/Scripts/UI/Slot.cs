using Assets.Scripts.Items.Utilities;
using Assets.Scripts.Parameters;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;
using static Assets.Scripts.Parameters.Constants;

namespace Assets.Scripts.UI
{
    public class Slot : MonoBehaviour
    {
        protected Item _item;
        protected Image _spriteImage;
        protected int _number;
        [DisallowNull]
        public Item Item { get => _item; }
        public bool IsEmpty => _item == null;

        [Inject]
        private void OnInject()
        {
            _spriteImage = gameObject.GetComponentsInChildren<Image>().Where(el => el.gameObject.CompareTag(Constants.TagNames.SpriteTag)).FirstOrDefault();
            if (_spriteImage == null)
                Debug.LogError("Sprite not found!");
            _spriteImage.sprite = null;
        }
        public virtual void ExtractItem(Item item)
        {
            Debug.Assert(item == _item, "Trying to extract incorrect item from slot");
            if (_number > 1)
                SetNumber(_number - 1);
            else
                SetEmpty();
        }
        public void SetEmpty()
        {
            _item = null;
            _spriteImage.enabled = false;
            SetNumber(0);
        }
        public virtual void SetItem(Item item, int number = 1)
        {
            _item = item;
            _spriteImage.enabled = true;
            _spriteImage.sprite = item.Sprite;
            SetNumber(number);
        }

        public void AddItem(Item item, int number = 1)
        {
            if (_item == null)
                SetItem(item, number);
            else if (item == _item)
                SetNumber(_number + number);
            else
                Debug.LogError("Wrong item!");
        }

        protected virtual void SetNumber(int number) => _number = number;
        public void UpdateNumber(int number) => SetNumber(number + _number);
    }
}
