using EFT.Communications;
using EFT.UI;
using HarmonyLib;
using SPT.Reflection.Patching;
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
        static void Prefix(NotificationAbstractClass notification)
        {
            var desired = Plugin.NotificationDuration.Value;

            if (notification.Duration == ENotificationDurationType.Infinite)
                return;

            if (desired != ENotificationDurationType.Default)
                notification.Duration = desired;
        }
    }
}
