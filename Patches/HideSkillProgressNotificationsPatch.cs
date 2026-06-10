using HarmonyLib;
using SPT.Reflection.Patching;
using System.Reflection;

namespace NotificationFilter
{
    internal class HideSkillProgressNotificationsPatch : ModulePatch
    {
        internal static bool Suppressing = false;

        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(AbstractSkillClass), nameof(AbstractSkillClass.SetCurrent));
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
