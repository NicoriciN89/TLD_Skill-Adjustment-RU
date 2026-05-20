using ModSettings;
using System.Reflection;

namespace SkillAdjustment
{
    internal class Settings : JsonModSettings
    {
        // |-----------------------------------------  A R C H E R Y  ------------------------------------------------|

        [Section("SA.SEC_ARCHERY", Localize = true)]

        [Name("SA.ARCHERY_TOGGLE", Localize = true)]
        [Description("Show or hide Archery Skills.\n\nAll changes made in game require a game reload to take effect")]
        [Choice("+", "-")]
        public bool archery = false;

        [Name("SA.ARCHERY_CROUCH_LEVEL", Localize = true)]
        [Description("Skill level required to fire bow while crouched. (Game default = 5)")]
        [Slider(1, 5)]
        public int CrouchLevel = 5;

        [Name("SA.ARCHERY_L1", Localize = true)]
        [Description("Show or hide level 1 skills")]
        [Choice("+", "-")]
        public bool archery1 = false;

        [Name("SA.BOW_SWAY", Localize = true)]
        [Description("Reduce bow sway. (Game default = 0%)")]
        [Slider(0, 100)]
        public int bowSway1 = 0;

        [Name("SA.BOW_DAMAGE", Localize = true)]
        [Description("Adjust arrow damage. (Game default = 0%)")]
        [Slider(0, 200)]
        public int bowDamage1 = 0;

        [Name("SA.BOW_CRITICAL", Localize = true)]
        [Description("Adjust critical hit chance. (Game default = 0%)")]
        [Slider(0, 100)]
        public int bowCritical1 = 0;

        [Name("SA.BOW_BLEEDOUT", Localize = true)]
        [Description("Reduce the time it takes for animals to bleed out. (Game default = 0%)")]
        [Slider(0, 100)]
        public int bowBleedOut1 = 0;

        [Name("SA.BOW_CONDITION_LOSS", Localize = true)]
        [Description("Reduce the amount of condition your bow losses after each use. (Game default = 0%)")]
        [Slider(0, 100)]
        public int bowPerUseConditionLoss1 = 0;

        [Name("SA.ARCHERY_L2", Localize = true)]
        [Description("Show or hide level 2 skills")]
        [Choice("+", "-")]
        public bool archery2 = false;

        [Name("SA.XP_LEVELUP", Localize = true)]
        [Description("Set the number of skill points needed to level up to next tier. (Game default = 15)")]
        [Slider(15, 500)]
        public int archeryTier2 = 15;

        [Name("SA.BOW_SWAY", Localize = true)]
        [Description("Reduce bow sway. (Game default = 25%)")]
        [Slider(0, 100)]
        public int bowSway2 = 25;

        [Name("SA.BOW_DAMAGE", Localize = true)]
        [Description("Adjust arrow damage. (Game default = 10%)")]
        [Slider(0, 200)]
        public int bowDamage2 = 10;

        [Name("SA.BOW_CRITICAL", Localize = true)]
        [Description("Adjust critical hit chance. (Game default = 0%)")]
        [Slider(0, 100)]
        public int bowCritical2 = 0;

        [Name("SA.BOW_BLEEDOUT", Localize = true)]
        [Description("Reduce the time it takes for animals to bleed out. (Game default = 0%)")]
        [Slider(0, 100)]
        public int bowBleedOut2 = 0;

        [Name("SA.BOW_CONDITION_LOSS", Localize = true)]
        [Description("Reduce the amount of condition your bow losses after each use. (Game default = 0%)")]
        [Slider(0, 100)]
        public int bowPerUseConditionLoss2 = 0;

        [Name("SA.ARCHERY_L3", Localize = true)]
        [Description("Show or hide level 3 skills")]
        [Choice("+", "-")]
        public bool archery3 = false;

        [Name("SA.XP_LEVELUP", Localize = true)]
        [Description("Set the number of skill points needed to level up to next tier. (Game default = 40)")]
        [Slider(40, 500)]
        public int archeryTier3 = 40;

        [Name("SA.BOW_SWAY", Localize = true)]
        [Description("Reduce bow sway. (Game default = 50%)")]
        [Slider(0, 100)]
        public int bowSway3 = 50;

        [Name("SA.BOW_DAMAGE", Localize = true)]
        [Description("Adjust arrow damage. (Game default = 10%)")]
        [Slider(0, 200)]
        public int bowDamage3 = 10;

        [Name("SA.BOW_CRITICAL", Localize = true)]
        [Description("Adjust critical hit chance. (Game default = 15%)")]
        [Slider(0, 100)]
        public int bowCritical3 = 15;

        [Name("SA.BOW_BLEEDOUT", Localize = true)]
        [Description("Reduce the time it takes for animals to bleed out. (Game default = 0%)")]
        [Slider(0, 100)]
        public int bowBleedOut3 = 0;

        [Name("SA.BOW_CONDITION_LOSS", Localize = true)]
        [Description("Reduce the amount of condition your bow losses after each use. (Game default = 0%)")]
        [Slider(0, 100)]
        public int bowPerUseConditionLoss3 = 0;

        [Name("SA.ARCHERY_L4", Localize = true)]
        [Description("Show or hide level 4 skills")]
        [Choice("+", "-")]
        public bool archery4 = false;

        [Name("SA.XP_LEVELUP", Localize = true)]
        [Description("Set the number of skill points needed to level up to next tier. (Game default = 75)")]
        [Slider(75, 500)]
        public int archeryTier4 = 75;

        [Name("SA.BOW_SWAY", Localize = true)]
        [Description("Reduce bow sway. (Game default = 75%)")]
        [Slider(0, 100)]
        public int bowSway4 = 75;

        [Name("SA.BOW_DAMAGE", Localize = true)]
        [Description("Adjust arrow damage. (Game Default = 10%)")]
        [Slider(0, 200)]
        public int bowDamage4 = 10;

        [Name("SA.BOW_CRITICAL", Localize = true)]
        [Description("Adjust critical hit chance. (Game default = 25%)")]
        [Slider(0, 100)]
        public int bowCritical4 = 25;

        [Name("SA.BOW_BLEEDOUT", Localize = true)]
        [Description("Reduce the time it takes for animals to bleed out. (Game default = 25%)")]
        [Slider(0, 100)]
        public int bowBleedOut4 = 25;

        [Name("SA.BOW_CONDITION_LOSS", Localize = true)]
        [Description("Reduce the amount of condition your bow losses after each use. (Game default = 50%)")]
        [Slider(0, 100)]
        public int bowPerUseConditionLoss4 = 50;

        [Name("SA.ARCHERY_L5", Localize = true)]
        [Description("Show or hide level 5 skills")]
        [Choice("+", "-")]
        public bool archery5 = false;

        [Name("SA.XP_LEVELUP", Localize = true)]
        [Description("Set the number of skill points needed to level up to next tier. (Game default = 125)")]
        [Slider(125, 625)]
        public int archeryTier5 = 125;

        [Name("SA.BOW_SWAY", Localize = true)]
        [Description("Reduce bow sway. (Game default = 75%)")]
        [Slider(0, 100)]
        public int bowSway5 = 75;

        [Name("SA.BOW_DAMAGE", Localize = true)]
        [Description("Adjust arrow damage. (Game default = 25%)")]
        [Slider(0, 200)]
        public int bowDamage5 = 25;

        [Name("SA.BOW_CRITICAL", Localize = true)]
        [Description("Adjust critical hit chance. (Game default = 50%)")]
        [Slider(0, 100)]
        public int bowCritical5 = 50;

        [Name("SA.BOW_BLEEDOUT", Localize = true)]
        [Description("Reduce the time it takes for animals to bleed out. (Game default = 50%)")]
        [Slider(0, 100)]
        public int bowBleedOut5 = 50;

        [Name("SA.BOW_CONDITION_LOSS", Localize = true)]
        [Description("Reduce the amount of condition your bow losses after each use. (Game default = 50%)")]
        [Slider(0, 100)]
        public int bowPerUseConditionLoss5 = 50;


        // |-----------------------------------------  C A R C A S S   H A R V E S T I N G  ------------------------------------------------|

        [Section("SA.SEC_HARVEST", Localize = true)]

        [Name("SA.HARVEST_TOGGLE", Localize = true)]
        [Description("Show or hide harvesting Skills. \n\nAll changes made in game require a game reload to take effect")]
        [Choice("+", "-")]
        public bool harvest = false;

        [Name("SA.HARVEST_HOURS", Localize = true)]
        [Description("Set the hours spent harvesting needed to gain a skill point. (Game default = 1 hour)")]
        [Slider(0.25f, 12.00f, NumberFormat = "{0:#.00}")]
        public float harvestHoursForSkillPoint = 1.0f;

        [Name("SA.HARVEST_L1", Localize = true)]
        [Description("Show or hide level 1 skills")]
        [Choice("+", "-")]
        public bool harvest1 = false;

        [Name("SA.HARVEST_FROZEN", Localize = true)]
        [Description("Adjust how frozen a carcass can be to harvest with bare hands. (Game default = 50% frozen)")]
        [Slider(0, 100)]
        public int harvestFrozen1 = 50;

        [Name("SA.HARVEST_MEAT_TIME", Localize = true)]
        [Description("Reduce the time it takes to harvest meat. \n(Game default = 0%)")]
        [Slider(0, 99)]
        public int meatHarvestTime1 = 0;

        [Name("SA.HARVEST_HIDE_GUT_TIME", Localize = true)]
        [Description("Reduce the time it takes to harvest hides and guts. (Game default = 0%)")]
        [Slider(0, 99)]
        public int hideGutHarvestTime1 = 0;

        [Name("SA.HARVEST_L2", Localize = true)]
        [Description("Show or hide level 2 skills")]
        [Choice("+", "-")]
        public bool harvest2 = false;

        [Name("SA.XP_LEVELUP", Localize = true)]
        [Description("Set the number of skill points needed to level up to next tier. (Game default = 15)")]
        [Slider(15, 1250)]
        public int harvestTier2 = 15;

        [Name("SA.HARVEST_FROZEN", Localize = true)]
        [Description("How frozen a carcass can be to harvest with bare hands. (Game default = 50%)")]
        [Slider(0, 100)]
        public int harvestFrozen2 = 50;

        [Name("SA.HARVEST_MEAT_TIME", Localize = true)]
        [Description("Reduce the time it takes to harvest meat. \n(Game default = 10%)")]
        [Slider(0, 99)]
        public int meatHarvestTime2 = 10;

        [Name("SA.HARVEST_HIDE_GUT_TIME", Localize = true)]
        [Description("Reduce the time it takes to harvest hides and guts. (Game default = 0%)")]
        [Slider(0, 99)]
        public int hideGutHarvestTime2 = 0;

        [Name("SA.HARVEST_L3", Localize = true)]
        [Description("Show or hide level 3 skills")]
        [Choice("+", "-")]
        public bool harvest3 = false;

        [Name("SA.XP_LEVELUP", Localize = true)]
        [Description("Set the number of skill points needed to level up to next tier. (Game default = 30)")]
        [Slider(30, 1250)]
        public int harvestTier3 = 30;

        [Name("SA.HARVEST_FROZEN", Localize = true)]
        [Description("Adjust how frozen a carcass can be to harvest with bare hands. (Game default = 50%)")]
        [Slider(0, 100)]
        public int harvestFrozen3 = 50;

        [Name("SA.HARVEST_MEAT_TIME", Localize = true)]
        [Description("Reduce the time it takes to harvest meat. \n(Game default = 25%)")]
        [Slider(0, 99)]
        public int meatHarvestTime3 = 25;

        [Name("SA.HARVEST_HIDE_GUT_TIME", Localize = true)]
        [Description("Reduce the time it takes to harvest hides and guts. (Game default = 10%)")]
        [Slider(0, 99)]
        public int hideGutHarvestTime3 = 10;

        [Name("SA.HARVEST_L4", Localize = true)]
        [Description("Show or hide level 4 skills")]
        [Choice("+", "-")]
        public bool harvest4 = false;

        [Name("SA.XP_LEVELUP", Localize = true)]
        [Description("Set the number of skill points needed to level up to next tier. (Game default = 50)")]
        [Slider(50, 1250)]
        public int harvestTier4 = 50;

        [Name("SA.HARVEST_FROZEN", Localize = true)]
        [Description("Adjust how frozen a carcass can be to harvest with bare hands. (Game default = 75%)")]
        [Slider(0, 100)]
        public int harvestFrozen4 = 75;

        [Name("SA.HARVEST_MEAT_TIME", Localize = true)]
        [Description("Reduce the time it takes to harvest meat. \n(Game default = 30%)")]
        [Slider(0, 99)]
        public int meatHarvestTime4 = 30;

        [Name("SA.HARVEST_HIDE_GUT_TIME", Localize = true)]
        [Description("Reduce the time it takes to harvest hides and guts. (Game default = 20%)")]
        [Slider(0, 99)]
        public int hideGutHarvestTime4 = 20;

        [Name("SA.HARVEST_L5", Localize = true)]
        [Description("Show or hide level 5 skills")]
        [Choice("+", "-")]
        public bool harvest5 = false;

        [Name("SA.XP_LEVELUP", Localize = true)]
        [Description("Set the number of skill points needed to level up to next tier. (Game default = 100)")]
        [Slider(100, 1250)]
        public int harvestTier5 = 100;

        [Name("SA.HARVEST_FROZEN", Localize = true)]
        [Description("Adjust how frozen a carcass can be to harvest with bare hands. (Game default = 100%)")]
        [Slider(0, 100)]
        public int harvestFrozen5 = 100;

        [Name("SA.HARVEST_MEAT_TIME", Localize = true)]
        [Description("Reduce the time it takes to harvest meat. \n(Game default = 50%)")]
        [Slider(0, 99)]
        public int meatHarvestTime5 = 50;

        [Name("SA.HARVEST_HIDE_GUT_TIME", Localize = true)]
        [Description("Reduce the time it takes to harvest hides and guts. (Game default = 30%)")]
        [Slider(0, 99)]
        public int hideGutHarvestTime5 = 30;


        // |-----------------------------------------  C O O K I N G  ------------------------------------------------|

        [Section("SA.SEC_COOKING", Localize = true)]

        [Name("SA.COOKING_TOGGLE", Localize = true)]
        [Description("Show or hide cooking Skills.  \n\nAll changes made in game require a game reload to take effect")]
        [Choice("+", "-")]
        public bool cooking = false;

        [Name("SA.COOKING_CAN_CALORIES", Localize = true)]
        [Description("Skill level required to not lose calories when smashing open cans. (Game default = 3) \n(6 = Calories are always lost)")]
        [Slider(1, 6)]
        public int noCalorieLossLevel = 3;

        [Name("SA.COOKING_PARASITES", Localize = true)]
        [Description("Skill level required to not be affected by parasites and poison from cooked food. (Game default = 5) \n(6 = Always a chance for parasites and poison)")]
        [Slider(1, 6)]
        public int noPoisonLevel = 5;

        [Name("SA.COOKING_L1", Localize = true)]
        [Description("Show or hide level 1 skills")]
        [Choice("+", "-")]
        public bool cooking1 = false;

        [Name("SA.COOKING_CALORIE_BONUS", Localize = true)]
        [Description("Adjust the amount of additional calories gained from cooked food. (Game default = 0%)")]
        [Slider(0, 100)]
        public int calorieBonus1 = 0;

        [Name("SA.COOKING_TIME", Localize = true)]
        [Description("Reduce the time it takes to cook food. \n(Game default = 0%)")]
        [Slider(0, 99)]
        public int reduceCookingTime1 = 0;

        [Name("SA.COOKING_READY_TIME", Localize = true)]
        [Description("Adjust Ready times. (Game default = 0%)")]
        [Slider(0, 99)]
        public int readyTimeIncrease1 = 0;

        [Name("SA.COOKING_L2", Localize = true)]
        [Description("Show or hide level 2 skills")]
        [Choice("+", "-")]
        public bool cooking2 = false;

        [Name("SA.XP_LEVELUP", Localize = true)]
        [Description("Set the number of skill points needed to level up to next tier. (Game default = 25)")]
        [Slider(25, 1750)]
        public int cookingTier2 = 25;

        [Name("SA.COOKING_CALORIE_BONUS", Localize = true)]
        [Description("Adjust the amount of additional calories gained from cooked food. (Game default = 10%)")]
        [Slider(0, 100)]
        public int calorieBonus2 = 10;

        [Name("SA.COOKING_TIME", Localize = true)]
        [Description("Reduce the time it takes to cook food. \n(Game default = 0%)")]
        [Slider(0, 99)]
        public int reduceCookingTime2 = 0;

        [Name("SA.COOKING_READY_TIME", Localize = true)]
        [Description("Adjust Ready times. (Game default = 0%)")]
        [Slider(0, 99)]
        public int readyTimeIncrease2 = 0;

        [Name("SA.COOKING_L3", Localize = true)]
        [Description("Show or hide level 3 skills")]
        [Choice("+", "-")]
        public bool cooking3 = false;

        [Name("SA.XP_LEVELUP", Localize = true)]
        [Description("Set the number of skill points needed to level up to next tier. (Game default = 75)")]
        [Slider(75, 1750)]
        public int cookingTier3 = 75;

        [Name("SA.COOKING_CALORIE_BONUS", Localize = true)]
        [Description("Adjust the amount of additional calories gained from cooked food. (Game default = 15%)")]
        [Slider(0, 100)]
        public int calorieBonus3 = 15;

        [Name("SA.COOKING_TIME", Localize = true)]
        [Description("Reduce the time it takes to cook food. \n(Game default = 10%)")]
        [Slider(0, 99)]
        public int reduceCookingTime3 = 10;

        [Name("SA.COOKING_READY_TIME", Localize = true)]
        [Description("Adjust Ready times. (Game default = 0%)")]
        [Slider(0, 99)]
        public int readyTimeIncrease3 = 0;

        [Name("SA.COOKING_L4", Localize = true)]
        [Description("Show or hide level 4 skills")]
        [Choice("+", "-")]
        public bool cooking4 = false;

        [Name("SA.XP_LEVELUP", Localize = true)]
        [Description("Set the number of skill points needed to level up to next tier. (Game default = 150)")]
        [Slider(150, 1750)]
        public int cookingTier4 = 150;

        [Name("SA.COOKING_CALORIE_BONUS", Localize = true)]
        [Description("Adjust the amount of additional calories gained from cooked food. (Game default = 20%)")]
        [Slider(0, 100)]
        public int calorieBonus4 = 20;

        [Name("SA.COOKING_TIME", Localize = true)]
        [Description("Reduce the time it takes to cook food. \n(Game default = 20%)")]
        [Slider(0, 99)]
        public int reduceCookingTime4 = 20;

        [Name("SA.COOKING_READY_TIME", Localize = true)]
        [Description("Adjust Ready times. (Game default = 20%)")]
        [Slider(0, 99)]
        public int readyTimeIncrease4 = 20;

        [Name("SA.COOKING_L5", Localize = true)]
        [Description("Show or hide level 5 skills")]
        [Choice("+", "-")]
        public bool cooking5 = false;

        [Name("SA.XP_LEVELUP", Localize = true)]
        [Description("Set the number of skill points needed to level up to next tier. (Game default = 350)")]
        [Slider(350, 1750)]
        public int cookingTier5 = 350;

        [Name("SA.COOKING_CALORIE_BONUS", Localize = true)]
        [Description("Adjust the amount of additional calories gained from cooked food. (Game default = 25%)")]
        [Slider(0, 100)]
        public int calorieBonus5 = 25;

        [Name("SA.COOKING_TIME", Localize = true)]
        [Description("Reduce the time it takes to cook food. \n(Game default = 30%)")]
        [Slider(0, 99)]
        public int reduceCookingTime5 = 30;

        [Name("SA.COOKING_READY_TIME", Localize = true)]
        [Description("Adjust Ready times. (Game default = 20%)")]
        [Slider(0, 99)]
        public int readyTimeIncrease5 = 20;


        // |-----------------------------------------  F I R E S T A R T I N G  ------------------------------------------------|

        [Section("SA.SEC_FIRESTARTING", Localize = true)]

        [Name("SA.FIRE_TOGGLE", Localize = true)]
        [Description("Show or hide Firestarting Skills. \n\nAll changes made in game require a game reload to take effect")]
        [Choice("+", "-")]
        public bool fireStarting = false;

        [Name("SA.FIRE_TINDER_REQ", Localize = true)]
        [Description("Skill level required to start fires without tinder. (Game default = 3) (6 = Tinder is always required)")]
        [Slider(1, 6)]
        public int tinderLevelRequirement = 3;

        [Name("SA.FIRE_L1", Localize = true)]
        [Description("Show or hide level 1 skills")]
        [Choice("+", "-")]
        public bool fireStarting1 = false;

        [Name("SA.FIRE_BASE_CHANCE", Localize = true)]
        [Description("Adjust the bonus to fire starting chance. \n(Game default = 40%)")]
        [Slider(0, 100)]
        public int fireBaseChance1 = 40;

        [Name("SA.FIRE_DURATION", Localize = true)]
        [Description("Adjust the bonus to how much longer fires last. (Game default = 0%)")]
        [Slider(0, 200)]
        public int fireDurationBonus1 = 0;

        [Name("SA.FIRE_SPEED", Localize = true)]
        [Description("Adjust the bonus to how fast you start fires. \n(Game default = 0%)")]
        [Slider(0, 100)]
        public int quickerFireStarting1 = 0;

        [Name("SA.FIRE_L2", Localize = true)]
        [Description("Show or hide level 2 skills")]
        [Choice("+", "-")]
        public bool fireStarting2 = false;

        [Name("SA.XP_LEVELUP", Localize = true)]
        [Description("Set the number of skill points needed to level up to next tier. (Game default = 20)")]
        [Slider(20, 500)]
        public int fireTier2 = 20;

        [Name("SA.FIRE_BASE_CHANCE", Localize = true)]
        [Description("Adjust the bonus to fire starting chance. \n(Game default = 55%)")]
        [Slider(0, 100)]
        public int fireBaseChance2 = 55;

        [Name("SA.FIRE_DURATION", Localize = true)]
        [Description("Adjust the bonus to how much longer fires last. (Game default = 10%)")]
        [Slider(0, 200)]
        public int fireDurationBonus2 = 10;

        [Name("SA.FIRE_SPEED", Localize = true)]
        [Description("Adjust the bonus to how fast you start fires. \n(Game default = 0%)")]
        [Slider(0, 100)]
        public int quickerFireStarting2 = 0;

        [Name("SA.FIRE_L3", Localize = true)]
        [Description("Show or hide level 3 skills")]
        [Choice("+", "-")]
        public bool fireStarting3 = false;

        [Name("SA.XP_LEVELUP", Localize = true)]
        [Description("Set the number of skill points needed to level up to next tier. (Game default = 50)")]
        [Slider(50, 500)]
        public int fireTier3 = 50;

        [Name("SA.FIRE_BASE_CHANCE", Localize = true)]
        [Description("Adjust the bonus to fire starting chance. \n(Game default = 65%)")]
        [Slider(0, 100)]
        public int fireBaseChance3 = 65;

        [Name("SA.FIRE_DURATION", Localize = true)]
        [Description("Adjust the bonus to how much longer fires last. (Game default = 10%)")]
        [Slider(0, 200)]
        public int fireDurationBonus3 = 10;

        [Name("SA.FIRE_SPEED", Localize = true)]
        [Description("Adjust the bonus to how fast you start fires. \n(Game default = 0%)")]
        [Slider(0, 100)]
        public int quickerFireStarting3 = 0;

        [Name("SA.FIRE_L4", Localize = true)]
        [Description("Show or hide level 4 skills")]
        [Choice("+", "-")]
        public bool fireStarting4 = false;

        [Name("SA.XP_LEVELUP", Localize = true)]
        [Description("Set the number of skill points needed to level up to next tier. (Game default = 100)")]
        [Slider(100, 1000)]
        public int fireTier4 = 100;

        [Name("SA.FIRE_BASE_CHANCE", Localize = true)]
        [Description("Adjust the bonus to fire starting chance. \n(Game default = 75%)")]
        [Slider(0, 100)]
        public int fireBaseChance4 = 75;

        [Name("SA.FIRE_DURATION", Localize = true)]
        [Description("Adjust the bonus to how much longer fires last. (Game default = 25%)")]
        [Slider(0, 200)]
        public int fireDurationBonus4 = 25;

        [Name("SA.FIRE_SPEED", Localize = true)]
        [Description("Adjust the bonus to how fast you start fires. \n(Game default = 0%)")]
        [Slider(0, 100)]
        public int quickerFireStarting4 = 0;

        [Name("SA.FIRE_L5", Localize = true)]
        [Description("Show or hide level 5 skills")]
        [Choice("+", "-")]
        public bool fireStarting5 = false;

        [Name("SA.XP_LEVELUP", Localize = true)]
        [Description("Set the number of skill points needed to level up to next tier. (Game default = 200)")]
        [Slider(200, 1000)]
        public int fireTier5 = 200;

        [Name("SA.FIRE_BASE_CHANCE", Localize = true)]
        [Description("Adjust the bonus to fire starting chance. \n(Game default = 90%)")]
        [Slider(0, 100)]
        public int fireBaseChance5 = 90;

        [Name("SA.FIRE_DURATION", Localize = true)]
        [Description("Adjust the bonus to how much longer fires last. (Game default = 50%)")]
        [Slider(0, 200)]
        public int fireDurationBonus5 = 50;

        [Name("SA.FIRE_SPEED", Localize = true)]
        [Description("Adjust the bonus to how fast you start fires. \n(Game default = 50%)")]
        [Slider(0, 100)]
        public int quickerFireStarting5 = 50;


        // |-----------------------------------------  G U N S M I T H I N G  ------------------------------------------------|

        [Section("SA.SEC_GUNSMITHING", Localize = true)]

        [Name("SA.GUNSMITH_TOGGLE", Localize = true)]
        [Description("Show or hide Gunsmithing Skills. \n\nAll changes made in game require a game reload to take effect")]
        [Choice("+", "-")]
        public bool gunSmith = false;

        [Name("SA.GUNSMITH_L1", Localize = true)]
        [Description("Show or hide level 1 skills")]
        [Choice("+", "-")]
        public bool gunSmith1 = false;

        [Name("SA.GUNSMITH_AMMO_CRAFT", Localize = true)]
        [Description("Adjust the amount of condition your crafted ammunition will have. (Game default = 20%)")]
        [Slider(0, 100)]
        public int ammoCraft1 = 20;

        [Name("SA.GUNSMITH_AMMO_HARVEST", Localize = true)]
        [Description("Adjust the bonus chance to harvest ammunition components. (Game default = 50%)")]
        [Slider(0, 100)]
        public int ammoHarvest1 = 50;

        [Name("SA.GUNSMITH_REPAIR_CON", Localize = true)]
        [Description("Adjust the amount of condition your guns will gain when using a milling machine. (Game default = 40%)")]
        [Slider(0, 100)]
        public int repairCon1 = 40;

        [Name("SA.GUNSMITH_REPAIR_CHANCE", Localize = true)]
        [Description("Adjust the bonus chance of milling repair success. (Game default = 50%)")]
        [Slider(0, 100)]
        public int repairChance1 = 50;

        [Name("SA.GUNSMITH_L2", Localize = true)]
        [Description("Show or hide level 2 skills")]
        [Choice("+", "-")]
        public bool gunSmith2 = false;

        [Name("SA.XP_LEVELUP", Localize = true)]
        [Description("Set the number of skill points needed to level up to next tier. (Game default = 15)")]
        [Slider(15, 1250)]
        public int smithTier2 = 15;

        [Name("SA.GUNSMITH_AMMO_CRAFT", Localize = true)]
        [Description("Adjust the amount of condition your crafted ammunition will have. (Game default = 40%)")]
        [Slider(0, 100)]
        public int ammoCraft2 = 40;

        [Name("SA.GUNSMITH_AMMO_HARVEST", Localize = true)]
        [Description("Adjust the bonus chance to harvest ammunition components. (Game default = 60%)")]
        [Slider(0, 100)]
        public int ammoHarvest2 = 60;

        [Name("SA.GUNSMITH_REPAIR_CON", Localize = true)]
        [Description("Adjust the amount of condition your guns will gain when using a milling machine. (Game default = 60%)")]
        [Slider(0, 100)]
        public int repairCon2 = 60;

        [Name("SA.GUNSMITH_REPAIR_CHANCE", Localize = true)]
        [Description("Adjust the bonus chance of milling repair success. (Game default = 60%)")]
        [Slider(0, 100)]
        public int repairChance2 = 60;

        [Name("SA.GUNSMITH_L3", Localize = true)]
        [Description("Show or hide level 3 skills")]
        [Choice("+", "-")]
        public bool gunSmith3 = false;

        [Name("SA.XP_LEVELUP", Localize = true)]
        [Description("Set the number of skill points needed to level up to next tier. (Game default = 30)")]
        [Slider(30, 1250)]
        public int smithTier3 = 30;

        [Name("SA.GUNSMITH_AMMO_CRAFT", Localize = true)]
        [Description("Adjust the amount of condition your crafted ammunition will have. (Game default = 60%)")]
        [Slider(0, 100)]
        public int ammoCraft3 = 60;

        [Name("SA.GUNSMITH_AMMO_HARVEST", Localize = true)]
        [Description("Adjust the bonus chance to harvest ammunition components. (Game default = 70%)")]
        [Slider(0, 100)]
        public int ammoHarvest3 = 70;

        [Name("SA.GUNSMITH_REPAIR_CON", Localize = true)]
        [Description("Adjust the amount of condition your guns will gain when using a milling machine. (Game default = 80%)")]
        [Slider(0, 100)]
        public int repairCon3 = 80;

        [Name("SA.GUNSMITH_REPAIR_CHANCE", Localize = true)]
        [Description("Adjust the bonus chance of milling repair success. (Game default = 75%)")]
        [Slider(0, 100)]
        public int repairChance3 = 75;

        [Name("SA.GUNSMITH_L4", Localize = true)]
        [Description("Show or hide level 4 skills")]
        [Choice("+", "-")]
        public bool gunSmith4 = false;

        [Name("SA.XP_LEVELUP", Localize = true)]
        [Description("Set the number of skill points needed to level up to next tier. (Game default = 50)")]
        [Slider(50, 1250)]
        public int smithTier4 = 50;

        [Name("SA.GUNSMITH_AMMO_CRAFT", Localize = true)]
        [Description("Adjust the amount of condition your crafted ammunition will have. (Game default = 80%)")]
        [Slider(0, 100)]
        public int ammoCraft4 = 80;

        [Name("SA.GUNSMITH_AMMO_HARVEST", Localize = true)]
        [Description("Adjust the bonus chance to harvest ammunition components. (Game default = 80%)")]
        [Slider(0, 100)]
        public int ammoHarvest4 = 80;

        [Name("SA.GUNSMITH_REPAIR_CON", Localize = true)]
        [Description("Adjust the amount of condition your guns will gain when using a milling machine. (Game default = 90%)")]
        [Slider(0, 100)]
        public int repairCon4 = 90;

        [Name("SA.GUNSMITH_REPAIR_CHANCE", Localize = true)]
        [Description("Adjust the bonus chance of milling repair success. (Game default = 90%)")]
        [Slider(0, 100)]
        public int repairChance4 = 90;

        [Name("SA.GUNSMITH_L5", Localize = true)]
        [Description("Show or hide level 5 skills")]
        [Choice("+", "-")]
        public bool gunSmith5 = false;

        [Name("SA.XP_LEVELUP", Localize = true)]
        [Description("Set the number of skill points needed to level up to next tier. (Game default = 100)")]
        [Slider(100, 1250)]
        public int smithTier5 = 100;

        [Name("SA.GUNSMITH_AMMO_CRAFT", Localize = true)]
        [Description("Adjust the amount of condition your crafted ammunition will have. (Game default = 100%)")]
        [Slider(0, 100)]
        public int ammoCraft5 = 100;

        [Name("SA.GUNSMITH_AMMO_HARVEST", Localize = true)]
        [Description("Adjust the bonus chance to harvest ammunition components. (Game default = 100%)")]
        [Slider(0, 100)]
        public int ammoHarvest5 = 100;

        [Name("SA.GUNSMITH_REPAIR_CON", Localize = true)]
        [Description("Adjust the amount of condition your guns will gain when using a milling machine. (Game default = 100%)")]
        [Slider(0, 100)]
        public int repairCon5 = 100;

        [Name("SA.GUNSMITH_REPAIR_CHANCE", Localize = true)]
        [Description("Adjust the bonus chance of milling repair success. (Game default = 100%)")]
        [Slider(0, 100)]
        public int repairChance5 = 100;


        // |-----------------------------------------  I C E   F I S H I N G  ------------------------------------------------|

        [Section("SA.SEC_ICEFISHING", Localize = true)]

        [Name("SA.FISH_TOGGLE", Localize = true)]
        [Description("Show or hide Ice Fishing Skills. \n\nAll changes made in game require a game reload to take effect")]
        [Choice("+", "-")]
        public bool iceFishing = false;

        [Name("SA.FISH_L1", Localize = true)]
        [Description("Show or hide level 1 skills")]
        [Choice("+", "-")]
        public bool iceFishing1 = false;

        [Name("SA.FISH_WEIGHT", Localize = true)]
        [Description("Adjust the bonus weight of fish you catch. \n(Game default = 0%)")]
        [Slider(0, 200)]
        public int fishWeight1 = 0;

        [Name("SA.FISH_TIME", Localize = true)]
        [Description("Reduce the amount of time it takes to catch fish. (Game default = 0%)")]
        [Slider(0, 99)]
        public int fishingTime1 = 0;

        [Name("SA.FISH_LINE_BREAK", Localize = true)]
        [Description("Adjust the chance that your line will break while fishing. (Game default = 12%)")]
        [Slider(0, 100)]
        public int lineBreak1 = 12;

        [Name("SA.FISH_L2", Localize = true)]
        [Description("Show or hide level 2 skills")]
        [Choice("+", "-")]
        public bool iceFishing2 = false;

        [Name("SA.XP_LEVELUP", Localize = true)]
        [Description("Set the number of skill points needed to level up to next tier. (Game default = 10)")]
        [Slider(10, 500)]
        public int fishTier2 = 10;

        [Name("SA.FISH_WEIGHT", Localize = true)]
        [Description("Adjust the bonus weight of fish you catch. \n(Game default = 0%)")]
        [Slider(0, 200)]
        public int fishWeight2 = 0;

        [Name("SA.FISH_TIME", Localize = true)]
        [Description("Reduce the amount of time it takes to catch fish. (Game default = 5%)")]
        [Slider(0, 50)]
        public int fishingTime2 = 5;

        [Name("SA.FISH_LINE_BREAK", Localize = true)]
        [Description("Adjust the chance that your line will break while fishing. (Game default = 8%)")]
        [Slider(0, 100)]
        public int lineBreak2 = 8;

        [Name("SA.FISH_L3", Localize = true)]
        [Description("Show or hide level 3 skills")]
        [Choice("+", "-")]
        public bool iceFishing3 = false;

        [Name("SA.XP_LEVELUP", Localize = true)]
        [Description("Set the number of skill points needed to level up to next tier. (Game default = 50)")]
        [Slider(50, 500)]
        public int fishTier3 = 50;

        [Name("SA.FISH_WEIGHT", Localize = true)]
        [Description("Adjust the bonus weight of fish you catch. \n(Game default = 0%)")]
        [Slider(0, 200)]
        public int fishWeight3 = 0;

        [Name("SA.FISH_TIME", Localize = true)]
        [Description("Reduce the amount of time it takes to catch fish. (Game default = 10%)")]
        [Slider(0, 50)]
        public int fishingTime3 = 10;

        [Name("SA.FISH_LINE_BREAK", Localize = true)]
        [Description("Adjust the chance that your line will break while fishing. (Game default = 5%)")]
        [Slider(0, 100)]
        public int lineBreak3 = 5;

        [Name("SA.FISH_L4", Localize = true)]
        [Description("Show or hide level 4 skills")]
        [Choice("+", "-")]
        public bool iceFishing4 = false;

        [Name("SA.XP_LEVELUP", Localize = true)]
        [Description("Set the number of skill points needed to level up to next tier. (Game default = 150)")]
        [Slider(150, 750)]
        public int fishTier4 = 150;

        [Name("SA.FISH_WEIGHT", Localize = true)]
        [Description("Adjust the bonus weight of fish you catch. \n(Game default = 10%)")]
        [Slider(0, 200)]
        public int fishWeight4 = 10;

        [Name("SA.FISH_TIME", Localize = true)]
        [Description("Reduce the amount of time it takes to catch fish. (Game default = 20%)")]
        [Slider(0, 50)]
        public int fishingTime4 = 20;

        [Name("SA.FISH_LINE_BREAK", Localize = true)]
        [Description("Adjust the chance that your line will break while fishing. (Game default = 3%)")]
        [Slider(0, 100)]
        public int lineBreak4 = 3;

        [Name("SA.FISH_L5", Localize = true)]
        [Description("Show or hide level 5 skills")]
        [Choice("+", "-")]
        public bool iceFishing5 = false;

        [Name("SA.XP_LEVELUP", Localize = true)]
        [Description("Set the number of skill points needed to level up to next tier. (Game default = 250)")]
        [Slider(250, 1250)]
        public int fishTier5 = 250;

        [Name("SA.FISH_WEIGHT", Localize = true)]
        [Description("Adjust the bonus weight of fish you catch. \n(Game default = 25%)")]
        [Slider(0, 200)]
        public int fishWeight5 = 25;

        [Name("SA.FISH_TIME", Localize = true)]
        [Description("Reduce the amount of time it takes to catch fish. (Game default = 30%)")]
        [Slider(0, 50)]
        public int fishingTime5 = 30;

        [Name("SA.FISH_LINE_BREAK", Localize = true)]
        [Description("Adjust the chance that your line will break while fishing. (Game default = 1%)")]
        [Slider(0, 100)]
        public int lineBreak5 = 1;


        // |-----------------------------------------  M E N D I N G  ------------------------------------------------|

        [Section("SA.SEC_MENDING", Localize = true)]

        [Name("SA.MEND_TOGGLE", Localize = true)]
        [Description("Show or hide Mending Skills. \n\nAll changes made in game require a game reload to take effect")]
        [Choice("+", "-")]
        public bool mending = false;

        [Name("SA.MEND_L1", Localize = true)]
        [Description("Show or hide level 1 skills")]
        [Choice("+", "-")]
        public bool mending1 = false;

        [Name("SA.MEND_SUCCESS", Localize = true)]
        [Description("Adjust the chance of success to repair clothing. (Game default = 50%)")]
        [Slider(0, 100)]
        public int mendingSuccessChance1 = 50;

        [Name("SA.MEND_BONUS_CON", Localize = true)]
        [Description("Adjust the bonus to extra condition gained to repaired clothing. (Game default = 0%)")]
        [Slider(0, 200)]
        public int mendingConditionBonus1 = 0;

        [Name("SA.MEND_REPAIR_TIME", Localize = true)]
        [Description("Reduce the amount of time it takes to repair clothing. (Game default = 0%)")]
        [Slider(0, 99)]
        public int mendingRepairTimeReduced1 = 0;

        [Name("SA.MEND_SEWING_KIT", Localize = true)]
        [Description("Reduce the amount of condition sewing kits lose after each use. (Game default = 0%)")]
        [Slider(0, 100)]
        public int SewingKitDegradeDecrease1 = 0;

        [Name("SA.MEND_L2", Localize = true)]
        [Description("Show or hide level 2 skills")]
        [Choice("+", "-")]
        public bool mending2 = false;

        [Name("SA.XP_LEVELUP", Localize = true)]
        [Description("Set the number of skill points needed to level up to next tier. (Game default = 25)")]
        [Slider(15, 1750)]
        public int mendTier2 = 25;

        [Name("SA.MEND_SUCCESS", Localize = true)]
        [Description("Adjust the chance of success to repair clothing. (Game default = 65%)")]
        [Slider(0, 100)]
        public int mendingSuccessChance2 = 65;

        [Name("SA.MEND_BONUS_CON", Localize = true)]
        [Description("Adjust the bonus to extra condition gained to repaired clothing. (Game default = 0%)")]
        [Slider(0, 200)]
        public int mendingConditionBonus2 = 0;

        [Name("SA.MEND_REPAIR_TIME", Localize = true)]
        [Description("Reduce the amount of time it takes to repair clothing. (Game default = 10%)")]
        [Slider(0, 99)]
        public int mendingRepairTimeReduced2 = 10;

        [Name("SA.MEND_SEWING_KIT", Localize = true)]
        [Description("Reduce the amount of condition sewing kits lose after each use. (Game default = 0%)")]
        [Slider(0, 100)]
        public int SewingKitDegradeDecrease2 = 0;

        [Name("SA.MEND_L3", Localize = true)]
        [Description("Show or hide level 3 skills")]
        [Choice("+", "-")]
        public bool mending3 = false;

        [Name("SA.XP_LEVELUP", Localize = true)]
        [Description("Set the number of skill points needed to level up to next tier. (Game default = 75)")]
        [Slider(15, 1750)]
        public int mendTier3 = 75;

        [Name("SA.MEND_SUCCESS", Localize = true)]
        [Description("Adjust the chance of success to repair clothing. (Game default = 75%)")]
        [Slider(0, 100)]
        public int mendingSuccessChance3 = 75;

        [Name("SA.MEND_BONUS_CON", Localize = true)]
        [Description("Adjust the bonus to extra condition gained to repaired clothing. (Game default = 10%)")]
        [Slider(0, 200)]
        public int mendingConditionBonus3 = 10;

        [Name("SA.MEND_REPAIR_TIME", Localize = true)]
        [Description("Reduce the amount of time it takes to repair clothing. (Game default = 15%)")]
        [Slider(0, 99)]
        public int mendingRepairTimeReduced3 = 15;

        [Name("SA.MEND_SEWING_KIT", Localize = true)]
        [Description("Reduce the amount of condition sewing kits lose after each use. (Game default = 10%)")]
        [Slider(0, 100)]
        public int SewingKitDegradeDecrease3 = 10;

        [Name("SA.MEND_L4", Localize = true)]
        [Description("Show or hide level 4 skills")]
        [Choice("+", "-")]
        public bool mending4 = false;

        [Name("SA.XP_LEVELUP", Localize = true)]
        [Description("Set the number of skill points needed to level up to next tier. (Game default = 150)")]
        [Slider(150, 1750)]
        public int mendTier4 = 150;

        [Name("SA.MEND_SUCCESS", Localize = true)]
        [Description("Adjust the chance of success to repair clothing. (Game default = 85%)")]
        [Slider(0, 100)]
        public int mendingSuccessChance4 = 85;

        [Name("SA.MEND_BONUS_CON", Localize = true)]
        [Description("Adjust the bonus to extra condition gained to repaired clothing. (Game default = 15%)")]
        [Slider(0, 200)]
        public int mendingConditionBonus4 = 15;

        [Name("SA.MEND_REPAIR_TIME", Localize = true)]
        [Description("Reduce the amount of time it takes to repair clothing. (Game default = 25%)")]
        [Slider(0, 99)]
        public int mendingRepairTimeReduced4 = 25;

        [Name("SA.MEND_SEWING_KIT", Localize = true)]
        [Description("Reduce the amount of condition sewing kits lose after each use. (Game default = 25%)")]
        [Slider(0, 100)]
        public int SewingKitDegradeDecrease4 = 25;

        [Name("SA.MEND_L5", Localize = true)]
        [Description("Show or hide level 5 skills")]
        [Choice("+", "-")]
        public bool mending5 = false;

        [Name("SA.XP_LEVELUP", Localize = true)]
        [Description("Set the number of skill points needed to level up to next tier. (Game default = 350)")]
        [Slider(350, 1750)]
        public int mendTier5 = 350;

        [Name("SA.MEND_SUCCESS", Localize = true)]
        [Description("Adjust the chance of success to repair clothing. (Game default = 100%)")]
        [Slider(0, 100)]
        public int mendingSuccessChance5 = 100;

        [Name("SA.MEND_BONUS_CON", Localize = true)]
        [Description("Adjust the bonus to extra condition gained to repaired clothing. (Game default = 25%)")]
        [Slider(0, 200)]
        public int mendingConditionBonus5 = 25;

        [Name("SA.MEND_REPAIR_TIME", Localize = true)]
        [Description("Reduce the amount of time it takes to repair clothing. (Game default = 40%)")]
        [Slider(0, 99)]
        public int mendingRepairTimeReduced5 = 40;

        [Name("SA.MEND_SEWING_KIT", Localize = true)]
        [Description("Reduce the amount of condition sewing kits lose after each use. (Game default = 35%)")]
        [Slider(0, 100)]
        public int SewingKitDegradeDecrease5 = 35;


        // |-----------------------------------------  R E V O L V E R  ------------------------------------------------|

        [Section("SA.SEC_REVOLVER", Localize = true)]

        [Name("SA.REVOLVER_TOGGLE", Localize = true)]
        [Description("Show or hide Revolver Skills. \n\nAll changes made in game require a game reload to take effect")]
        [Choice("+", "-")]
        public bool revolver = false;

        [Name("SA.REVOLVER_L1", Localize = true)]
        [Description("Show or hide level 1 skills")]
        [Choice("+", "-")]
        public bool revolver1 = false;

        [Name("SA.GUN_DEGRADE_USE", Localize = true)]
        [Description("Reduce the amount of condition revolvers lose after each use. (Game default = 0%)")]
        [Slider(0, 100)]
        public int revolverDegradeOnUse1 = 0;

        [Name("SA.GUN_AIM_ASSIST", Localize = true)]
        [Description("Set aim assist angle degrees. (Game default = 0)")]
        [Slider(0, 100)]
        public int revolverAim1 = 0;

        [Name("SA.REVOLVER_RECOIL", Localize = true)]
        [Description("Adjust recoil compensation. (Game default = 0%)")]
        [Slider(0, 100)]
        public int revolverRecoil1 = 0;

        [Name("SA.REVOLVER_STRUGGLE", Localize = true)]
        [Description("Adjust how effective a revolver is during a struggle. (Game default = 0%)")]
        [Slider(0, 200)]
        public int revolverStruggleBonus1 = 0;

        [Name("SA.GUN_REPAIR_BONUS", Localize = true)]
        [Description("Adjust the bonus to extra condition recieved from repairing. (Game default = 0)")]
        [Slider(0, 100)]
        public int revolverRepairBonus1 = 0;

        [Name("SA.GUN_DAMAGE", Localize = true)]
        [Description("Adjust damage bonus. (Game default = 0%)")]
        [Slider(0, 200)]
        public int revolverDamage1 = 0;

        [Name("SA.GUN_CRITICAL", Localize = true)]
        [Description("Adjust critical hit chance. (Game default = 0%)")]
        [Slider(0, 100)]
        public int revolverCritical1 = 0;

        [Name("SA.REVOLVER_L2", Localize = true)]
        [Description("Show or hide level 2 skills")]
        [Choice("+", "-")]
        public bool revolver2 = false;

        [Name("SA.XP_LEVELUP", Localize = true)]
        [Description("Set the number of skill points needed to level up to next tier. (Game default = 10)")]
        [Slider(10, 500)]
        public int revolverTier2 = 10;

        [Name("SA.GUN_DEGRADE_USE", Localize = true)]
        [Description("Reduce the amount of condition revolvers lose after each use. (Game default = 0%)")]
        [Slider(0, 100)]
        public int revolverDegradeOnUse2 = 0;

        [Name("SA.GUN_AIM_ASSIST", Localize = true)]
        [Description("Set aim assist angle degrees. (Game default = 0)")]
        [Slider(0, 100)]
        public int revolverAim2 = 0;

        [Name("SA.REVOLVER_RECOIL", Localize = true)]
        [Description("Increase recoil compensation. (Game default = 25%)")]
        [Slider(0, 100)]
        public int revolverRecoil2 = 25;

        [Name("SA.REVOLVER_STRUGGLE", Localize = true)]
        [Description("Adjust how effective a revolver is during a struggle. (Game default = 0%)")]
        [Slider(0, 200)]
        public int revolverStruggleBonus2 = 0;

        [Name("SA.GUN_REPAIR_BONUS", Localize = true)]
        [Description("Adjust the bonus to extra condition recieved from repairing. (Game default = +2)")]
        [Slider(0, 100)]
        public int revolverRepairBonus2 = 2;

        [Name("SA.GUN_DAMAGE", Localize = true)]
        [Description("Adjust damage bonus. (Game default = 0%)")]
        [Slider(0, 200)]
        public int revolverDamage2 = 0;

        [Name("SA.GUN_CRITICAL", Localize = true)]
        [Description("Adjust critical hit chance. (Game default = 0%)")]
        [Slider(0, 100)]
        public int revolverCritical2 = 0;

        [Name("SA.REVOLVER_L3", Localize = true)]
        [Description("Show or hide level 3 skills")]
        [Choice("+", "-")]
        public bool revolver3 = false;

        [Name("SA.XP_LEVELUP", Localize = true)]
        [Description("Set the number of skill points needed to level up to next tier. (Game default = 25)")]
        [Slider(25, 500)]
        public int revolverTier3 = 25;

        [Name("SA.GUN_DEGRADE_USE", Localize = true)]
        [Description("Reduce the amount of condition revolvers lose after each use. (Game default = 0%)")]
        [Slider(0, 100)]
        public int revolverDegradeOnUse3 = 0;

        [Name("SA.GUN_AIM_ASSIST", Localize = true)]
        [Description("Set aim assist angle degrees. (Game default = 0)")]
        [Slider(0, 100)]
        public int revolverAim3 = 0;

        [Name("SA.REVOLVER_RECOIL", Localize = true)]
        [Description("Increase recoil compensation. (Game default = 35%)")]
        [Slider(0, 100)]
        public int revolverRecoil3 = 35;

        [Name("SA.REVOLVER_STRUGGLE", Localize = true)]
        [Description("Adjust how effective a revolver is during a struggle. (Game default = 10%)")]
        [Slider(0, 200)]
        public int revolverStruggleBonus3 = 10;

        [Name("SA.GUN_REPAIR_BONUS", Localize = true)]
        [Description("Adjust the bonus to extra condition recieved from repairing. (Game default = +3)")]
        [Slider(0, 100)]
        public int revolverRepairBonus3 = 3;

        [Name("SA.GUN_DAMAGE", Localize = true)]
        [Description("Adjust damage bonus. (Game default = 0%)")]
        [Slider(0, 200)]
        public int revolverDamage3 = 0;

        [Name("SA.GUN_CRITICAL", Localize = true)]
        [Description("Adjust critical hit chance. (Game default = 0%)")]
        [Slider(0, 100)]
        public int revolverCritical3 = 0;

        [Name("SA.REVOLVER_L4", Localize = true)]
        [Description("Show or hide level 4 skills")]
        [Choice("+", "-")]
        public bool revolver4 = false;

        [Name("SA.XP_LEVELUP", Localize = true)]
        [Description("Set the number of skill points needed to level up to next tier. (Game default = 50)")]
        [Slider(50, 500)]
        public int revolverTier4 = 50;

        [Name("SA.GUN_DEGRADE_USE", Localize = true)]
        [Description("Reduce the amount of condition revolvers lose after each use. (Game default = 0%)")]
        [Slider(0, 100)]
        public int revolverDegradeOnUse4 = 0;

        [Name("SA.GUN_AIM_ASSIST", Localize = true)]
        [Description("Set aim assist angle degrees. (Game default = 25)")]
        [Slider(0, 100)]
        public int revolverAim4 = 25;

        [Name("SA.REVOLVER_RECOIL", Localize = true)]
        [Description("Increase recoil compensation. (Game default = 50%)")]
        [Slider(0, 100)]
        public int revolverRecoil4 = 50;

        [Name("SA.REVOLVER_STRUGGLE", Localize = true)]
        [Description("Adjust how effective a revolver is during a struggle. (Game default = 20%)")]
        [Slider(0, 200)]
        public int revolverStruggleBonus4 = 20;

        [Name("SA.GUN_REPAIR_BONUS", Localize = true)]
        [Description("Adjust the bonus to extra condition recieved from repairing. (Game default = +4)")]
        [Slider(0, 100)]
        public int revolverRepairBonus4 = 4;

        [Name("SA.GUN_DAMAGE", Localize = true)]
        [Description("Adjust damage bonus. (Game default = 0%)")]
        [Slider(0, 200)]
        public int revolverDamage4 = 0;

        [Name("SA.GUN_CRITICAL", Localize = true)]
        [Description("Adjust critical hit chance. (Game default = 0%)")]
        [Slider(0, 100)]
        public int revolverCritical4 = 0;

        [Name("SA.REVOLVER_L5", Localize = true)]
        [Description("Show or hide level 5 skills")]
        [Choice("+", "-")]
        public bool revolver5 = false;

        [Name("SA.XP_LEVELUP", Localize = true)]
        [Description("Set the number of skill points needed to level up to next tier. (Game default = 100)")]
        [Slider(100, 500)]
        public int revolverTier5 = 100;

        [Name("SA.GUN_DEGRADE_USE", Localize = true)]
        [Description("Reduce the amount of condition revolvers lose after each use. (Game default = 50%)")]
        [Slider(0, 100)]
        public int revolverDegradeOnUse5 = 50;

        [Name("SA.GUN_AIM_ASSIST", Localize = true)]
        [Description("Set aim assist angle degrees. (Game default = 50)")]
        [Slider(0, 100)]
        public int revolverAim5 = 50;

        [Name("SA.REVOLVER_RECOIL", Localize = true)]
        [Description("Increase recoil compensation. (Game default = 70%)")]
        [Slider(0, 100)]
        public int revolverRecoil5 = 70;

        [Name("SA.REVOLVER_STRUGGLE", Localize = true)]
        [Description("Adjust how effective a revolver is during a struggle. (Game default = 30%)")]
        [Slider(0, 200)]
        public int revolverStruggleBonus5 = 30;

        [Name("SA.GUN_REPAIR_BONUS", Localize = true)]
        [Description("Adjust the bonus to extra condition recieved from repairing. (Game default = +5)")]
        [Slider(0, 100)]
        public int revolverRepairBonus5 = 5;

        [Name("SA.GUN_DAMAGE", Localize = true)]
        [Description("Adjust damage bonus. (Game default = 0%)")]
        [Slider(0, 200)]
        public int revolverDamage5 = 0;

        [Name("SA.GUN_CRITICAL", Localize = true)]
        [Description("Adjust critical hit chance. (Game default = 0%)")]
        [Slider(0, 100)]
        public int revolverCritical5 = 0;


        // |-----------------------------------------  R I F L E  ------------------------------------------------|

        [Section("SA.SEC_RIFLE", Localize = true)]

        [Name("SA.RIFLE_TOGGLE", Localize = true)]
        [Description("Show or hide Rifle Skills. \n\nAll changes made in game require a game reload to take effect")]
        [Choice("+", "-")]
        public bool rifle = false;

        [Name("SA.RIFLE_L1", Localize = true)]
        [Description("Show or hide level 1 skills")]
        [Choice("+", "-")]
        public bool rifle1 = false;

        [Name("SA.RIFLE_CRITICAL", Localize = true)]
        [Description("Adjust critical Hit chance. \n(Game default = 0%)")]
        [Slider(0, 100)]
        public int rifleCritical1 = 0;

        [Name("SA.GUN_REPAIR_BONUS", Localize = true)]
        [Description("Adjust the amount of extra condition a rifle will recieve from repairing. (Game default = 0%)")]
        [Slider(0, 100)]
        public int rifleRepairBonus1 = 0;

        [Name("SA.RIFLE_ACCURACY", Localize = true)]
        [Description("Adjust the bonus to accuracy with rifles. \n(Game default = 0%)")]
        [Slider(0, 100)]
        public int rifleAccuracyRange1 = 0;

        [Name("SA.GUN_DAMAGE", Localize = true)]
        [Description("Adjust damage bonus. (Game default = 0%)")]
        [Slider(0, 200)]
        public int rifleDamage1 = 0;

        [Name("SA.GUN_DEGRADE_USE", Localize = true)]
        [Description("Reduce the amount of condition rifles lose after each use. (Game default = 0%)")]
        [Slider(0, 100)]
        public int rifleLessDegradeOnUse1 = 0;

        [Name("SA.GUN_AIM_ASSIST", Localize = true)]
        [Description("Adjust the bonus to aim assist. (Game default = 0.0)")]
        [Slider(0.00f, 1.00f, NumberFormat = "{0:#.00}")]
        public float rifleAimAssist1 = 0.00f;

        [Name("SA.RIFLE_EFFECTIVE_RANGE", Localize = true)]
        [Description("Adjust the effective range of rifles. \n(Game default = 75)")]
        [Slider(75, 350)]
        public int rifleEffectiveRange1 = 75;

        [Name("SA.RIFLE_STABILITY", Localize = true)]
        [Description("Adjust the bonus to stability. (Game default = 0)")]
        [Slider(0, 100)]
        public int rifleStabilityBonus1 = 0;

        [Name("SA.RIFLE_L2", Localize = true)]
        [Description("Show or hide level 2 skills")]
        [Choice("+", "-")]
        public bool rifle2 = false;

        [Name("SA.XP_LEVELUP", Localize = true)]
        [Description("Set the number of skill points needed to level up to next tier. (Game default = 10)")]
        [Slider(10, 500)]
        public int rifleTier2 = 10;

        [Name("SA.RIFLE_CRITICAL", Localize = true)]
        [Description("Adjust critical Hit chance. \n(Game default = 10%)")]
        [Slider(0, 100)]
        public int rifleCritical2 = 10;

        [Name("SA.GUN_REPAIR_BONUS", Localize = true)]
        [Description("Adjust the amount of extra condition a rifle will recieve from repairing. (Game default = 2%)")]
        [Slider(0, 100)]
        public int rifleRepairBonus2 = 2;

        [Name("SA.RIFLE_ACCURACY", Localize = true)]
        [Description("Adjust the bonus to accuracy with rifles. \n(Game default = 0%)")]
        [Slider(0, 100)]
        public int rifleAccuracyRange2 = 0;

        [Name("SA.GUN_DAMAGE", Localize = true)]
        [Description("Adjust damage bonus. (Game default = 0%)")]
        [Slider(0, 200)]
        public int rifleDamage2 = 0;

        [Name("SA.GUN_DEGRADE_USE", Localize = true)]
        [Description("Reduce the amount of condition rifles lose after each use. (Game default = 0%)")]
        [Slider(0, 100)]
        public int rifleLessDegradeOnUse2 = 0;

        [Name("SA.GUN_AIM_ASSIST", Localize = true)]
        [Description("Adjust the bonus to aim assist. (Game default = 0.2)")]
        [Slider(0.00f, 1.00f, NumberFormat = "{0:#.00}")]
        public float rifleAimAssist2 = 0.20f;

        [Name("SA.RIFLE_EFFECTIVE_RANGE", Localize = true)]
        [Description("Adjust the effective range of rifles. \n(Game default = 90)")]
        [Slider(0, 350)]
        public int rifleEffectiveRange2 = 90;

        [Name("SA.RIFLE_STABILITY", Localize = true)]
        [Description("Adjust the bonus to stability. (Game default = 10)")]
        [Slider(0, 100)]
        public int rifleStabilityBonus2 = 10;

        [Name("SA.RIFLE_L3", Localize = true)]
        [Description("Show or hide level 3 skills")]
        [Choice("+", "-")]
        public bool rifle3 = false;

        [Name("SA.XP_LEVELUP", Localize = true)]
        [Description("Set the number of skill points needed to level up to next tier. (Game default = 25)")]
        [Slider(25, 500)]
        public int rifleTier3 = 25;

        [Name("SA.RIFLE_CRITICAL", Localize = true)]
        [Description("Adjust critical Hit chance. \n(Game default = 15%)")]
        [Slider(0, 100)]
        public int rifleCritical3 = 15;

        [Name("SA.GUN_REPAIR_BONUS", Localize = true)]
        [Description("Adjust the amount of extra condition a rifle will recieve from repairing. (Game default = 2%)")]
        [Slider(0, 100)]
        public int rifleRepairBonus3 = 2;

        [Name("SA.RIFLE_ACCURACY", Localize = true)]
        [Description("Adjust the bonus to accuracy with rifles. \n(Game default = 20%)")]
        [Slider(0, 100)]
        public int rifleAccuracyRange3 = 20;

        [Name("SA.GUN_DAMAGE", Localize = true)]
        [Description("Adjust damage bonus. (Game default = 0%)")]
        [Slider(0, 200)]
        public int rifleDamage3 = 0;

        [Name("SA.GUN_DEGRADE_USE", Localize = true)]
        [Description("Reduce the amount of condition rifles lose after each use. (Game default = 0%)")]
        [Slider(0, 100)]
        public int rifleLessDegradeOnUse3 = 0;

        [Name("SA.GUN_AIM_ASSIST", Localize = true)]
        [Description("Adjust the bonus to aim assist. (Game default = 0.35)")]
        [Slider(0.00f, 1.00f, NumberFormat = "{0:#.00}")]
        public float rifleAimAssist3 = 0.35f;

        [Name("SA.RIFLE_EFFECTIVE_RANGE", Localize = true)]
        [Description("Adjust the effective range of rifles. \n(Game default = 110)")]
        [Slider(0, 350)]
        public int rifleEffectiveRange3 = 110;

        [Name("SA.RIFLE_STABILITY", Localize = true)]
        [Description("Adjust the bonus to stability. (Game default = 20)")]
        [Slider(0, 100)]
        public int rifleStabilityBonus3 = 20;

        [Name("SA.RIFLE_L4", Localize = true)]
        [Description("Show or hide level 4 skills")]
        [Choice("+", "-")]
        public bool rifle4 = false;

        [Name("SA.XP_LEVELUP", Localize = true)]
        [Description("Set the number of skill points needed to level up to next tier. (Game default = 50)")]
        [Slider(50, 500)]
        public int rifleTier4 = 50;

        [Name("SA.RIFLE_CRITICAL", Localize = true)]
        [Description("Adjust critical Hit chance. \n(Game default = 20%)")]
        [Slider(0, 100)]
        public int rifleCritical4 = 20;

        [Name("SA.GUN_REPAIR_BONUS", Localize = true)]
        [Description("Adjust the amount of extra condition a rifle will recieve from repairing. (Game default = 2%)")]
        [Slider(0, 100)]
        public int rifleRepairBonus4 = 2;

        [Name("SA.RIFLE_ACCURACY", Localize = true)]
        [Description("Adjust the bonus to accuracy with rifles. \n(Game default = 30%)")]
        [Slider(0, 100)]
        public int rifleAccuracyRange4 = 30;

        [Name("SA.GUN_DAMAGE", Localize = true)]
        [Description("Adjust damage bonus. (Game default = 10%)")]
        [Slider(0, 200)]
        public int rifleDamage4 = 10;

        [Name("SA.GUN_DEGRADE_USE", Localize = true)]
        [Description("Reduce the amount of condition rifles lose after each use. (Game default = 0%)")]
        [Slider(0, 100)]
        public int rifleLessDegradeOnUse4 = 0;

        [Name("SA.GUN_AIM_ASSIST", Localize = true)]
        [Description("Adjust the bonus to aim assist. (Game default = 0.5)")]
        [Slider(0.00f, 1.00f, NumberFormat = "{0:#.00}")]
        public float rifleAimAssist4 = 0.50f;

        [Name("SA.RIFLE_EFFECTIVE_RANGE", Localize = true)]
        [Description("Adjust the effective range of rifles. \n(Game default = 150)")]
        [Slider(0, 350)]
        public int rifleEffectiveRange4 = 150;

        [Name("SA.RIFLE_STABILITY", Localize = true)]
        [Description("Adjust the bonus to stability. (Game default = 30)")]
        [Slider(0, 100)]
        public int rifleStabilityBonus4 = 30;

        [Name("SA.RIFLE_L5", Localize = true)]
        [Description("Show or hide level 5 skills")]
        [Choice("+", "-")]
        public bool rifle5 = false;

        [Name("SA.XP_LEVELUP", Localize = true)]
        [Description("Set the number of skill points needed to level up to next tier. (Game default = 100)")]
        [Slider(100, 500)]
        public int rifleTier5 = 100;

        [Name("SA.RIFLE_CRITICAL", Localize = true)]
        [Description("Adjust critical Hit chance. \n(Game default = 30%)")]
        [Slider(0, 100)]
        public int rifleCritical5 = 30;

        [Name("SA.GUN_REPAIR_BONUS", Localize = true)]
        [Description("Adjust the amount of extra condition a rifle will recieve from repairing. (Game default = 5%)")]
        [Slider(0, 100)]
        public int rifleRepairBonus5 = 5;

        [Name("SA.RIFLE_ACCURACY", Localize = true)]
        [Description("Adjust the bonus to accuracy with rifles. \n(Game default = 30%)")]
        [Slider(0, 100)]
        public int rifleAccuracyRange5 = 30;

        [Name("SA.GUN_DAMAGE", Localize = true)]
        [Description("Adjust damage bonus. (Game default = 20%)")]
        [Slider(0, 200)]
        public int rifleDamage5 = 20;

        [Name("SA.GUN_DEGRADE_USE", Localize = true)]
        [Description("Reduce the amount of condition rifles lose after each use. (Game default = 50%)")]
        [Slider(0, 100)]
        public int rifleLessDegradeOnUse5 = 50;

        [Name("SA.GUN_AIM_ASSIST", Localize = true)]
        [Description("Adjust the bonus to aim assist. (Game default = 0.6)")]
        [Slider(0.00f, 1.00f, NumberFormat = "{0:#.00}")]
        public float rifleAimAssist5 = 0.60f;

        [Name("SA.RIFLE_EFFECTIVE_RANGE", Localize = true)]
        [Description("Adjust the effective range of rifles. \n(Game default = 250)")]
        [Slider(0, 350)]
        public int rifleEffectiveRange5 = 250;

        [Name("SA.RIFLE_STABILITY", Localize = true)]
        [Description("Adjust the bonus to stability. (Game default = 50)")]
        [Slider(0, 100)]
        public int rifleStabilityBonus5 = 50;


        // hidden
        [Section("")]

        [Name("")]
        [Description("")]
        [Choice("+", "-")]
        private bool smithTierX = false;

        [Name("         - ")]
        [Description("Not adjustable!")]
        [Slider(-1, 0)]
        public readonly int smithTier1 = 0;


        protected override void OnChange(FieldInfo field, object oldValue, object newValue)
        {
            if (field.Name == nameof(archery)   ||
                field.Name == nameof(archery1)  ||
                field.Name == nameof(archery2)  ||
                field.Name == nameof(archery3)  ||
                field.Name == nameof(archery4)  ||
                field.Name == nameof(archery5)  ||
                field.Name == nameof(harvest)   ||
                field.Name == nameof(harvest1)  ||
                field.Name == nameof(harvest2)  ||
                field.Name == nameof(harvest3)  ||
                field.Name == nameof(harvest4)  ||
                field.Name == nameof(harvest5)  ||
                field.Name == nameof(cooking)   ||
                field.Name == nameof(cooking1)  ||
                field.Name == nameof(cooking2)  ||
                field.Name == nameof(cooking3)  ||
                field.Name == nameof(cooking4)  ||
                field.Name == nameof(cooking5)  ||
                field.Name == nameof(fireStarting)  ||
                field.Name == nameof(fireStarting1) ||
                field.Name == nameof(fireStarting2) ||
                field.Name == nameof(fireStarting3) ||
                field.Name == nameof(fireStarting4) ||
                field.Name == nameof(fireStarting5) ||
                field.Name == nameof(gunSmith)  ||
                field.Name == nameof(gunSmith1) ||
                field.Name == nameof(gunSmith2) ||
                field.Name == nameof(gunSmith3) ||
                field.Name == nameof(gunSmith4) ||
                field.Name == nameof(gunSmith5) ||
                field.Name == nameof(iceFishing)  ||
                field.Name == nameof(iceFishing1) ||
                field.Name == nameof(iceFishing2) ||
                field.Name == nameof(iceFishing3) ||
                field.Name == nameof(iceFishing4) ||
                field.Name == nameof(iceFishing5) ||
                field.Name == nameof(mending)  ||
                field.Name == nameof(mending1) ||
                field.Name == nameof(mending2) ||
                field.Name == nameof(mending3) ||
                field.Name == nameof(mending4) ||
                field.Name == nameof(mending5) ||
                field.Name == nameof(revolver)  ||
                field.Name == nameof(revolver1) ||
                field.Name == nameof(revolver2) ||
                field.Name == nameof(revolver3) ||
                field.Name == nameof(revolver4) ||
                field.Name == nameof(revolver5) ||
                field.Name == nameof(rifle)  ||
                field.Name == nameof(rifle1) ||
                field.Name == nameof(rifle2) ||
                field.Name == nameof(rifle3) ||
                field.Name == nameof(rifle4) ||
                field.Name == nameof(rifle5))
            {
                RefreshFields();
            }
        }

        internal void RefreshFields()
        {
            // ARCHERY
            SetFieldVisible(nameof(CrouchLevel), archery);

            SetFieldVisible(nameof(archery1), archery);
            SetFieldVisible(nameof(bowSway1), archery1 && archery);
            SetFieldVisible(nameof(bowDamage1), archery1 && archery);
            SetFieldVisible(nameof(bowCritical1), archery1 && archery);
            SetFieldVisible(nameof(bowBleedOut1), archery1 && archery);
            SetFieldVisible(nameof(bowPerUseConditionLoss1), archery1 && archery);

            SetFieldVisible(nameof(archery2), archery);
            SetFieldVisible(nameof(bowSway2), archery2 && archery);
            SetFieldVisible(nameof(bowDamage2), archery2 && archery);
            SetFieldVisible(nameof(bowCritical2), archery2 && archery);
            SetFieldVisible(nameof(bowBleedOut2), archery2 && archery);
            SetFieldVisible(nameof(bowPerUseConditionLoss2), archery2 && archery);
            SetFieldVisible(nameof(archeryTier2), archery2 && archery);

            SetFieldVisible(nameof(archery3), archery);
            SetFieldVisible(nameof(bowSway3), archery3 && archery);
            SetFieldVisible(nameof(bowDamage3), archery3 && archery);
            SetFieldVisible(nameof(bowCritical3), archery3 && archery);
            SetFieldVisible(nameof(bowBleedOut3), archery3 && archery);
            SetFieldVisible(nameof(bowPerUseConditionLoss3), archery3 && archery);
            SetFieldVisible(nameof(archeryTier3), archery3 && archery);

            SetFieldVisible(nameof(archery4), archery);
            SetFieldVisible(nameof(bowSway4), archery4 && archery);
            SetFieldVisible(nameof(bowDamage4), archery4 && archery);
            SetFieldVisible(nameof(bowCritical4), archery4 && archery);
            SetFieldVisible(nameof(bowBleedOut4), archery4 && archery);
            SetFieldVisible(nameof(bowPerUseConditionLoss4), archery4 && archery);
            SetFieldVisible(nameof(archeryTier4), archery4 && archery);

            SetFieldVisible(nameof(archery5), archery);
            SetFieldVisible(nameof(bowSway5), archery5 && archery);
            SetFieldVisible(nameof(bowDamage5), archery5 && archery);
            SetFieldVisible(nameof(bowCritical5), archery5 && archery);
            SetFieldVisible(nameof(bowBleedOut5), archery5 && archery);
            SetFieldVisible(nameof(bowPerUseConditionLoss5), archery5 && archery);
            SetFieldVisible(nameof(archeryTier5), archery5 && archery);

            // Carcass Harvesting
            SetFieldVisible(nameof(harvestHoursForSkillPoint), harvest);

            SetFieldVisible(nameof(harvest1), harvest);
            SetFieldVisible(nameof(harvestFrozen1), harvest1 && harvest);
            SetFieldVisible(nameof(meatHarvestTime1), harvest1 && harvest);
            SetFieldVisible(nameof(hideGutHarvestTime1), harvest1 && harvest);

            SetFieldVisible(nameof(harvest2), harvest);
            SetFieldVisible(nameof(harvestFrozen2), harvest2 && harvest);
            SetFieldVisible(nameof(meatHarvestTime2), harvest2 && harvest);
            SetFieldVisible(nameof(hideGutHarvestTime2), harvest2 && harvest);
            SetFieldVisible(nameof(harvestTier2), harvest2 && harvest);

            SetFieldVisible(nameof(harvest3), harvest);
            SetFieldVisible(nameof(harvestFrozen3), harvest3 && harvest);
            SetFieldVisible(nameof(meatHarvestTime3), harvest3 && harvest);
            SetFieldVisible(nameof(hideGutHarvestTime3), harvest3 && harvest);
            SetFieldVisible(nameof(harvestTier3), harvest3 && harvest);

            SetFieldVisible(nameof(harvest4), harvest);
            SetFieldVisible(nameof(harvestFrozen4), harvest4 && harvest);
            SetFieldVisible(nameof(meatHarvestTime4), harvest4 && harvest);
            SetFieldVisible(nameof(hideGutHarvestTime4), harvest4 && harvest);
            SetFieldVisible(nameof(harvestTier4), harvest4 && harvest);

            SetFieldVisible(nameof(harvest5), harvest);
            SetFieldVisible(nameof(harvestFrozen5), harvest5 && harvest);
            SetFieldVisible(nameof(meatHarvestTime5), harvest5 && harvest);
            SetFieldVisible(nameof(hideGutHarvestTime5), harvest5 && harvest);
            SetFieldVisible(nameof(harvestTier5), harvest5 && harvest);

            // Cooking
            SetFieldVisible(nameof(noCalorieLossLevel), cooking);
            SetFieldVisible(nameof(noPoisonLevel), cooking);

            SetFieldVisible(nameof(cooking1), cooking);
            SetFieldVisible(nameof(calorieBonus1), cooking1 && cooking);
            SetFieldVisible(nameof(reduceCookingTime1), cooking1 && cooking);
            SetFieldVisible(nameof(readyTimeIncrease1), cooking1 && cooking);

            SetFieldVisible(nameof(cooking2), cooking);
            SetFieldVisible(nameof(calorieBonus2), cooking2 && cooking);
            SetFieldVisible(nameof(reduceCookingTime2), cooking2 && cooking);
            SetFieldVisible(nameof(readyTimeIncrease2), cooking2 && cooking);
            SetFieldVisible(nameof(cookingTier2), cooking2 && cooking);

            SetFieldVisible(nameof(cooking3), cooking);
            SetFieldVisible(nameof(calorieBonus3), cooking3 && cooking);
            SetFieldVisible(nameof(reduceCookingTime3), cooking3 && cooking);
            SetFieldVisible(nameof(readyTimeIncrease3), cooking3 && cooking);
            SetFieldVisible(nameof(cookingTier3), cooking3 && cooking);

            SetFieldVisible(nameof(cooking4), cooking);
            SetFieldVisible(nameof(calorieBonus4), cooking4 && cooking);
            SetFieldVisible(nameof(reduceCookingTime4), cooking4 && cooking);
            SetFieldVisible(nameof(readyTimeIncrease4), cooking4 && cooking);
            SetFieldVisible(nameof(cookingTier4), cooking4 && cooking);

            SetFieldVisible(nameof(cooking5), cooking);
            SetFieldVisible(nameof(calorieBonus5), cooking5 && cooking);
            SetFieldVisible(nameof(reduceCookingTime5), cooking5 && cooking);
            SetFieldVisible(nameof(readyTimeIncrease5), cooking5 && cooking);
            SetFieldVisible(nameof(cookingTier5), cooking5 && cooking);

            // Firestarting
            SetFieldVisible(nameof(tinderLevelRequirement), fireStarting);

            SetFieldVisible(nameof(fireStarting1), fireStarting);
            SetFieldVisible(nameof(fireBaseChance1), fireStarting1 && fireStarting);
            SetFieldVisible(nameof(fireDurationBonus1), fireStarting1 && fireStarting);
            SetFieldVisible(nameof(quickerFireStarting1), fireStarting1 && fireStarting);

            SetFieldVisible(nameof(fireStarting2), fireStarting);
            SetFieldVisible(nameof(fireBaseChance2), fireStarting2 && fireStarting);
            SetFieldVisible(nameof(fireDurationBonus2), fireStarting2 && fireStarting);
            SetFieldVisible(nameof(quickerFireStarting2), fireStarting2 && fireStarting);
            SetFieldVisible(nameof(fireTier2), fireStarting2 && fireStarting);

            SetFieldVisible(nameof(fireStarting3), fireStarting);
            SetFieldVisible(nameof(fireBaseChance3), fireStarting3 && fireStarting);
            SetFieldVisible(nameof(fireDurationBonus3), fireStarting3 && fireStarting);
            SetFieldVisible(nameof(quickerFireStarting3), fireStarting3 && fireStarting);
            SetFieldVisible(nameof(fireTier3), fireStarting3 && fireStarting);

            SetFieldVisible(nameof(fireStarting4), fireStarting);
            SetFieldVisible(nameof(fireBaseChance4), fireStarting4 && fireStarting);
            SetFieldVisible(nameof(fireDurationBonus4), fireStarting4 && fireStarting);
            SetFieldVisible(nameof(quickerFireStarting4), fireStarting4 && fireStarting);
            SetFieldVisible(nameof(fireTier4), fireStarting4 && fireStarting);

            SetFieldVisible(nameof(fireStarting5), fireStarting);
            SetFieldVisible(nameof(fireBaseChance5), fireStarting5 && fireStarting);
            SetFieldVisible(nameof(fireDurationBonus5), fireStarting5 && fireStarting);
            SetFieldVisible(nameof(quickerFireStarting5), fireStarting5 && fireStarting);
            SetFieldVisible(nameof(fireTier5), fireStarting5 && fireStarting);

            // Gunsmithing
            SetFieldVisible(nameof(gunSmith1), gunSmith);
            SetFieldVisible(nameof(ammoCraft1), gunSmith1 && gunSmith);
            SetFieldVisible(nameof(ammoHarvest1), gunSmith1 && gunSmith);
            SetFieldVisible(nameof(repairCon1), gunSmith1 && gunSmith);
            SetFieldVisible(nameof(repairChance1), gunSmith1 && gunSmith);
            SetFieldVisible(nameof(smithTier1), smithTierX);

            SetFieldVisible(nameof(gunSmith2), gunSmith);
            SetFieldVisible(nameof(ammoCraft2), gunSmith2 && gunSmith);
            SetFieldVisible(nameof(ammoHarvest2), gunSmith2 && gunSmith);
            SetFieldVisible(nameof(repairCon2), gunSmith2 && gunSmith);
            SetFieldVisible(nameof(repairChance2), gunSmith2 && gunSmith);
            SetFieldVisible(nameof(smithTier2), gunSmith2 && gunSmith);

            SetFieldVisible(nameof(gunSmith3), gunSmith);
            SetFieldVisible(nameof(ammoCraft3), gunSmith3 && gunSmith);
            SetFieldVisible(nameof(ammoHarvest3), gunSmith3 && gunSmith);
            SetFieldVisible(nameof(repairCon3), gunSmith3 && gunSmith);
            SetFieldVisible(nameof(repairChance3), gunSmith3 && gunSmith);
            SetFieldVisible(nameof(smithTier3), gunSmith3 && gunSmith);

            SetFieldVisible(nameof(gunSmith4), gunSmith);
            SetFieldVisible(nameof(ammoCraft4), gunSmith4 && gunSmith);
            SetFieldVisible(nameof(ammoHarvest4), gunSmith4 && gunSmith);
            SetFieldVisible(nameof(repairCon4), gunSmith4 && gunSmith);
            SetFieldVisible(nameof(repairChance4), gunSmith4 && gunSmith);
            SetFieldVisible(nameof(smithTier4), gunSmith4 && gunSmith);

            SetFieldVisible(nameof(gunSmith5), gunSmith);
            SetFieldVisible(nameof(ammoCraft5), gunSmith5 && gunSmith);
            SetFieldVisible(nameof(ammoHarvest5), gunSmith5 && gunSmith);
            SetFieldVisible(nameof(repairCon5), gunSmith5 && gunSmith);
            SetFieldVisible(nameof(repairChance5), gunSmith5 && gunSmith);
            SetFieldVisible(nameof(smithTier5), gunSmith5 && gunSmith);

            // Ice Fishing
            SetFieldVisible(nameof(iceFishing1), iceFishing);
            SetFieldVisible(nameof(fishWeight1), iceFishing1 && iceFishing);
            SetFieldVisible(nameof(fishingTime1), iceFishing1 && iceFishing);
            SetFieldVisible(nameof(lineBreak1), iceFishing1 && iceFishing);

            SetFieldVisible(nameof(iceFishing2), iceFishing);
            SetFieldVisible(nameof(fishWeight2), iceFishing2 && iceFishing);
            SetFieldVisible(nameof(fishingTime2), iceFishing2 && iceFishing);
            SetFieldVisible(nameof(lineBreak2), iceFishing2 && iceFishing);
            SetFieldVisible(nameof(fishTier2), iceFishing2 && iceFishing);

            SetFieldVisible(nameof(iceFishing3), iceFishing);
            SetFieldVisible(nameof(fishWeight3), iceFishing3 && iceFishing);
            SetFieldVisible(nameof(fishingTime3), iceFishing3 && iceFishing);
            SetFieldVisible(nameof(lineBreak3), iceFishing3 && iceFishing);
            SetFieldVisible(nameof(fishTier3), iceFishing3 && iceFishing);

            SetFieldVisible(nameof(iceFishing4), iceFishing);
            SetFieldVisible(nameof(fishWeight4), iceFishing4 && iceFishing);
            SetFieldVisible(nameof(fishingTime4), iceFishing4 && iceFishing);
            SetFieldVisible(nameof(lineBreak4), iceFishing4 && iceFishing);
            SetFieldVisible(nameof(fishTier4), iceFishing4 && iceFishing);

            SetFieldVisible(nameof(iceFishing5), iceFishing);
            SetFieldVisible(nameof(fishWeight5), iceFishing5 && iceFishing);
            SetFieldVisible(nameof(fishingTime5), iceFishing5 && iceFishing);
            SetFieldVisible(nameof(lineBreak5), iceFishing5 && iceFishing);
            SetFieldVisible(nameof(fishTier5), iceFishing5 && iceFishing);

            // Mending
            SetFieldVisible(nameof(mending1), mending);
            SetFieldVisible(nameof(mendingSuccessChance1), mending1 && mending);
            SetFieldVisible(nameof(mendingConditionBonus1), mending1 && mending);
            SetFieldVisible(nameof(mendingRepairTimeReduced1), mending1 && mending);
            SetFieldVisible(nameof(SewingKitDegradeDecrease1), mending1 && mending);

            SetFieldVisible(nameof(mending2), mending);
            SetFieldVisible(nameof(mendingSuccessChance2), mending2 && mending);
            SetFieldVisible(nameof(mendingConditionBonus2), mending2 && mending);
            SetFieldVisible(nameof(mendingRepairTimeReduced2), mending2 && mending);
            SetFieldVisible(nameof(SewingKitDegradeDecrease2), mending2 && mending);
            SetFieldVisible(nameof(mendTier2), mending2 && mending);

            SetFieldVisible(nameof(mending3), mending);
            SetFieldVisible(nameof(mendingSuccessChance3), mending3 && mending);
            SetFieldVisible(nameof(mendingConditionBonus3), mending3 && mending);
            SetFieldVisible(nameof(mendingRepairTimeReduced3), mending3 && mending);
            SetFieldVisible(nameof(SewingKitDegradeDecrease3), mending3 && mending);
            SetFieldVisible(nameof(mendTier3), mending3 && mending);

            SetFieldVisible(nameof(mending4), mending);
            SetFieldVisible(nameof(mendingSuccessChance4), mending4 && mending);
            SetFieldVisible(nameof(mendingConditionBonus4), mending4 && mending);
            SetFieldVisible(nameof(mendingRepairTimeReduced4), mending4 && mending);
            SetFieldVisible(nameof(SewingKitDegradeDecrease4), mending4 && mending);
            SetFieldVisible(nameof(mendTier4), mending4 && mending);

            SetFieldVisible(nameof(mending5), mending);
            SetFieldVisible(nameof(mendingSuccessChance5), mending5 && mending);
            SetFieldVisible(nameof(mendingConditionBonus5), mending5 && mending);
            SetFieldVisible(nameof(mendingRepairTimeReduced5), mending5 && mending);
            SetFieldVisible(nameof(SewingKitDegradeDecrease5), mending5 && mending);
            SetFieldVisible(nameof(mendTier5), mending5 && mending);

            // Revolver
            SetFieldVisible(nameof(revolver1), revolver);
            SetFieldVisible(nameof(revolverDegradeOnUse1), revolver1 && revolver);
            SetFieldVisible(nameof(revolverAim1), revolver1 && revolver);
            SetFieldVisible(nameof(revolverRecoil1), revolver1 && revolver);
            SetFieldVisible(nameof(revolverStruggleBonus1), revolver1 && revolver);
            SetFieldVisible(nameof(revolverRepairBonus1), revolver1 && revolver);
            SetFieldVisible(nameof(revolverDamage1), revolver1 && revolver);
            SetFieldVisible(nameof(revolverCritical1), revolver1 && revolver);

            SetFieldVisible(nameof(revolver2), revolver);
            SetFieldVisible(nameof(revolverDegradeOnUse2), revolver2 && revolver);
            SetFieldVisible(nameof(revolverAim2), revolver2 && revolver);
            SetFieldVisible(nameof(revolverRecoil2), revolver2 && revolver);
            SetFieldVisible(nameof(revolverStruggleBonus2), revolver2 && revolver);
            SetFieldVisible(nameof(revolverRepairBonus2), revolver2 && revolver);
            SetFieldVisible(nameof(revolverDamage2), revolver2 && revolver);
            SetFieldVisible(nameof(revolverCritical2), revolver2 && revolver);
            SetFieldVisible(nameof(revolverTier2), revolver2 && revolver);

            SetFieldVisible(nameof(revolver3), revolver);
            SetFieldVisible(nameof(revolverDegradeOnUse3), revolver3 && revolver);
            SetFieldVisible(nameof(revolverAim3), revolver3 && revolver);
            SetFieldVisible(nameof(revolverRecoil3), revolver3 && revolver);
            SetFieldVisible(nameof(revolverStruggleBonus3), revolver3 && revolver);
            SetFieldVisible(nameof(revolverRepairBonus3), revolver3 && revolver);
            SetFieldVisible(nameof(revolverDamage3), revolver3 && revolver);
            SetFieldVisible(nameof(revolverCritical3), revolver3 && revolver);
            SetFieldVisible(nameof(revolverTier3), revolver3 && revolver);

            SetFieldVisible(nameof(revolver4), revolver);
            SetFieldVisible(nameof(revolverDegradeOnUse4), revolver4 && revolver);
            SetFieldVisible(nameof(revolverAim4), revolver4 && revolver);
            SetFieldVisible(nameof(revolverRecoil4), revolver4 && revolver);
            SetFieldVisible(nameof(revolverStruggleBonus4), revolver4 && revolver);
            SetFieldVisible(nameof(revolverRepairBonus4), revolver4 && revolver);
            SetFieldVisible(nameof(revolverDamage4), revolver4 && revolver);
            SetFieldVisible(nameof(revolverCritical4), revolver4 && revolver);
            SetFieldVisible(nameof(revolverTier4), revolver4 && revolver);

            SetFieldVisible(nameof(revolver5), revolver);
            SetFieldVisible(nameof(revolverDegradeOnUse5), revolver5 && revolver);
            SetFieldVisible(nameof(revolverAim5), revolver5 && revolver);
            SetFieldVisible(nameof(revolverRecoil5), revolver5 && revolver);
            SetFieldVisible(nameof(revolverStruggleBonus5), revolver5 && revolver);
            SetFieldVisible(nameof(revolverRepairBonus5), revolver5 && revolver);
            SetFieldVisible(nameof(revolverDamage5), revolver5 && revolver);
            SetFieldVisible(nameof(revolverCritical5), revolver5 && revolver);
            SetFieldVisible(nameof(revolverTier5), revolver5 && revolver);

            // Rifle
            SetFieldVisible(nameof(rifle1), rifle);
            SetFieldVisible(nameof(rifleCritical1), rifle1 && rifle);
            SetFieldVisible(nameof(rifleRepairBonus1), rifle1 && rifle);
            SetFieldVisible(nameof(rifleAccuracyRange1), rifle1 && rifle);
            SetFieldVisible(nameof(rifleDamage1), rifle1 && rifle);
            SetFieldVisible(nameof(rifleLessDegradeOnUse1), rifle1 && rifle);
            SetFieldVisible(nameof(rifleAimAssist1), rifle1 && rifle);
            SetFieldVisible(nameof(rifleEffectiveRange1), rifle1 && rifle);
            SetFieldVisible(nameof(rifleStabilityBonus1), rifle1 && rifle);

            SetFieldVisible(nameof(rifle2), rifle);
            SetFieldVisible(nameof(rifleCritical2), rifle2 && rifle);
            SetFieldVisible(nameof(rifleRepairBonus2), rifle2 && rifle);
            SetFieldVisible(nameof(rifleAccuracyRange2), rifle2 && rifle);
            SetFieldVisible(nameof(rifleDamage2), rifle2 && rifle);
            SetFieldVisible(nameof(rifleLessDegradeOnUse2), rifle2 && rifle);
            SetFieldVisible(nameof(rifleAimAssist2), rifle2 && rifle);
            SetFieldVisible(nameof(rifleEffectiveRange2), rifle2 && rifle);
            SetFieldVisible(nameof(rifleStabilityBonus2), rifle2 && rifle);
            SetFieldVisible(nameof(rifleTier2), rifle2 && rifle);

            SetFieldVisible(nameof(rifle3), rifle);
            SetFieldVisible(nameof(rifleCritical3), rifle3 && rifle);
            SetFieldVisible(nameof(rifleRepairBonus3), rifle3 && rifle);
            SetFieldVisible(nameof(rifleAccuracyRange3), rifle3 && rifle);
            SetFieldVisible(nameof(rifleDamage3), rifle3 && rifle);
            SetFieldVisible(nameof(rifleLessDegradeOnUse3), rifle3 && rifle);
            SetFieldVisible(nameof(rifleAimAssist3), rifle3 && rifle);
            SetFieldVisible(nameof(rifleEffectiveRange3), rifle3 && rifle);
            SetFieldVisible(nameof(rifleStabilityBonus3), rifle3 && rifle);
            SetFieldVisible(nameof(rifleTier3), rifle3 && rifle);

            SetFieldVisible(nameof(rifle4), rifle);
            SetFieldVisible(nameof(rifleCritical4), rifle4 && rifle);
            SetFieldVisible(nameof(rifleRepairBonus4), rifle4 && rifle);
            SetFieldVisible(nameof(rifleAccuracyRange4), rifle4 && rifle);
            SetFieldVisible(nameof(rifleDamage4), rifle4 && rifle);
            SetFieldVisible(nameof(rifleLessDegradeOnUse4), rifle4 && rifle);
            SetFieldVisible(nameof(rifleAimAssist4), rifle4 && rifle);
            SetFieldVisible(nameof(rifleEffectiveRange4), rifle4 && rifle);
            SetFieldVisible(nameof(rifleStabilityBonus4), rifle4 && rifle);
            SetFieldVisible(nameof(rifleTier4), rifle4 && rifle);

            SetFieldVisible(nameof(rifle5), rifle);
            SetFieldVisible(nameof(rifleCritical5), rifle5 && rifle);
            SetFieldVisible(nameof(rifleRepairBonus5), rifle5 && rifle);
            SetFieldVisible(nameof(rifleAccuracyRange5), rifle5 && rifle);
            SetFieldVisible(nameof(rifleDamage5), rifle5 && rifle);
            SetFieldVisible(nameof(rifleLessDegradeOnUse5), rifle5 && rifle);
            SetFieldVisible(nameof(rifleAimAssist5), rifle5 && rifle);
            SetFieldVisible(nameof(rifleEffectiveRange5), rifle5 && rifle);
            SetFieldVisible(nameof(rifleStabilityBonus5), rifle5 && rifle);
            SetFieldVisible(nameof(rifleTier5), rifle5 && rifle);
        }

        internal static Settings settings;

        internal static void OnLoad()
        {
            settings = new Settings();
            settings.AddToModSettings("Skill-Adjustment");
            settings.RefreshFields();
        }
    }
}
