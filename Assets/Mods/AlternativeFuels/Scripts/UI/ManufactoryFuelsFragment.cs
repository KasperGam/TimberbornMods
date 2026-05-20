using System;
using Timberborn.BaseComponentSystem;
using Timberborn.CoreUI;
using Timberborn.DropdownSystem;
using Timberborn.EntityPanelSystem;
using Timberborn.TooltipSystem;
using Timberborn.Workshops;
using UnityEngine.UIElements;

namespace AlternativeFuels.UI
{
    public class ManufactoryFuelsFragment : IEntityPanelFragment
    {
        public readonly VisualElementLoader _visualElementLoader;

        public readonly ITooltipRegistrar _tooltipRegistrar;

        public readonly DropdownItemsSetter _dropdownItemsSetter;

        public Manufactory _manufactory;

        public ManufactoryAlternativeFuelSelection _fuelsSelection;

        public ManufactoryFuelsDropdownProvider _manufactoryFuelsDropdownProvider;

        public Dropdown _dropdown;

        public VisualElement _root;

        public bool _hasAlternativeFuels;

        public bool Visible
        {
            get
            {
                if (_manufactory != null && _manufactory.HasCurrentRecipe && _fuelsSelection != null)
                {
                    return _manufactory.CurrentRecipe.ConsumesFuel && _fuelsSelection.CurrentFuel != null;
                }

                return false;
            }
        }

        public ManufactoryFuelsFragment(VisualElementLoader visualElementLoader, ITooltipRegistrar tooltipRegistrar, DropdownItemsSetter dropdownItemsSetter)
        {
            _visualElementLoader = visualElementLoader;
            _tooltipRegistrar = tooltipRegistrar;
            _dropdownItemsSetter = dropdownItemsSetter;
        }

        public VisualElement InitializeFragment()
        {
            string elementName = "ManufactoryFuelsFragment";
            _root = _visualElementLoader.LoadVisualElement(elementName);
            _dropdown = _root.Q<Dropdown>("Fuels");
            _tooltipRegistrar.RegisterLocalizable(_dropdown, () => _manufactoryFuelsDropdownProvider.GetValueLocKey());
            _root.ToggleDisplayStyle(visible: false);
            return _root;
        }

        public void ShowFragment(BaseComponent entity)
        {
            _manufactory = entity.GetComponent<Manufactory>();
            if(_manufactory == null)
            {
                return;
            }

            _fuelsSelection = _manufactory.GetComponent<ManufactoryAlternativeFuelSelection>();
            _manufactoryFuelsDropdownProvider = _manufactory.GetComponent<ManufactoryFuelsDropdownProvider>();
            _manufactory.RecipeChanged += OnProductionRecipeChanged;
            _fuelsSelection.FuelChanged += OnFuelChanged;

            _root.ToggleDisplayStyle(Visible);
            _manufactoryFuelsDropdownProvider.UpdateFuelItems();
            if (Visible)
            {
                _dropdownItemsSetter.SetLocalizableItems(_dropdown, _manufactoryFuelsDropdownProvider);
            }
        }

        public void UpdateFragment()
        {
            _root.ToggleDisplayStyle(Visible);
        }

        public void ClearFragment()
        {
            if(_manufactory != null)
            {
                _manufactory.RecipeChanged -= OnProductionRecipeChanged;
            }
            if(_fuelsSelection != null)
            {
                _fuelsSelection.FuelChanged -= OnFuelChanged;
            }
            _dropdown.ClearItems();
            _manufactory = null;
            _manufactoryFuelsDropdownProvider = null;
            _fuelsSelection = null;
            _root.ToggleDisplayStyle(visible: false);
        }

        public void OnProductionRecipeChanged(object sender, EventArgs e)
        {
            _manufactoryFuelsDropdownProvider.UpdateFuelItems();
            if (Visible)
            {
                _dropdownItemsSetter.SetLocalizableItems(_dropdown, _manufactoryFuelsDropdownProvider);
                _dropdown.UpdateSelectedValue();
            } else
            {
                _dropdown.ClearItems();
            }
            _root.ToggleDisplayStyle(Visible);
        }

        public void OnFuelChanged(object sender, EventArgs e)
        {
            if (Visible)
            {
                if (_dropdown._items.Count == 0)
                {
                    _dropdownItemsSetter.SetLocalizableItems(_dropdown, _manufactoryFuelsDropdownProvider);
                }
                _dropdown.UpdateSelectedValue();
            }
            _root.ToggleDisplayStyle(Visible);
        }
    }
}
