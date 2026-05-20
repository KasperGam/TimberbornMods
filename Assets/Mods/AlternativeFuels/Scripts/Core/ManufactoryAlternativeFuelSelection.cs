
using System;
using Timberborn.BaseComponentSystem;
using Timberborn.BlockSystem;
using Timberborn.Persistence;
using Timberborn.Workshops;
using Timberborn.WorldPersistence;

namespace AlternativeFuels
{
    public class ManufactoryAlternativeFuelSelection : BaseComponent, IAwakableComponent, IPersistentEntity, IFinishedStateListener {

        public static readonly ComponentKey ManufactoryAltFuelKey = new ComponentKey("ManufactoryFuelSelection");

        public static readonly PropertyKey<string> CurrentAlternativeFuelIdKey = new PropertyKey<string>("CurrentFuel");

        public string CurrentFuel { get; set; }

        public Manufactory _manufactory;

        public AlternativeFuelRecipeService _altFuelRecipeService;

        public bool HasAlternativeFuel
        {
            get
            {
                if (_manufactory == null) return false;
                return _manufactory.HasCurrentRecipe && _manufactory.CurrentRecipe.ConsumesFuel && CurrentFuel != null;
            }
        }

        public event EventHandler FuelChanged;

        public ManufactoryAlternativeFuelSelection(AlternativeFuelRecipeService alternativeFuelRecipeService)
        {
            _altFuelRecipeService = alternativeFuelRecipeService;
        }

        public void Awake()
        {
            _manufactory = GetComponent<Manufactory>();
            DisableComponent();
        }

        public void OnEnterFinishedState()
        {
            EnableComponent();
            _manufactory.RecipeChanged += OnProductionRecipeChanged;
            if(CurrentFuel == null && _manufactory.HasCurrentRecipe && _manufactory.CurrentRecipe.ConsumesFuel)
            {
                SetCurrentFuel(_manufactory.CurrentRecipe.Fuel);
            } else
            {
                SetCurrentFuel(CurrentFuel);
            }
        }

        public void OnExitFinishedState()
        {
            DisableComponent();
            _manufactory.RecipeChanged -= OnProductionRecipeChanged;
            CurrentFuel = null;
        }

        public void Save(IEntitySaver entitySaver)
        {
            IObjectSaver component = entitySaver.GetComponent(ManufactoryAltFuelKey);
            if(HasAlternativeFuel)
            {
                component.Set(CurrentAlternativeFuelIdKey, CurrentFuel);
            }
        }

        public void Load(IEntityLoader entityLoader)
        {
            IObjectLoader component = entityLoader.GetComponent(ManufactoryAltFuelKey);
            if(component.Has(CurrentAlternativeFuelIdKey))
            {
                CurrentFuel = component.Get(CurrentAlternativeFuelIdKey);
            }
        }

        public void SetCurrentFuel(string fuel)
        {
            CurrentFuel = fuel;
            this.FuelChanged?.Invoke(this, EventArgs.Empty);
            if (CurrentFuel != null && _manufactory.HasCurrentRecipe && _manufactory.CurrentRecipe.ConsumesFuel && _manufactory.CurrentRecipe.Fuel != CurrentFuel) {
                _manufactory.SetRecipe(_altFuelRecipeService.GetRecipeForFuel(_manufactory.CurrentRecipe.Id, CurrentFuel));
            }
        }

        public void OnProductionRecipeChanged(object sender, EventArgs e)
        {
            if(_manufactory.HasCurrentRecipe && _manufactory.CurrentRecipe.ConsumesFuel)
            {
                SetCurrentFuel(_manufactory.CurrentRecipe.Fuel);
            } else
            {
                CurrentFuel = null;
                this.FuelChanged?.Invoke(this, EventArgs.Empty);
            }
        }
    }
}
