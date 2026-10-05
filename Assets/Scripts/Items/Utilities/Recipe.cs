using Assets.Scripts.Parameters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Unity.VisualScripting;
using Unity.VisualScripting.Dependencies.Sqlite;
using UnityEngine;

namespace Assets.Scripts.Items.Utilities
{
    [CreateAssetMenu(fileName = "Recipes")]
    public class Recipe : ScriptableObject
    {
        [Serializable]
        public struct CraftingItem
        {
            public Item Item;
            public bool IsDestroyed;
        }
        [SerializeField]
        List<CraftingItem> _ingredients;
        public List<CraftingItem> Ingredients { get =>  _ingredients; }
        List<Item> _ingrediensList;
        [SerializeField]
        Item _result;
        public Item Result { get => _result; }

        private void Awake()
        {
            _ingrediensList = _ingredients.Select(i => i.Item).ToList();
        }
        public bool IsCraftableFrom(List<Item> items, out List<Item> itemsLeftToAdd)
        {
            itemsLeftToAdd = new(_ingrediensList);
            if (items.Count > _ingredients.Count) 
                return false;
            foreach (var item in items)
                if (!itemsLeftToAdd.Remove(item))
                    return false;
            return true;
        }
        private void OnValidate()
        {
            int max = Constants.Numbers.MaxRecipeLength;
            if (_ingredients.Count > max)
                _ingredients.RemoveRange(max, _ingredients.Count - max);
        }

        public string ToString()
        {
            string res = "";
            var strings = _ingrediensList.Select(el => el.EntityType.ToString());
            res = string.Join(" + \n", strings);
            res = res + " -> \n" + _result.EntityType.ToString();
            return res;
        }
    }
}
