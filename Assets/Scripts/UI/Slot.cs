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

namespace Assets.Scripts.UI
{
    public class Slot : MonoBehaviour
    {
        protected Item _item;
        protected Image _sprite;
        [DisallowNull]
        public Item Item { get => _item; }
        public bool IsEmpty => _item == null;

        [Inject]
        private void OnInject()
        {
            _sprite = gameObject.GetComponentsInChildren<Image>().Where(el => el.gameObject.CompareTag(Constants.TagNames.SpriteTag)).FirstOrDefault();
            if (_sprite == null)
                Debug.LogError("Sprite not found!");
        }
        public void SetItem(Item item)
        {
            _item = item;
            _sprite.sprite = item.Sprite;
        }
        public void ExtractItem(Item item)
        {
            Debug.Assert(item == _item, "Trying to extract incorrect item from slot");
            _item = null;
            _sprite.sprite = null;
        }
    }
}
