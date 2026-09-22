using Assets.Scripts.Parameters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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
        [SerializeField]
        Item Result;
        private void OnValidate()
        {
            int max = Constants.Numbers.MaxRecipeLength;
            if (_ingredients.Count > max)
                _ingredients.RemoveRange(max, _ingredients.Count - max);
        }
    }
}
