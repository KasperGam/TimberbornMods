
using System.Collections.Generic;
using System.Collections.Immutable;
using Timberborn.BaseComponentSystem;
using Timberborn.Common;
using Timberborn.DropdownSystem;
using Timberborn.EntitySystem;
using Timberborn.Goods;
using Timberborn.GoodsUI;
using Timberborn.StatusSystemUI;
using Timberborn.Workshops;
using UnityEngine;

namespace AlternativeFuels.UI
{
    public class ManufactoryFuelsDropdownProvider : BaseComponent, IAwakableComponent, IInitializableEntity, IExtendedDropdownProvider, IDropdownProvider
    {
        public Manufactory _manufactory;

        public ManufactoryAlternativeFuelSelection _fuelSelection;

        public AlternativeFuelRecipeService _altFuelRecipeService;

        public GoodDescriber _goodDescriber;

        public IGoodService _goodService;

        public StatusListFragment _statusListFragment;

        public readonly List<string> _items = new List<string>();

        public IReadOnlyList<string> Items => _items.AsReadOnlyList();

        public ManufactoryFuelsDropdownProvider(AlternativeFuelRecipeService alternativeFuelRecipeService, StatusListFragment statusListFragment, GoodDescriber goodDescriber, IGoodService goodService)
        {
            _altFuelRecipeService = alternativeFuelRecipeService;
            _statusListFragment = statusListFragment;
            _goodDescriber = goodDescriber;
            _goodService = goodService;
        }

        public void Awake()
        {
            _manufactory = GetComponent<Manufactory>();
            _fuelSelection = _manufactory.GetComponent<ManufactoryAlternativeFuelSelection>();
        }

        public void InitializeEntity()
        {
            UpdateFuelItems();
        }

        public string GetValue()
        {
            return _fuelSelection.CurrentFuel;
        }

        public string GetValueLocKey()
        {
            return _goodService.GetGood(this.GetValue()).PluralDisplayNameLocKey;
        }

        public void SetValue(string value)
        {
            _fuelSelection.SetCurrentFuel(value);
            _statusListFragment.UpdateFragment();
        }

        public string FormatDisplayText(string value, bool selected)
        {
            return _goodDescriber.Describe(value);
        }

        public Sprite GetIcon(string value)
        {
            return _goodDescriber.GetIcon(value);
        }

        public ImmutableArray<string> GetItemClasses(string value)
        {
            return ImmutableArray<string>.Empty;
        }

        public void UpdateFuelItems()
        {
            _items.Clear();
            RecipeSpec currentRecipe = _manufactory.CurrentRecipe;
            if (currentRecipe != null && currentRecipe.ConsumesFuel)
            {
                _items.AddRange(_altFuelRecipeService.GetAllFuels(currentRecipe));
            }
        }
    }
}
