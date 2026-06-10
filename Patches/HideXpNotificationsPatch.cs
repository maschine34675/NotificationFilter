using HarmonyLib;
using SPT.Reflection.Patching;
using System.Reflection;

namespace NotificationFilter
{
    internal class HideXpNotificationsPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(NotificationManagerClass), nameof(NotificationManagerClass.DisplayNotification));
        }

        [PatchPrefix]
        static bool Prefix(NotificationAbstractClass notification)
        {
            bool inRaid = Plugin.IsInRaid();

            if (Plugin.HideXpNotifications.Value && inRaid && notification is StatNotificationClass)
                return false;

            if (Plugin.HideSkillNotifications.Value && inRaid && notification is GClass2549)
                return false;

            if (Plugin.HideSkillProgressNotifications.Value && inRaid
                && HideSkillProgressNotificationsPatch.Suppressing && notification is GClass2551)
                return false;

            return true;
        }
    }
}
