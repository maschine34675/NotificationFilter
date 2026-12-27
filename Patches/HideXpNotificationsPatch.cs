using EFT.Communications;
using HarmonyLib;
#if SPT50
using SPTushonka.Reflection.Patching;
#else
using SPT.Reflection.Patching;
#endif
using System.Reflection;

namespace NotificationFilter
{
    internal class HideXpNotificationsPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(NotificationManager), nameof(NotificationManager.DisplayNotification));
        }

        [PatchPrefix]
        static bool Prefix(Notification notification)
        {
            bool inRaid = Plugin.IsInRaid();

            if (Plugin.HideXpNotifications.Value && inRaid && notification is StatisticNotification)
                return false;

            if (Plugin.HideSkillNotifications.Value && inRaid && notification is SkillLevelUpNotification)
                return false;

            if (Plugin.HideSkillProgressNotifications.Value && inRaid
                && HideSkillProgressNotificationsPatch.Suppressing && notification is CustomNotification)
                return false;

            return true;
        }
    }
}
