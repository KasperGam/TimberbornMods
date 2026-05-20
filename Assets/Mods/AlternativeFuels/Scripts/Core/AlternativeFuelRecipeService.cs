
using System;
using System.Collections.Generic;
using System.Linq;
using Timberborn.SingletonSystem;
using Timberborn.Workshops;

namespace AlternativeFuels
{

    public class AlternativeFuelRecipeService : ILoadableSingleton
    {

        public readonly RecipeSpecService _recipeSpecService;
        public readonly FuelGroupSpecService _fuelGroupSpecService;

        public static AlternativeFuelRecipeService instance;

        public AlternativeFuelRecipeService(RecipeSpecService recipeSpecService, FuelGroupSpecService fuelGroupSpecService)
        {
            _recipeSpecService = recipeSpecService;
            _fuelGroupSpecService = fuelGroupSpecService;
        }

        public void Load()
        {
            AlternativeFuelRecipeService.instance = this;
        }

        public IEnumerable<RecipeSpec> GetAllFuelRecipes(string recipeID)
        {
            RecipeSpec recipe = _recipeSpecService.GetRecipe(recipeID);
            if (recipe == null)
            {
                return Enumerable.Empty<RecipeSpec>();
            }

            List<RecipeSpec> recipes = new List<RecipeSpec>();
            recipes.Add(recipe);
            FuelGroupSpec fuelGroup = _fuelGroupSpecService.GetFuelGroup(recipe.Fuel);

            if (recipe.ConsumesFuel && fuelGroup != null)
            {
                foreach (var alternativeFuel in fuelGroup.AlternativeFuels)
                {
                    RecipeSpec fuelRecipe = recipe with
                    {
                        Fuel = alternativeFuel.Fuel,
                        CyclesFuelLasts = (int)Math.Round(alternativeFuel.FuelCyclesMultiplier * recipe.CyclesFuelLasts),
                        FuelCapacity = (int)Math.Round(alternativeFuel.FuelCapacityMultiplier * recipe.FuelCapacity),
                    };
                    recipes.Add(fuelRecipe);
                }

            }
            return recipes;
        }

        public RecipeSpec GetRecipeForFuel(string baseRecipeId, string fuel)
        {
            return GetAllFuelRecipes(baseRecipeId).FirstOrDefault(recipe => recipe.Fuel == fuel);
        }

        public IEnumerable<string> GetAllFuels(RecipeSpec recipe)
        {
            if(!recipe.ConsumesFuel)
            {
                return Enumerable.Empty<string>();
            }
            return GetAllFuelRecipes(recipe.Id).Select(recipe => recipe.Fuel).ToList();
        }
    }
}
