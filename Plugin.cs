using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using Comfort.Common;
using EFT;
using EFT.Communications;

namespace NotificationFilter
{
    [BepInPlugin("com.maschine.NotificationFilter", "maschine-NotificationFilter", "2.0.0")]
    public class Plugin : BaseUnityPlugin
    {
        public static ManualLogSource LogSource;

        public static ConfigEntry<float> NotificationVolume;
        public static ConfigEntry<bool> HideXpNotifications;
        public static ConfigEntry<bool> HideSkillNotifications;
        public static ConfigEntry<bool> HideSkillProgressNotifications;
        public static ConfigEntry<ENotificationDurationType> NotificationDuration;
        public static bool IsInRaid()
        {
            if (!Singleton<AbstractGame>.Instantiated)
                return false;

            var type = Singleton<AbstractGame>.Instance.GameType;
            return type == EGameType.Offline || type == EGameType.Online;
        }

        private void Awake()
        {
            LogSource = Logger;

            NotificationVolume = Config.Bind(
                "Notifications",
                "Notification Volume",
                0f,
                new ConfigDescription(
                    "Sets the volume of notification popup sounds during raids (task complete/fail, subtask complete, skill level-up, etc.). 0 = fully muted, 1 = normal volume.",
                    new AcceptableValueRange<float>(0f, 1f)
                )
            );

            HideXpNotifications = Config.Bind(
                "Notifications",
                "Hide XP Notifications",
                false,
                "Completely hides XP gain notifications (looting, healing, etc.) during raids."
            );

            HideSkillNotifications = Config.Bind(
                "Notifications",
                "Hide Skill Level-Up Notifications",
                false,
                "Completely hides skill level-up popup notifications during raids."
            );

            HideSkillProgressNotifications = Config.Bind(
                "Notifications",
                "Hide Skill Progress Notifications",
                false,
                "Hides the 'Skill X increased by Y' popup that appears whenever a skill gains XP during a raid."
            );

            NotificationDuration = Config.Bind(
                "Notifications",
                "Notification Duration",
                ENotificationDurationType.Default,
                "Controls how long notification popups stay on screen. Default = normal, Long = 2x longer, Infinite = stays until clicked."
            );

            new SilenceRaidNotificationsPatch().Enable();
            new SilenceRaidSubtaskSoundPatch().Enable();
            new SilenceRaidExpiredQuestPatch().Enable();
            new HideXpNotificationsPatch().Enable();
            new HideSkillProgressNotificationsPatch().Enable();
            new NotificationDurationPatch().Enable();

            LogSource.LogInfo("NotificationFilter loaded!");
        }
    }
}
