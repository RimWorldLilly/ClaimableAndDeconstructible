# Claimable And Deconstructible

RimWorld 1.7 Harmony mod that adjusts building claim and deconstruction eligibility checks so eligible enemy-faction buildings can be claimed or marked deconstructible without first eliminating every hostile pawn on the map.

## Features

### Claiming

Patches Building.ClaimableBy. A building is considered claimable when:
- Its ThingDef has Claimable enabled.
- It is not already owned by the faction requesting the claim.
- No CompPreventClaimingBy component blocks the claim.

This replaces the vanilla faction check, but it does not make every building claimable.

### Deconstruction

Patches Building.DeconstructibleBy:
- A component may permit deconstruction through CompForceDeconstructable.
- Otherwise, the building's ThingDef must have IsDeconstructible enabled.

The mod changes the eligibility report; it does not create a deconstruction designation or complete the work instantly. Vanilla work reservations, reachability, worker eligibility, and job execution still apply. In-game deconstruction completion has not been fully verified for every building and mod combination.

### Uninstall protection

The WorkGiver_Uninstall check prevents non-player-faction pawns from uninstalling buildings whose Def is not claimable.

## Settings

Open Options > Mod Settings > Claimable And Deconstructible.
- on Patch: enable/disable the Harmony patches. Default: enabled.
- Debug: diagnostic logging toggle.

## Requirements

- RimWorld 1.7
- Harmony

