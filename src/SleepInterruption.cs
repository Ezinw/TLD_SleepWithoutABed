using HarmonyLib;
using Il2Cpp;
//using MelonLoader;
using UnityEngine;

namespace SleepWithoutABed
{
    // Low health sleep interruption
    [HarmonyPatch(typeof(Rest), nameof(Rest.UpdateWhenSleeping))]
    public static class SWaB_SleepInterruption
    {
        private static float lastInterruptionTime = -1f; // Indicates no interruptions yet

        static void Postfix(Rest __instance)
        {
            if (__instance == null || !__instance.IsSleeping() || GameManager.GetPlayerManagerComponent().PlayerIsDead())
                return;

            bool applyInterruptToBeds = Settings.settings.applyInterruptToBeds;
            bool isTempBedroll = SWaB._tempBedroll != null;
            bool isRealBed = __instance.m_Bed != null && !isTempBedroll;

            if (isRealBed && !applyInterruptToBeds)
                return;

            var conditionComponent = GameManager.GetConditionComponent();
            var freezingComponent = GameManager.GetFreezingComponent();

            if (conditionComponent == null || freezingComponent == null)
                return;

            // Calculate effective max condition
            float effectiveMaxCondition = GetEffectiveMaxCondition.CalculateMaxCondition();
            float currentConditionPercentage = conditionComponent.m_CurrentHP / effectiveMaxCondition;
            float conditionThreshold = Settings.settings.sleepInterruptionThreshold;

            // Check if the player is freezing
            bool isFreezing = freezingComponent.IsFreezing();

            float currentTime = Time.realtimeSinceStartup;
            float interruptionCooldown = Settings.settings.interruptionCooldown;

            // Check if the interruption cooldown has expired
            if (lastInterruptionTime >= 0 && currentTime - lastInterruptionTime < interruptionCooldown)
                return;

            // Only interrupt sleep if the player's condition is below the threshold and the player is freezing.
            if (currentConditionPercentage < conditionThreshold && isFreezing)
            {
                lastInterruptionTime = currentTime; // Record interruption time

                //MelonLogger.Msg(ConsoleColor.Red, $"[SWaB] Interruption cooldown started <Sleep> | Duration: {interruptionCooldown}s");

                __instance.EndSleeping(true); // Interrupt sleep

                // Optional HUD message
                if (Settings.settings.hudMessage)
                {
                    HUDMessage.AddMessage(Localization.Get("You are about to fade into the long dark. Seek shelter and warmth!"), 5f, false, false);
                }

                // Fade in after interruption
                CameraFade.FadeIn(0.5f, 0f, null);
            }
        }
    }


    // Low health passing time interruption
    [HarmonyPatch(typeof(PassTime), nameof(PassTime.UpdatePassingTime))]
    public static class SWaB_PassTimeInterruption
    {
        private static float lastInterruptionTime = -1f; // Indicates no interruptions yet

        static void Postfix(PassTime __instance)
        {
            if (__instance == null || !__instance.IsPassingTime() || GameManager.GetPlayerManagerComponent().PlayerIsDead())
                return;

            bool applyInterruptToBeds = Settings.settings.applyInterruptToBeds;
            bool isTempBedroll = SWaB._tempBedroll != null;
            bool isRealBed = __instance.m_Bed != null && !isTempBedroll;

            if (isRealBed && !applyInterruptToBeds)
                return;

            var conditionComponent = GameManager.GetConditionComponent();
            var freezingComponent = GameManager.GetFreezingComponent();

            if (conditionComponent == null || freezingComponent == null)
                return;

            // Calculate effective max condition
            float effectiveMaxCondition = GetEffectiveMaxCondition.CalculateMaxCondition();
            float currentConditionPercentage = conditionComponent.m_CurrentHP / effectiveMaxCondition;
            float conditionThreshold = Settings.settings.sleepInterruptionThreshold;

            // Check if the player is freezing
            bool isFreezing = freezingComponent.IsFreezing();

            float currentTime = Time.realtimeSinceStartup;
            float interruptionCooldown = Settings.settings.interruptionCooldown;

            // Check if the interruption cooldown has expired
            if (lastInterruptionTime >= 0 && currentTime - lastInterruptionTime < interruptionCooldown)
                return;

            // Only interrupt passing time if the player's condition is below the threshold and the player is freezing.
            if (currentConditionPercentage < conditionThreshold && isFreezing)
            {
                lastInterruptionTime = currentTime; // Record interruption time

                //MelonLogger.Msg(ConsoleColor.Red, $"[SWaB] Interruption cooldown started <PassTime> | Duration: {interruptionCooldown}s");

                __instance.End(); // Interrupt passing time

                if (Settings.settings.hudMessage)
                {
                    HUDMessage.AddMessage(Localization.Get("You are about to fade into the long dark. Seek shelter and warmth!"), 5f, false, false);
                }
            }
        }
    }
}

