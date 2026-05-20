using HarmonyLib;
using System.Collections.Generic;
using System.Linq;
using Timberborn.Goods;
using Timberborn.GoodsUI;
using Timberborn.Workshops;
using Timberborn.WorkshopsUI;
using UnityEngine.UIElements;

[HarmonyPatch(typeof(ManufactoryDescriber))]
public class ManufactoryDescriberPatch
{
    [HarmonyPatch(nameof(ManufactoryDescriber.GetInputs))]
    [HarmonyPostfix]
    public static IEnumerable<VisualElement> GetInputs(IEnumerable<VisualElement> values, RecipeSpec productionRecipe, ManufactoryDescriber __instance)
    {
        List<VisualElement> inputs = values.ToList();
        for (int i = 0; i < productionRecipe.Ingredients.Length; i++)
        {
            yield return inputs[i];
        }

        if (productionRecipe.ConsumesFuel)
        {
            float fuelPerCycle = 1f / (float)productionRecipe.CyclesFuelLasts;
            string formattedFuelPerCycle = fuelPerCycle <= 0.1f ? fuelPerCycle.ToString("0.##") : fuelPerCycle.ToString("0.#");
            DescribedGood describedFuel = __instance._goodDescriber.GetDescribedGood(productionRecipe.Fuel);
            string tooltip = ManufactoryDescriber.GetTooltip(describedFuel);
            yield return __instance.CreateElement(describedFuel, formattedFuelPerCycle, tooltip);
        }
    }
}
