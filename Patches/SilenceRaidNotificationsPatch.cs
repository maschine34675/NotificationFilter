using EFT.Quests;
using EFT.UI;
using HarmonyLib;
using SPT.Reflection.Patching;
using System.Reflection;

namespace NotificationFilter
{
    internal class SilenceRaidNotificationsPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(NotifierView), nameof(NotifierView.smethod_0));
        }

        [PatchPrefix]
        static bool Prefix()
        {
            if (Plugin.SilenceNotificationSounds.Value && Plugin.IsInRaid())
                return false;

            return true;
        }
    }

    internal class SilenceRaidSubtaskSoundPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(GClass4005), nameof(GClass4005.TryNotifyConditionChanged));
        }

        [PatchPrefix]
        static bool Prefix(QuestClass quest)
        {
            if (!Plugin.SilenceNotificationSounds.Value || !Plugin.IsInRaid())
                return true;

            NotificationManagerClass.DisplayNotification(new GClass2555
            {
                Text = "Subtask completed:".Localized(null) + " " + quest.Template.Name
            });

            return false;
        }
    }

    internal class SilenceRaidExpiredQuestPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(GClass4005), nameof(GClass4005.TryNotifyConditionalStatusChanged));
        }

        [PatchPrefix]
        static bool Prefix(QuestClass quest)
        {
            if (!Plugin.SilenceNotificationSounds.Value || !Plugin.IsInRaid())
                return true;

            if (quest.QuestStatus != EQuestStatus.Expired)
                return true;

            NotificationManagerClass.DisplayNotification(new GClass2555
            {
                Text = string.Format("NotifierQuestFail".Localized(null), quest.Template.Name)
            });

            return false;
        }
    }
}
