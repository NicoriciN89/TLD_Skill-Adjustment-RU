using MelonLoader;

namespace SkillAdjustment
{
    internal sealed class Implementation : MelonMod
    {
        public override void OnInitializeMelon()
        {
            Settings.OnLoad();
        }

        // Russian labels are injected via a Harmony postfix on Localization.Get —
        // see RuLocalization.cs.  No per-scene work is required here.
    }
}
