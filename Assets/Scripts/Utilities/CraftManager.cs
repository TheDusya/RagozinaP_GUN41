using Assets.Scripts.Items.Utilities;
using Assets.Scripts.Parameters;
using Assets.Scripts.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace Assets.Scripts.Utilities
{
    public class CraftManager : MonoBehaviour
    {
        [SerializeField]
        List<Recipe> _recipes;
        [SerializeField]
        List<CraftSlot> _craftSlots;
        readonly System.Random _random = new();

        public List<(Recipe, List<Item>)> GetPossibleVariations(List<Item> items)
        {
            if (items.Count > Constants.Numbers.MaxRecipeLength) 
                return new();
            var result = new List<(Recipe, List<Item>)>();
            foreach (var recipe in _recipes)
                if (recipe.IsCraftableFrom(items, out var itemsLeftToAdd))
                    result.Add((recipe, itemsLeftToAdd));
            return result;
        }

        public Recipe GetRandomRecipe(List<Item> items, out List<Item> itemsLeftToAdd)
        {
            var allPossible = GetPossibleVariations(items);
            var chosen = allPossible[_random.Next(allPossible.Count)];
            itemsLeftToAdd = chosen.Item2;
            return chosen.Item1;
        }

        private void OnValidate()
        {
            if (_craftSlots.Count > Constants.Numbers.MaxRecipeLength)
                _craftSlots.RemoveRange(Constants.Numbers.MaxRecipeLength, _craftSlots.Count - Constants.Numbers.MaxRecipeLength);
        }
    }
}
