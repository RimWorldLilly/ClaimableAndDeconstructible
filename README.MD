[AI 작업 가이드](AI_WORK_GUIDE.md) | [공통 개발 지침](https://github.com/RimWorldLilly/RimWorldModBase/blob/master/README.MD)

# Claimable And Deconstructible

RimWorld 1.7 Harmony mod that adjusts building claim and deconstruction eligibility while keeping each feature independently configurable.

## Settings

Open Options > Mod Settings > Claimable And Deconstructible.

- **Enable all patches:** master switch for the mod's three Harmony features.
- **Claim eligibility:** allows eligible buildings to be claimed according to their Def's `Claimable` flag and `CompPreventClaimingBy` components, without applying the vanilla enemy-faction restriction.
- **Deconstruction eligibility:** preserves vanilla component overrides, god mode, same-faction ownership and `alwaysDeconstructible`, then allows the building when it is claimable by the requesting faction.
- **Uninstall protection:** prevents non-player-faction pawns from uninstalling buildings whose Def does not allow claiming.
- **Debug logging:** optional startup diagnostic message.

The settings are evaluated by the patches at runtime, so toggling a feature does not require Harmony to unpatch and reapply methods.

## Eligibility details

The deconstruction check uses the actual faction argument. Vanilla's component override and Def eligibility conditions are retained. If the claim feature is disabled, the final claim check is delegated to the original vanilla `ClaimableBy` method.

This mod changes eligibility reports only. It does not create work designations, bypass reservations or reachability, or instantly complete jobs. Actual job execution remains with RimWorld's vanilla work system.

## Requirements and build

- RimWorld 1.7
- Harmony 3.0
- .NET SDK 10 or later

Run root `Build.bat`. The .NET 10 project is in `Source/` and references game-root `Assembly-CSharp.dll`, `UnityStubs.dll`, and Harmony 3.0. Output: `Assemblies/ClaimableAndDeconstructible.dll`.

## GitHub Actions build

Every branch push and manual workflow run builds the Release DLL on `windows-latest` with .NET SDK 10. CI uses the three reference assemblies from `RimWorldModBase/dll`. When the generated DLL differs, only `Assemblies/ClaimableAndDeconstructible.dll` is committed back to the same branch; About version and CHANGELOG are updated in that build commit.
