# AI_WORK_GUIDE.md

## Project overview

- Mod: Claimable And Deconstructible
- Package ID: `Lilly.ClaimableAndDeconstructible`
- Target: RimWorld 1.7
- Dependency: Harmony 3.0
- Purpose: feature-gated patches for building claiming, deconstruction eligibility and non-player uninstall protection.

## Project layout

- `About/About.xml`: metadata, icon, dependency and version.
- `Source/ClaimableAndDeconstructible.csproj`: .NET 10 project.
- `Source/Patches.cs`: Harmony bootstrap, claim/deconstruct/uninstall patches and claimability helper.
- `Source/Settings.cs`: persisted master and per-feature settings.
- `Source/ModUI.cs`: Mod Settings UI.
- `Build.bat`: root Release build.
- `Assemblies/ClaimableAndDeconstructible.dll`: output.
- `README.MD`: user-facing behavior and build notes.

## Patch behavior

- Master `onPatch` gates all three patch methods at runtime.
- `enableClaiming` gates `Building.ClaimableBy`. Eligibility requires Def Claimable, a different owning faction, and no comp veto from `CompPreventClaimingBy`.
- `enableDeconstruction` gates `Building.DeconstructibleBy`. The patch preserves `CompForceDeconstructable`, Def `IsDeconstructible`, god mode, same-faction ownership, and `alwaysDeconstructible`. It then evaluates claimability using the passed faction.
- If the claim feature is disabled, deconstruction delegates its final claim check to the original vanilla `ClaimableBy`.
- `enableUninstallProtection` preserves the original rule preventing non-player pawns from uninstalling a Def with `Claimable == false`.
- Feature settings are checked on each invocation, so no runtime unpatch/repatch cycle is required.

## Build

Target `net10.0`. References: game-root `Assembly-CSharp.dll`, game-root `UnityStubs.dll`, Harmony 3.0. Output: `Assemblies/ClaimableAndDeconstructible.dll`. Run root `Build.bat`.

## Work instructions

Read the shared [RimWorldModBase README.MD](https://github.com/RimWorldLilly/RimWorldModBase/blob/master/README.MD) before changing the project. Preserve package ID and Harmony ID. Keep source in `Source/`, and update this guide and README when patch semantics change.

## GitHub Actions

`.github/workflows/build.yml` checks out `RimWorldModBase/dll`, installs .NET SDK 10, and builds `Source/ClaimableAndDeconstructible.csproj` with `GameRoot` and `HarmonyPath` pointing to those reference files. A changed Release DLL is committed to `Assemblies/ClaimableAndDeconstructible.dll`; unchanged output creates no commit. The build commit updates `About/About.xml` and `CHANGELOG.txt` and includes `[skip ci]`.
