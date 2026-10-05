using Assets.Scripts.Items.Utilities;
using Assets.Scripts.Parameters;
using Assets.Scripts.Player;
using Assets.Scripts.Utilities.Buses;
using Assets.Scripts.Utilities.Dictionaries;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using Zenject;

namespace Assets.Scripts.Utilities
{
    public class CraftManager : MonoBehaviour
    {
        [SerializeField]
        List<Recipe> _recipes;
        [Inject]
        UISignalBus _UISignalBus;
        [Inject]
        TextManager _textManager;
        [Inject]
        PlayerBaseController _player;
        readonly System.Random _random = new();
        List<Item> _itemsInCraft;

        public void OnEnable()
        {
            _itemsInCraft = new();
            _UISignalBus.AddItemToCraft += AddItem;
            _UISignalBus.RemoveItemFromCraft += RemoveItem;
            _UISignalBus.RemoveItem += RemoveItem;
        }

        public void AddItem(Item item)
        {
            if(_itemsInCraft.Count >= Constants.Numbers.MaxRecipeLength)
                Debug.LogError("Somehow, the max ingredient amount was exceeded.");
            _itemsInCraft.Add(item);
        }

        public void RemoveItem(Item item)
        {
            _itemsInCraft.Remove(item);
                //Debug.LogError($"Item {item} not found among the ingredients.");
        }

        public List<(Recipe recipe, List<Item> leftovers)> GetPossibleVariations()
        {
            if (_itemsInCraft.Count > Constants.Numbers.MaxRecipeLength) 
                return new();
            var result = new List<(Recipe, List<Item>)>();
            foreach (var recipe in _recipes)
                if (recipe.IsCraftableFrom(_itemsInCraft, out var itemsLeftToAdd))
                    result.Add((recipe, itemsLeftToAdd));
            return result;
        }

        public void OnHint()
        {
            var recipe = GetRandomRecipe(out _); //TODO?
            if (recipe == null)
                _textManager.PrintMessage("No recipes with these elements");
            else
                _textManager.PrintMessage(recipe.ToString());
        }
        public void OnCraft()
        {
            var recipe = GetFinalRecipe();
            if (recipe == null)
                _textManager.PrintMessage("No recipes with these elements");
            else
                _UISignalBus.OnCraftFinished(recipe);
        }

        public Recipe GetRandomRecipe(out List<Item> itemsLeftToAdd)
        {
            itemsLeftToAdd = null;
            var allPossible = GetPossibleVariations();
            if (allPossible.Count == 0)
                return null;
            var chosen = allPossible[_random.Next(allPossible.Count)];
            itemsLeftToAdd = chosen.leftovers;
            return chosen.recipe;
        }

        private Recipe GetFinalRecipe()
        {
            var allPossible = GetPossibleVariations();
            if (allPossible.Count != 1 || allPossible.First().leftovers.Any())
                return null;
            return allPossible.First().recipe;
        }

        public void OnDisable()
        {
            _UISignalBus.AddItemToCraft -= AddItem;
            _UISignalBus.RemoveItemFromCraft -= RemoveItem;
        }
    }
}
