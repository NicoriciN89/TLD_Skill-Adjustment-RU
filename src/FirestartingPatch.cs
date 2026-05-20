using Il2Cpp;
using HarmonyLib;
using System.Text;

namespace SkillAdjustment
{
    [HarmonyPatch(typeof(SkillsManager), nameof(SkillsManager.Awake))]
    internal class FirestartingAdjustment
    {
        public static void Postfix(SkillsManager __instance)
        {
            var settings = Settings.settings;
            var fs = __instance.m_Skill_Firestarting;

            fs.m_LevelWhereTinderNotRequired = settings.tinderLevelRequirement;

            fs.m_BaseSuccessChance[0]      = settings.fireBaseChance1;
            fs.m_DurationPercentIncrease[0]= settings.fireDurationBonus1;
            fs.m_StartPercentIncrease[0]   = settings.quickerFireStarting1;

            fs.m_BaseSuccessChance[1]      = settings.fireBaseChance2;
            fs.m_DurationPercentIncrease[1]= settings.fireDurationBonus2;
            fs.m_StartPercentIncrease[1]   = settings.quickerFireStarting2;

            fs.m_BaseSuccessChance[2]      = settings.fireBaseChance3;
            fs.m_DurationPercentIncrease[2]= settings.fireDurationBonus3;
            fs.m_StartPercentIncrease[2]   = settings.quickerFireStarting3;

            fs.m_BaseSuccessChance[3]      = settings.fireBaseChance4;
            fs.m_DurationPercentIncrease[3]= settings.fireDurationBonus4;
            fs.m_StartPercentIncrease[3]   = settings.quickerFireStarting4;

            fs.m_BaseSuccessChance[4]      = settings.fireBaseChance5;
            fs.m_DurationPercentIncrease[4]= settings.fireDurationBonus5;
            fs.m_StartPercentIncrease[4]   = settings.quickerFireStarting5;

            Skill firestarting = __instance.GetSkill(SkillType.Firestarting);
            if (firestarting != null)
            {
                firestarting.m_TierPoints[1] = settings.fireTier2;
                firestarting.m_TierPoints[2] = settings.fireTier3;
                firestarting.m_TierPoints[3] = settings.fireTier4;
                firestarting.m_TierPoints[4] = settings.fireTier5;
            }
        }
    }

    [HarmonyPatch(typeof(Skill_Firestarting), nameof(Skill_Firestarting.GetTierBenefits))]
    public static class FirestartingBenefits
    {
        static void Postfix(int index, ref string __result, Skill_Firestarting __instance)
        {
            if (index < 0 || index > 4)
                return;

            var s = Settings.settings;
            int[] baseChance    = { s.fireBaseChance1,      s.fireBaseChance2,      s.fireBaseChance3,      s.fireBaseChance4,      s.fireBaseChance5 };
            int[] durationBonus = { s.fireDurationBonus1,   s.fireDurationBonus2,   s.fireDurationBonus3,   s.fireDurationBonus4,   s.fireDurationBonus5 };
            int[] fasterStart   = { s.quickerFireStarting1, s.quickerFireStarting2, s.quickerFireStarting3, s.quickerFireStarting4, s.quickerFireStarting5 };

            var sb = new StringBuilder();

            bool ru = Il2Cpp.Localization.Language == "Russian";
            AppendBenefit(sb, baseChance[index],    ru ? "{0}% шанс успешного розжига" : "{0}% chance to start fires");
            AppendBenefit(sb, durationBonus[index], ru ? "Огонь горит на {0}% дольше" : "Fires last {0}% longer");
            AppendBenefit(sb, fasterStart[index],   ru ? "Розжиг на {0}% быстрее" : "Fires start {0}% faster");

            if (UnlocksTinder(index, s.tinderLevelRequirement))
                AppendRaw(sb, ru ? "Можно разводить огонь без трута" : "Can start fires without tinder");

            __result = sb.ToString();
        }

        private static void AppendBenefit(StringBuilder sb, int value, string format)
        {
            if (value <= 0) return;
            if (sb.Length > 0) sb.Append('\n');
            sb.AppendFormat(format, value);
        }

        private static void AppendRaw(StringBuilder sb, string text)
        {
            if (sb.Length > 0) sb.Append('\n');
            sb.Append(text);
        }

        private static bool UnlocksTinder(int tierIndex, int tinderLevelRequirement)
        {
            if (tinderLevelRequirement <= 0 || tinderLevelRequirement > 5)
                return false;
            return (tierIndex + 1) >= tinderLevelRequirement;
        }
    }
}
