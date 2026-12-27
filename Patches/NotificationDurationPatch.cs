using EFT.Communications;
using EFT.UI;
using HarmonyLib;
#if SPT50
using SPTushonka.Reflection.Patching;
#else
using SPT.Reflection.Patching;
#endif
using System.Reflection;

namespace NotificationFilter
{
    internal class NotificationDurationPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(BaseNotificationView), nameof(BaseNotificationView.Init));
        }

        [PatchPrefix]
        static void Prefix(Notification notification)
        {
            var desired = (ENotificationDurationType)(int)Plugin.NotificationDuration.Value;
            if (notification.Duration == ENotificationDurationType.Infinite)
                return;

            if (desired != ENotificationDurationType.Default)
                notification.Duration = desired;
        }
    }
}
