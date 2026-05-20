using HarmonyLib;
using Timberborn.ModManagerScene;

namespace AlternativeFuels {
  internal class AlternativeFuelsModStarter : IModStarter {

    public void StartMod(IModEnvironment modEnvironment) {
            var harmony = new Harmony("GhostMod.AlternativeFuels");
            harmony.PatchAll();
    }
  }
}
