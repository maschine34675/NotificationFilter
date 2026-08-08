using Comfort.Common;
using EFT;
using EFT.Communications;
using EFT.Quests;
using EFT.UI;
using HarmonyLib;
using SPT.Reflection.Patching;
using System.Reflection;
using UnityEngine;

namespace NotificationFilter
{
    internal class SilenceRaidNotificationsPatch : ModulePatch
    {
        private static readonly FieldInfo NotificationAudioSourceField =
            AccessTools.Field(typeof(GUISounds), "audioSource_0");

        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(NotifierView), nameof(NotifierView.PlaySound));
        }

        [PatchPrefix]
        static bool Prefix(out float __state)
        {
            __state = -1f;

            if (!Plugin.IsInRaid())
                return true;

            float desired = Plugin.NotificationVolume.Value;
            if (desired >= 1f)
                return true;

            if (desired <= 0f)
                return false;

            if (!Singleton<GUISounds>.Instantiated)
                return true;

            var audioSource = (AudioSource)NotificationAudioSourceField.GetValue(Singleton<GUISounds>.Instance);
            if (audioSource == null)
                return true;

            __state = audioSource.volume;
            audioSource.volume = desired;
            return true;
        }

        [PatchPostfix]
        static void Postfix(float __state)
        {
            if (__state < 0f || !Singleton<GUISounds>.Instantiated)
                return;

            var audioSource = (AudioSource)NotificationAudioSourceField.GetValue(Singleton<GUISounds>.Instance);
            if (audioSource != null)
                audioSource.volume = __state;
        }
    }
    internal class SilenceRaidSubtaskSoundPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(QuestControllerClient), nameof(QuestControllerClient.TryNotifyConditionChanged));
        }

        [PatchPrefix]
        static bool Prefix(Quest quest)
        {
            if (!Plugin.IsInRaid() || Plugin.NotificationVolume.Value >= 1f)
                return true;
            NotificationManager.DisplayNotification(new NotificationQuest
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
            return AccessTools.Method(typeof(QuestControllerClient), nameof(QuestControllerClient.TryNotifyConditionalStatusChanged));
        }

        [PatchPrefix]
        static bool Prefix(Quest quest)
        {
            if (!Plugin.IsInRaid() || Plugin.NotificationVolume.Value >= 1f)
                return true;

            if (quest.QuestStatus != EQuestStatus.Expired)
                return true;
            NotificationManager.DisplayNotification(new NotificationQuest
            {
                Text = string.Format("NotifierQuestFail".Localized(null), quest.Template.Name)
            });

            return false;
        }
    }
}
