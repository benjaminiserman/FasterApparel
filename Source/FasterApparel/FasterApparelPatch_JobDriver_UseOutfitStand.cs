namespace FasterApparel
{
    using System;
    using System.Reflection;
    using HarmonyLib;

    [HarmonyPatch]
    internal static class FasterApparelPatch_JobDriver_UseOutfitStand
    {
        private static readonly Type DriverType = AccessTools.TypeByName("RimWorld.JobDriver_UseOutfitStand");

        [HarmonyPrepare]
        private static bool Prepare() =>
            DriverType != null && AccessTools.Field(DriverType, "duration")?.FieldType == typeof(int) &&
            TargetMethod() != null;

        [HarmonyTargetMethod]
        private static MethodBase TargetMethod() => DriverType == null
            ? null
            : AccessTools.DeclaredMethod(DriverType, "Notify_Starting", Type.EmptyTypes);

        [HarmonyPostfix]
        private static void Postfix(ref int ___duration)
        {
            if (___duration > 0)
            {
                ___duration = Math.Max(1, (int)(___duration / FasterApparelMod.settings.fasterapparel_speedupFactor));
            }
        }
    }
}
