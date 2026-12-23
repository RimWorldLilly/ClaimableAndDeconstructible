using System.Reflection;
using HarmonyLib;
using RimWorld;
using Verse;

namespace Lilly.ClaimableAndDeconstructible
{
    internal static class ClaimableUtility
    {
        internal static bool IsClaimableBy(Building building, Faction faction)
        {
            if (building == null || faction == null || !building.def.Claimable)
                return false;

            if (building.Faction == faction)
                return false;

            for (int i = 0; i < building.AllComps.Count; i++)
            {
                if (building.AllComps[i].CompPreventClaimingBy(faction))
                    return false;
            }

            return true;
        }
    }

    [StaticConstructorOnStartup]
    internal static class Startup
    {
        static Startup()
        {
            new Harmony("Lilly.ClaimableAndDeconstructible")
                .PatchAll(Assembly.GetExecutingAssembly());

            if (ModUI.CurrentSettings != null && ModUI.CurrentSettings.onDebug)
                Log.Message("[Claimable And Deconstructible] Harmony patches registered.");
        }
    }

    [HarmonyPatch(typeof(Building), "ClaimableBy")]
    internal static class Building_ClaimableBy_Patch
    {
        private static bool Prefix(
            Building __instance,
            ref AcceptanceReport __result,
            Faction by)
        {
            Settings settings = ModUI.CurrentSettings;
            if (settings != null && (!settings.onPatch || !settings.enableClaiming))
                return true;

            __result = ClaimableUtility.IsClaimableBy(__instance, by);
            return false;
        }
    }

    [HarmonyPatch(typeof(Building), "DeconstructibleBy")]
    internal static class Building_DeconstructibleBy_Patch
    {
        private static bool Prefix(
            Building __instance,
            ref AcceptanceReport __result,
            Faction faction)
        {
            Settings settings = ModUI.CurrentSettings;
            if (settings != null && (!settings.onPatch || !settings.enableDeconstruction))
                return true;

            if (__instance == null)
            {
                __result = false;
                return false;
            }

            // Preserve vanilla component overrides, including components that
            // explicitly allow forced deconstruction even on otherwise ineligible defs.
            for (int i = 0; i < __instance.AllComps.Count; i++)
            {
                if (__instance.AllComps[i].CompForceDeconstructable())
                {
                    __result = true;
                    return false;
                }
            }

            if (__instance.def.building == null || !__instance.def.building.IsDeconstructible)
            {
                __result = false;
                return false;
            }

            if (DebugSettings.godMode ||
                __instance.Faction == faction ||
                __instance.def.building.alwaysDeconstructible)
            {
                __result = true;
                return false;
            }

            // When the claim feature is disabled, retain vanilla ClaimableBy
            // faction checks. Otherwise use the mod's relaxed enemy-base rule.
            __result = settings != null && settings.onPatch && settings.enableClaiming
                ? ClaimableUtility.IsClaimableBy(__instance, faction)
                : __instance.ClaimableBy(faction);
            return false;
        }
    }

    [HarmonyPatch(typeof(WorkGiver_Uninstall), "HasJobOnThing")]
    internal static class WorkGiver_Uninstall_Patch
    {
        private static bool Prefix(
            ref bool __result,
            Pawn pawn,
            Thing t,
            bool forced = false)
        {
            Settings settings = ModUI.CurrentSettings;
            if (settings != null &&
                (!settings.onPatch || !settings.enableUninstallProtection))
                return true;

            if (pawn == null || t == null || pawn.Faction == Faction.OfPlayer)
                return true;

            if (!t.def.Claimable)
            {
                __result = false;
                return false;
            }

            return true;
        }
    }
}
