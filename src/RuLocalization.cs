using Il2Cpp;
using HarmonyLib;
using System.Collections.Generic;

namespace SkillAdjustment
{
    /// <summary>
    /// Provides localised labels for every SA.* key used by Settings.cs.
    /// English text is returned for all non-Russian languages.
    /// Russian text is returned when Localization.Language == "Russian".
    ///
    /// Implementation note:
    ///   TLD's Il2Cpp.Localization class does NOT expose NGUI's classic
    ///   `language` / `dictionary` API. Its relevant public surface is:
    ///     static string Language { get; set; }
    ///     static string Get(string key)
    ///   We intercept Get() with a Harmony Postfix — no internal StringTable
    ///   knowledge required.
    /// </summary>
    [HarmonyPatch(typeof(Localization), nameof(Localization.Get))]
    internal static class LocalizationPatch
    {
        static void Postfix(string key, ref string __result)
        {
            if (key == null || !key.StartsWith("SA."))
                return;

            if (Localization.Language == "Russian")
            {
                if (s_ru.TryGetValue(key, out string ru))
                    __result = ru;
            }
            else
            {
                if (s_en.TryGetValue(key, out string en))
                    __result = en;
            }
        }

        // ── English labels (reproduce original mod text exactly) ─────────────

        private static readonly Dictionary<string, string> s_en = new()
        {
            // Sections
            ["SA.SEC_ARCHERY"]      = "Archery",
            ["SA.SEC_HARVEST"]      = "Carcass Harvesting",
            ["SA.SEC_COOKING"]      = "Cooking",
            ["SA.SEC_FIRESTARTING"] = "Firestarting",
            ["SA.SEC_GUNSMITHING"]  = "Gunsmithing",
            ["SA.SEC_ICEFISHING"]   = "Ice Fishing",
            ["SA.SEC_MENDING"]      = "Mending",
            ["SA.SEC_REVOLVER"]     = "Revolver",
            ["SA.SEC_RIFLE"]        = "Rifle",

            // Toggle
            ["SA.ARCHERY_TOGGLE"]   = "Archery Skills",
            ["SA.HARVEST_TOGGLE"]   = "Harvesting Skills",
            ["SA.COOKING_TOGGLE"]   = "Cooking Skills",
            ["SA.FIRE_TOGGLE"]      = "Firestarting Skills",
            ["SA.GUNSMITH_TOGGLE"]  = "Gunsmithing Skills",
            ["SA.FISH_TOGGLE"]      = "Ice Fishing Skills",
            ["SA.MEND_TOGGLE"]      = "Mending Skills",
            ["SA.REVOLVER_TOGGLE"]  = "Revolver Skills",
            ["SA.RIFLE_TOGGLE"]     = "Rifle Skills",

            // Shared: XP per tier
            ["SA.XP_LEVELUP"]           = "         - XP for level up",

            // Archery
            ["SA.ARCHERY_CROUCH_LEVEL"]  = "Fire Bow While Crouched",
            ["SA.ARCHERY_L1"]           = "Archery Level 1 ------------------------------",
            ["SA.ARCHERY_L2"]           = "Archery Level 2 ------------------------------",
            ["SA.ARCHERY_L3"]           = "Archery Level 3 ------------------------------",
            ["SA.ARCHERY_L4"]           = "Archery Level 4 ------------------------------",
            ["SA.ARCHERY_L5"]           = "Archery Level 5 ------------------------------",
            ["SA.BOW_SWAY"]             = "         - Bow Sway Reduction",
            ["SA.BOW_DAMAGE"]           = "         - Damage Increase",
            ["SA.BOW_CRITICAL"]         = "         - Critical Hit Chance",
            ["SA.BOW_BLEEDOUT"]         = "         - Bleed Out Time Reduction",
            ["SA.BOW_CONDITION_LOSS"]   = "         - Condition loss",

            // Carcass Harvesting
            ["SA.HARVEST_HOURS"]        = "         - Harvest hours",
            ["SA.HARVEST_L1"]           = "Carcass harvesting Level 1 ------------------------------",
            ["SA.HARVEST_L2"]           = "Carcass harvesting Level 2 ------------------------------",
            ["SA.HARVEST_L3"]           = "Carcass harvesting Level 3 ------------------------------",
            ["SA.HARVEST_L4"]           = "Carcass harvesting Level 4 ------------------------------",
            ["SA.HARVEST_L5"]           = "Carcass harvesting Level 5 ------------------------------",
            ["SA.HARVEST_FROZEN"]       = "         - Frozen carcass harvesting",
            ["SA.HARVEST_MEAT_TIME"]    = "         - Meat harvesting",
            ["SA.HARVEST_HIDE_GUT_TIME"]= "         - Hide & gut harvesting",

            // Cooking
            ["SA.COOKING_CAN_CALORIES"] = "Smashing open cans",
            ["SA.COOKING_PARASITES"]    = "Parasites & Posion",
            ["SA.COOKING_L1"]           = "Cooking Level 1 ------------------------------",
            ["SA.COOKING_L2"]           = "Cooking Level 2 ------------------------------",
            ["SA.COOKING_L3"]           = "Cooking Level 3 ------------------------------",
            ["SA.COOKING_L4"]           = "Cooking Level 4 ------------------------------",
            ["SA.COOKING_L5"]           = "Cooking Level 5 ------------------------------",
            ["SA.COOKING_CALORIE_BONUS"]= "         - Calorie bonus",
            ["SA.COOKING_TIME"]         = "         - Cooking time",
            ["SA.COOKING_READY_TIME"]   = "         - Ready times",

            // Firestarting
            ["SA.FIRE_TINDER_REQ"]      = "Tinder Requirement",
            ["SA.FIRE_L1"]              = "Fire Starting Level 1 ------------------------------",
            ["SA.FIRE_L2"]              = "Fire Starting Level 2 ------------------------------",
            ["SA.FIRE_L3"]              = "Fire Starting Level 3 ------------------------------",
            ["SA.FIRE_L4"]              = "Fire Starting Level 4 ------------------------------",
            ["SA.FIRE_L5"]              = "Fire Starting Level 5 ------------------------------",
            ["SA.FIRE_BASE_CHANCE"]     = "         - Bonus Fire Starting",
            ["SA.FIRE_DURATION"]        = "         - Longer Lasting Fires",
            ["SA.FIRE_SPEED"]           = "         - Quicker Fire Starting",

            // Gunsmithing
            ["SA.GUNSMITH_L1"]          = "Gunsmithing Level 1 ------------------------------",
            ["SA.GUNSMITH_L2"]          = "Gunsmithing Level 2 ------------------------------",
            ["SA.GUNSMITH_L3"]          = "Gunsmithing Level 3 ------------------------------",
            ["SA.GUNSMITH_L4"]          = "Gunsmithing Level 4 ------------------------------",
            ["SA.GUNSMITH_L5"]          = "Gunsmithing Level 5 ------------------------------",
            ["SA.GUNSMITH_AMMO_CRAFT"]  = "          Ammunition crafting",
            ["SA.GUNSMITH_AMMO_HARVEST"]= "          Ammunition harvesting",
            ["SA.GUNSMITH_REPAIR_CON"]  = "          Repair Condition",
            ["SA.GUNSMITH_REPAIR_CHANCE"]="          Repair success chance",

            // Ice Fishing
            ["SA.FISH_L1"]              = "Ice Fishing Level 1 ------------------------------",
            ["SA.FISH_L2"]              = "Ice Fishing Level 2 ------------------------------",
            ["SA.FISH_L3"]              = "Ice Fishing Level 3 ------------------------------",
            ["SA.FISH_L4"]              = "Ice Fishing Level 4 ------------------------------",
            ["SA.FISH_L5"]              = "Ice Fishing Level 5 ------------------------------",
            ["SA.FISH_WEIGHT"]          = "          Bonus fish weight",
            ["SA.FISH_TIME"]            = "          Fishing time",
            ["SA.FISH_LINE_BREAK"]      = "          Chance of line breaking",

            // Mending
            ["SA.MEND_L1"]              = "Mending Level 1 ------------------------------",
            ["SA.MEND_L2"]              = "Mending Level 2 ------------------------------",
            ["SA.MEND_L3"]              = "Mending Level 3 ------------------------------",
            ["SA.MEND_L4"]              = "Mending Level 4 ------------------------------",
            ["SA.MEND_L5"]              = "Mending Level 5 ------------------------------",
            ["SA.MEND_SUCCESS"]         = "         - Success chance",
            ["SA.MEND_BONUS_CON"]       = "         - Bonus Condition",
            ["SA.MEND_REPAIR_TIME"]     = "         - Reduce repair time",
            ["SA.MEND_SEWING_KIT"]      = "         - Sewing kit use",

            // Revolver
            ["SA.REVOLVER_L1"]          = "Revolver Level 1 ------------------------------",
            ["SA.REVOLVER_L2"]          = "Revolver Level 2 ------------------------------",
            ["SA.REVOLVER_L3"]          = "Revolver Level 3 ------------------------------",
            ["SA.REVOLVER_L4"]          = "Revolver Level 4 ------------------------------",
            ["SA.REVOLVER_L5"]          = "Revolver Level 5 ------------------------------",
            ["SA.REVOLVER_RECOIL"]      = "         - Recoil Compensation",
            ["SA.REVOLVER_STRUGGLE"]    = "         - Struggle bonus",

            // Rifle
            ["SA.RIFLE_L1"]             = "Rifle Level 1 ------------------------------",
            ["SA.RIFLE_L2"]             = "Rifle Level 2 ------------------------------",
            ["SA.RIFLE_L3"]             = "Rifle Level 3 ------------------------------",
            ["SA.RIFLE_L4"]             = "Rifle Level 4 ------------------------------",
            ["SA.RIFLE_L5"]             = "Rifle Level 5 ------------------------------",
            ["SA.RIFLE_CRITICAL"]       = "         - Critical Hit Bonus",
            ["SA.RIFLE_ACCURACY"]       = "         - Accuracy",
            ["SA.RIFLE_EFFECTIVE_RANGE"]= "         - Effective range",
            ["SA.RIFLE_STABILITY"]      = "         - Stability bonus",

            // Shared gun keys
            ["SA.GUN_DEGRADE_USE"]      = "         - Condition loss on use",
            ["SA.GUN_AIM_ASSIST"]       = "         - Aim Assist",
            ["SA.GUN_REPAIR_BONUS"]     = "         - Condition repair bonus",
            ["SA.GUN_DAMAGE"]           = "         - Damage bonus",
            ["SA.GUN_CRITICAL"]         = "         - Critical hit bonus",
        };

        // ── Russian labels ─────────────────────────────────────────────────────

        private static readonly Dictionary<string, string> s_ru = new()
        {
            // Sections
            ["SA.SEC_ARCHERY"]      = "Стрельба из лука",
            ["SA.SEC_HARVEST"]      = "Разделка туш",
            ["SA.SEC_COOKING"]      = "Приготовление пищи",
            ["SA.SEC_FIRESTARTING"] = "Разведение огня",
            ["SA.SEC_GUNSMITHING"]  = "Оружейное дело",
            ["SA.SEC_ICEFISHING"]   = "Подлёдная рыбалка",
            ["SA.SEC_MENDING"]      = "Починка одежды",
            ["SA.SEC_REVOLVER"]     = "Револьвер",
            ["SA.SEC_RIFLE"]        = "Винтовка",

            // Toggle
            ["SA.ARCHERY_TOGGLE"]   = "Настройки стрельбы из лука",
            ["SA.HARVEST_TOGGLE"]   = "Настройки разделки туш",
            ["SA.COOKING_TOGGLE"]   = "Настройки приготовления пищи",
            ["SA.FIRE_TOGGLE"]      = "Настройки разведения огня",
            ["SA.GUNSMITH_TOGGLE"]  = "Настройки оружейного дела",
            ["SA.FISH_TOGGLE"]      = "Настройки подлёдной рыбалки",
            ["SA.MEND_TOGGLE"]      = "Настройки починки одежды",
            ["SA.REVOLVER_TOGGLE"]  = "Настройки револьвера",
            ["SA.RIFLE_TOGGLE"]     = "Настройки винтовки",

            // Shared: XP per tier
            ["SA.XP_LEVELUP"]           = "         - Очки опыта до следующего уровня",

            // Archery
            ["SA.ARCHERY_CROUCH_LEVEL"]  = "Уровень для стрельбы на корточках",
            ["SA.ARCHERY_L1"]           = "Уровень 1 — стрельба из лука",
            ["SA.ARCHERY_L2"]           = "Уровень 2 — стрельба из лука",
            ["SA.ARCHERY_L3"]           = "Уровень 3 — стрельба из лука",
            ["SA.ARCHERY_L4"]           = "Уровень 4 — стрельба из лука",
            ["SA.ARCHERY_L5"]           = "Уровень 5 — стрельба из лука",
            ["SA.BOW_SWAY"]             = "         - Снижение раскачки лука",
            ["SA.BOW_DAMAGE"]           = "         - Урон стрелой",
            ["SA.BOW_CRITICAL"]         = "         - Шанс критического попадания",
            ["SA.BOW_BLEEDOUT"]         = "         - Сокращение времени кровопотери",
            ["SA.BOW_CONDITION_LOSS"]   = "         - Износ лука за выстрел",

            // Carcass Harvesting
            ["SA.HARVEST_HOURS"]        = "         - Часов разделки за очко навыка",
            ["SA.HARVEST_L1"]           = "Уровень 1 — разделка туш",
            ["SA.HARVEST_L2"]           = "Уровень 2 — разделка туш",
            ["SA.HARVEST_L3"]           = "Уровень 3 — разделка туш",
            ["SA.HARVEST_L4"]           = "Уровень 4 — разделка туш",
            ["SA.HARVEST_L5"]           = "Уровень 5 — разделка туш",
            ["SA.HARVEST_FROZEN"]       = "         - Макс. заморозка туши для разделки",
            ["SA.HARVEST_MEAT_TIME"]    = "         - Сокращение времени разделки мяса",
            ["SA.HARVEST_HIDE_GUT_TIME"]= "         - Сокращение времени разделки шкур/кишок",

            // Cooking
            ["SA.COOKING_CAN_CALORIES"] = "Вскрытие консервов (уровень)",
            ["SA.COOKING_PARASITES"]    = "Защита от паразитов/яда (уровень)",
            ["SA.COOKING_L1"]           = "Уровень 1 — готовка",
            ["SA.COOKING_L2"]           = "Уровень 2 — готовка",
            ["SA.COOKING_L3"]           = "Уровень 3 — готовка",
            ["SA.COOKING_L4"]           = "Уровень 4 — готовка",
            ["SA.COOKING_L5"]           = "Уровень 5 — готовка",
            ["SA.COOKING_CALORIE_BONUS"]= "         - Бонус калорий из еды",
            ["SA.COOKING_TIME"]         = "         - Сокращение времени готовки",
            ["SA.COOKING_READY_TIME"]   = "         - Корректировка времени готовности",

            // Firestarting
            ["SA.FIRE_TINDER_REQ"]      = "Требование трута (уровень)",
            ["SA.FIRE_L1"]              = "Уровень 1 — разведение огня",
            ["SA.FIRE_L2"]              = "Уровень 2 — разведение огня",
            ["SA.FIRE_L3"]              = "Уровень 3 — разведение огня",
            ["SA.FIRE_L4"]              = "Уровень 4 — разведение огня",
            ["SA.FIRE_L5"]              = "Уровень 5 — разведение огня",
            ["SA.FIRE_BASE_CHANCE"]     = "         - Базовый шанс розжига",
            ["SA.FIRE_DURATION"]        = "         - Увеличение продолжительности горения",
            ["SA.FIRE_SPEED"]           = "         - Ускорение розжига",

            // Gunsmithing
            ["SA.GUNSMITH_L1"]          = "Уровень 1 — оружейное дело",
            ["SA.GUNSMITH_L2"]          = "Уровень 2 — оружейное дело",
            ["SA.GUNSMITH_L3"]          = "Уровень 3 — оружейное дело",
            ["SA.GUNSMITH_L4"]          = "Уровень 4 — оружейное дело",
            ["SA.GUNSMITH_L5"]          = "Уровень 5 — оружейное дело",
            ["SA.GUNSMITH_AMMO_CRAFT"]  = "          Крафт патронов",
            ["SA.GUNSMITH_AMMO_HARVEST"]= "          Извлечение компонентов патронов",
            ["SA.GUNSMITH_REPAIR_CON"]  = "          Состояние после ремонта",
            ["SA.GUNSMITH_REPAIR_CHANCE"]="          Шанс успеха ремонта",

            // Ice Fishing
            ["SA.FISH_L1"]              = "Уровень 1 — подлёдная рыбалка",
            ["SA.FISH_L2"]              = "Уровень 2 — подлёдная рыбалка",
            ["SA.FISH_L3"]              = "Уровень 3 — подлёдная рыбалка",
            ["SA.FISH_L4"]              = "Уровень 4 — подлёдная рыбалка",
            ["SA.FISH_L5"]              = "Уровень 5 — подлёдная рыбалка",
            ["SA.FISH_WEIGHT"]          = "          Бонус к весу рыбы",
            ["SA.FISH_TIME"]            = "          Сокращение времени ловли",
            ["SA.FISH_LINE_BREAK"]      = "          Шанс обрыва лески",

            // Mending
            ["SA.MEND_L1"]              = "Уровень 1 — починка одежды",
            ["SA.MEND_L2"]              = "Уровень 2 — починка одежды",
            ["SA.MEND_L3"]              = "Уровень 3 — починка одежды",
            ["SA.MEND_L4"]              = "Уровень 4 — починка одежды",
            ["SA.MEND_L5"]              = "Уровень 5 — починка одежды",
            ["SA.MEND_SUCCESS"]         = "         - Шанс успешной починки",
            ["SA.MEND_BONUS_CON"]       = "         - Бонус состояния одежды",
            ["SA.MEND_REPAIR_TIME"]     = "         - Сокращение времени починки",
            ["SA.MEND_SEWING_KIT"]      = "         - Снижение износа швейного набора",

            // Revolver
            ["SA.REVOLVER_L1"]          = "Уровень 1 — револьвер",
            ["SA.REVOLVER_L2"]          = "Уровень 2 — револьвер",
            ["SA.REVOLVER_L3"]          = "Уровень 3 — револьвер",
            ["SA.REVOLVER_L4"]          = "Уровень 4 — револьвер",
            ["SA.REVOLVER_L5"]          = "Уровень 5 — револьвер",
            ["SA.REVOLVER_RECOIL"]      = "         - Компенсация отдачи",
            ["SA.REVOLVER_STRUGGLE"]    = "         - Эффективность в борьбе",

            // Rifle
            ["SA.RIFLE_L1"]             = "Уровень 1 — винтовка",
            ["SA.RIFLE_L2"]             = "Уровень 2 — винтовка",
            ["SA.RIFLE_L3"]             = "Уровень 3 — винтовка",
            ["SA.RIFLE_L4"]             = "Уровень 4 — винтовка",
            ["SA.RIFLE_L5"]             = "Уровень 5 — винтовка",
            ["SA.RIFLE_CRITICAL"]       = "         - Шанс критического попадания",
            ["SA.RIFLE_ACCURACY"]       = "         - Точность стрельбы",
            ["SA.RIFLE_EFFECTIVE_RANGE"]= "         - Эффективная дальность",
            ["SA.RIFLE_STABILITY"]      = "         - Стабилизация прицела",

            // Shared gun keys
            ["SA.GUN_DEGRADE_USE"]      = "         - Снижение износа за выстрел",
            ["SA.GUN_AIM_ASSIST"]       = "         - Помощь в прицеливании",
            ["SA.GUN_REPAIR_BONUS"]     = "         - Бонус состояния при ремонте",
            ["SA.GUN_DAMAGE"]           = "         - Бонус урона",
            ["SA.GUN_CRITICAL"]         = "         - Шанс крита",
        };
    }
}
