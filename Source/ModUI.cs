using UnityEngine;
using Verse;

namespace Lilly.ClaimableAndDeconstructible
{
    public sealed class ModUI : Mod
    {
        internal static Settings CurrentSettings { get; private set; }

        public ModUI(ModContentPack content) : base(content)
        {
            CurrentSettings = GetSettings<Settings>();
        }

        public override string SettingsCategory()
        {
            return "Claimable And Deconstructible";
        }

        public override void DoSettingsWindowContents(Rect inRect)
        {
            if (CurrentSettings == null)
                return;

            Listing_Standard listing = new Listing_Standard();
            listing.Begin(inRect);

            listing.CheckboxLabeled("패치 전체 사용 / Enable all patches", ref CurrentSettings.onPatch);
            listing.GapLine();

            listing.Label("기능별 설정 / Feature switches");
            listing.CheckboxLabeled("건물 점거 판정 / Claim eligibility", ref CurrentSettings.enableClaiming);
            listing.CheckboxLabeled("건물 해체 판정 / Deconstruction eligibility", ref CurrentSettings.enableDeconstruction);
            listing.CheckboxLabeled("비플레이어 세력의 점거 불가 건물 설치 해제 차단 / Protect unclaimable buildings from non-player uninstall", ref CurrentSettings.enableUninstallProtection);

            listing.GapLine();
            listing.CheckboxLabeled("디버그 로그 / Debug logging", ref CurrentSettings.onDebug);

            listing.End();
        }
    }
}
