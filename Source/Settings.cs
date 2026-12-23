using Verse;

namespace Lilly.ClaimableAndDeconstructible
{
    public sealed class Settings : ModSettings
    {
        internal bool onPatch = true;
        internal bool enableClaiming = true;
        internal bool enableDeconstruction = true;
        internal bool enableUninstallProtection = true;
        internal bool onDebug = false;

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref onPatch, "onPatch", true);
            Scribe_Values.Look(ref enableClaiming, "enableClaiming", true);
            Scribe_Values.Look(ref enableDeconstruction, "enableDeconstruction", true);
            Scribe_Values.Look(ref enableUninstallProtection, "enableUninstallProtection", true);
            Scribe_Values.Look(ref onDebug, "onDebug", false);
        }
    }
}
