using Comfort.Common;
using EFT;
using EFT.Communications;
using EFT.Quests;
using EFT.UI;
using HarmonyLib;
#if SPT50
using SPTushonka.Reflection.Patching;
#else
using SPT.Reflection.Patching;
#endif
using System.Reflection;
using UnityEngine;

namespace NotificationFilter
{
    internal class SilenceRaidNotificationsPatch : ModulePatch
    {
        private static AudioSource _scaledSource;

#if SPT50
        private static AudioSource SharedSource
        {
            get => Singleton<GUISounds>.Instance._uiAudioSource;
            set => Singleton<GUISounds>.Instance._uiAudioSource = value;
        }
#else
        private static readonly FieldInfo SharedSourceField =
            AccessTools.Field(typeof(GUISounds), "audioSource_0");

        private static AudioSource SharedSource
        {
            get => (AudioSource)SharedSourceField.GetValue(Singleton<GUISounds>.Instance);
            set => SharedSourceField.SetValue(Singleton<GUISounds>.Instance, value);
        }
#endif

        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(NotifierView), nameof(NotifierView.PlaySound));
        }

        [PatchPrefix]
        static bool Prefix(out AudioSource __state)
        {
            __state = null;

            if (!Plugin.IsInRaid())
                return true;

            float desired = Plugin.NotificationVolume.Value;
            if (desired >= 1f)
                return true;

            if (desired <= 0f)
                return false;

            if (!Singleton<GUISounds>.Instantiated)
                return true;

            var shared = SharedSource;
            if (shared == null)
                return true;
            if (_scaledSource == null)
            {
                _scaledSource = shared.gameObject.AddComponent<AudioSource>();
                _scaledSource.playOnAwake = false;
            }

            _scaledSource.outputAudioMixerGroup = shared.outputAudioMixerGroup;
            _scaledSource.volume = shared.volume * desired;

            __state = shared;
            SharedSource = _scaledSource;
            return true;
        }
        [PatchFinalizer]
        static void Finalizer(AudioSource __state)
        {
            if (__state != null && Singleton<GUISounds>.Instantiated)
                SharedSource = __state;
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
