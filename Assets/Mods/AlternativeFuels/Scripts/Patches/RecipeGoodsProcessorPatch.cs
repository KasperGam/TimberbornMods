
using System;
using AlternativeFuels;
using HarmonyLib;
using System.Collections.Generic;
using System.Linq;
using Timberborn.Goods;
using Timberborn.Workshops;
using UnityEngine;

[HarmonyPatch(typeof(RecipeGoodsProcessor))]
public class RecipeGoodsProcessorPatch
{
    [HarmonyPatch(nameof(RecipeGoodsProcessor.ProcessRecipes))]
    [HarmonyPostfix]
    public static void ProcessRecipesPostfix(RecipeGoodsProcessor __instance, ref Dictionary<StorableGood, int> __result, IEnumerable<string> recipeIds)
    {
        // We use a statically set reference here since all code must be static in a patch
        // This is ok for singleton injected objects. The static ref should be setup by the dependency injection within this context
        FuelGroupSpecService _fuelGroupService = FuelGroupSpecService.instance;
        if(_fuelGroupService == null)
        {
            Debug.LogError("Alternative Fuels: FuelGroupSpecService is null in game object! This should never happen!");
            return;
        }
        List<StorableGood> goods = __result.Keys.ToList();

        // Gather all fuels for each recipe in a set to check later
        HashSet<string> fuels = new HashSet<string>();
        foreach (string recipeId in recipeIds)
        {
            RecipeSpec recipe = __instance._recipeSpecService.GetRecipe(recipeId);
            if (recipe != null)
            {
                fuels.Add(recipe.Fuel);
            }
        }
        // Go through each good added by the base implementation, then add extra fuels if we find them in fuel group specs
        foreach (StorableGood good in goods)
        {
            string goodId = good.GoodId;
            // Only add fuels!
            if (!fuels.Contains(goodId))
            {
                continue;
            }
            // If there is a fuel group for the given fuel, let's add it
            FuelGroupSpec fuelGroupSpec = _fuelGroupService.GetFuelGroup(goodId);
            if(fuelGroupSpec != null)
            {

                foreach (FuelGroupFuelSpec fuel in fuelGroupSpec.AlternativeFuels)
                {
                    StorableGood fuelGood = StorableGood.CreateAsGivable(fuel.Fuel);
                    // Multiply base capacity by the defined multiplier in the spec
                    int baseCapacity = __result[good];
                    int capacity = (int)Math.Round(baseCapacity * fuel.FuelCapacityMultiplier);
                    // This will set/increase the amount that is storable in the inventory
                    RecipeGoodsProcessor.IncreaseAmount(__result, fuelGood, capacity);
                }
            }
        }
    }
}
