using Il2Cpp;
using HarmonyLib;
using System.Text;

namespace SkillAdjustment
{
    [HarmonyPatch(typeof(SkillsManager), nameof(SkillsManager.Awake))]
    internal class ArcheryAdjustment
    {
        public static void Postfix(SkillsManager __instance)
        {
            var settings = Settings.settings;
            var archery = __instance.m_Skill_Archery;

            archery.m_LevelWhereCanFireFromCrouch = settings.CrouchLevel;

            archery.m_SwayReduction[0] = settings.bowSway1;
            archery.m_DamageIncrease[0] = settings.bowDamage1;
            archery.m_CriticalHitChanceIncrease[0] = settings.bowCritical1;
            archery.m_BleedOutTimeReduction[0] = settings.bowBleedOut1;
            archery.m_ConditionDegradeOnUseReduction[0] = settings.bowPerUseConditionLoss1;

            archery.m_SwayReduction[1] = settings.bowSway2;
            archery.m_DamageIncrease[1] = settings.bowDamage2;
            archery.m_CriticalHitChanceIncrease[1] = settings.bowCritical2;
            archery.m_BleedOutTimeReduction[1] = settings.bowBleedOut2;
            archery.m_ConditionDegradeOnUseReduction[1] = settings.bowPerUseConditionLoss2;

            archery.m_SwayReduction[2] = settings.bowSway3;
            archery.m_DamageIncrease[2] = settings.bowDamage3;
            archery.m_CriticalHitChanceIncrease[2] = settings.bowCritical3;
            archery.m_BleedOutTimeReduction[2] = settings.bowBleedOut3;
            archery.m_ConditionDegradeOnUseReduction[2] = settings.bowPerUseConditionLoss3;

            archery.m_SwayReduction[3] = settings.bowSway4;
            archery.m_DamageIncrease[3] = settings.bowDamage4;
            archery.m_CriticalHitChanceIncrease[3] = settings.bowCritical4;
            archery.m_BleedOutTimeReduction[3] = settings.bowBleedOut4;
            archery.m_ConditionDegradeOnUseReduction[3] = settings.bowPerUseConditionLoss4;

            archery.m_SwayReduction[4] = settings.bowSway5;
            archery.m_DamageIncrease[4] = settings.bowDamage5;
            archery.m_CriticalHitChanceIncrease[4] = settings.bowCritical5;
            archery.m_BleedOutTimeReduction[4] = settings.bowBleedOut5;
            archery.m_ConditionDegradeOnUseReduction[4] = settings.bowPerUseConditionLoss5;

            Skill archerySkill = __instance.GetSkill(SkillType.Archery);
            if (archerySkill != null)
            {
                archerySkill.m_TierPoints[1] = settings.archeryTier2;
                archerySkill.m_TierPoints[2] = settings.archeryTier3;
                archerySkill.m_TierPoints[3] = settings.archeryTier4;
                archerySkill.m_TierPoints[4] = settings.archeryTier5;
            }
        }
    }

    [HarmonyPatch(typeof(Skill_Archery), nameof(Skill_Archery.GetTierBenefits))]
    public static class ArcheryBenefits
    {
        static void Postfix(int index, ref string __result)
        {
            if (index < 0 || index >= 5)
                return;

            var s = Settings.settings;
            int[] sway      = { s.bowSway1,      s.bowSway2,      s.bowSway3,      s.bowSway4,      s.bowSway5 };
            int[] damage    = { s.bowDamage1,    s.bowDamage2,    s.bowDamage3,    s.bowDamage4,    s.bowDamage5 };
            int[] crit      = { s.bowCritical1,  s.bowCritical2,  s.bowCritical3,  s.bowCritical4,  s.bowCritical5 };
            int[] bleed     = { s.bowBleedOut1,  s.bowBleedOut2,  s.bowBleedOut3,  s.bowBleedOut4,  s.bowBleedOut5 };
            int[] condition = { s.bowPerUseConditionLoss1, s.bowPerUseConditionLoss2,
                                s.bowPerUseConditionLoss3, s.bowPerUseConditionLoss4, s.bowPerUseConditionLoss5 };

            var sb = new StringBuilder();
            if (index == 0 && !string.IsNullOrEmpty(__result))
                sb.Append(__result.TrimEnd());

            bool ru = Il2Cpp.Localization.Language == "Russian";
            AppendBenefit(sb, sway[index],      ru ? "Раскачка лука снижена на {0}%" : "Bow sway reduced by {0}%");
            AppendBenefit(sb, damage[index],    ru ? "Урон стрелы увеличен на {0}%" : "Arrow damage increased by {0}%");
            AppendBenefit(sb, crit[index],      ru ? "Шанс крит. попадания увеличен на {0}%" : "Critical hit chance increased by {0}%");
            AppendBenefit(sb, bleed[index],     ru ? "Время кровопотери сокращено на {0}%" : "Bleed out time reduced by {0}%");
            AppendBenefit(sb, condition[index], ru ? "Износ лука за выстрел снижен на {0}%" : "Per-use bow condition loss reduced by {0}%");

            if (ShouldShowCrouch(index, s.CrouchLevel))
                AppendRawLine(sb, ru ? "Можно стрелять из лука на корточках" : "Can fire bow when crouched");

            __result = sb.ToString();
        }

        private static void AppendBenefit(StringBuilder sb, int value, string format)
        {
            if (value <= 0) return;
            if (sb.Length > 0) sb.Append('\n');
            sb.AppendFormat(format, value);
        }

        private static void AppendRawLine(StringBuilder sb, string text)
        {
            if (sb.Length > 0) sb.Append('\n');
            sb.Append(text);
        }

        private static bool ShouldShowCrouch(int tierIndex, int crouchLevel)
        {
            if (crouchLevel <= 0 || crouchLevel > 4) return false;
            if (tierIndex > 3) return false;
            return tierIndex >= (crouchLevel - 1);
        }
    }
}
