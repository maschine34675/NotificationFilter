using EFT;
using HarmonyLib;
#if SPT50
using SPTushonka.Reflection.Patching;
#else
using SPT.Reflection.Patching;
#endif
using System.Reflection;

namespace NotificationFilter
{
    internal class HideSkillProgressNotificationsPatch : ModulePatch
    {
        internal static bool Suppressing = false;

        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(BaseSkill), nameof(BaseSkill.SetCurrent));
        }

        [PatchPrefix]
        static void Prefix()
        {
            if (Plugin.HideSkillProgressNotifications.Value && Plugin.IsInRaid())
                Suppressing = true;
        }

        [PatchPostfix]
        static void Postfix()
        {
            Suppressing = false;
        }
    }
}
