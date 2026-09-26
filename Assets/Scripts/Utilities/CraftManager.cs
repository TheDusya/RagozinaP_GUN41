using Assets.Scripts.Items.Utilities;
using Assets.Scripts.Parameters;
using Assets.Scripts.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace Assets.Scripts.Utilities
{
    public class CraftManager : MonoBehaviour
    {
        [SerializeField]
        List<Recipe> _recipes;
        [Inject]
        UISignalBus _uISignalBus;
        readonly System.Random _random = new();
        List<Item> _itemsInCraft;

        public void OnEnable()
        {
            _itemsInCraft = new();
            _uISignalBus.AddItemToCraft += AddItem;
            _uISignalBus.RemoveItemFromCraft += RemoveItem;
        }

        public void AddItem(Item item)
        {
            if(_itemsInCraft.Count >= Constants.Numbers.MaxRecipeLength)
                Debug.LogError("Somehow, the max ingredient amount was exceeded.");
            _itemsInCraft.Add(item);
        }

        public void RemoveItem(Item item)
        {
            if (!_itemsInCraft.Remove(item))
                Debug.LogError($"Item {item} not found among the ingredients.");
        }

        public List<(Recipe, List<Item>)> GetPossibleVariations()
        {
            if (_itemsInCraft.Count > Constants.Numbers.MaxRecipeLength) 
                return new();
            var result = new List<(Recipe, List<Item>)>();
            foreach (var recipe in _recipes)
                if (recipe.IsCraftableFrom(_itemsInCraft, out var itemsLeftToAdd))
                    result.Add((recipe, itemsLeftToAdd));
            return result;
        }

        public void OnHint() => throw new NotImplementedException();
        public void OnCraft() => throw new NotImplementedException();

        public Recipe GetRandomRecipe(out List<Item> itemsLeftToAdd)
        {
            var allPossible = GetPossibleVariations();
            var chosen = allPossible[_random.Next(allPossible.Count)];
            itemsLeftToAdd = chosen.Item2;
            return chosen.Item1;
        }
        public void OnDisable()
        {
            _uISignalBus.AddItemToCraft -= AddItem;
            _uISignalBus.RemoveItemFromCraft -= RemoveItem;
        }
    }
}
