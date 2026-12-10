# Third-party software

## KamiToolKit

SuitKing 0.1.3.0 bundles [MidoriKami's KamiToolKit source](https://github.com/MidoriKami/KamiToolKit/tree/282fd169e444337a252e20e77dc54649165d866a) under GNU AGPL v3. The full [upstream license](vendor/KamiToolKit/LICENSE) ships as `licenses/KamiToolKit-AGPL-3.0.txt`. The corresponding source and local changes are in this repository. The project remains AGPL-3.0-only.

The bundled library builds against the CN Dalamud API 15 SDK as `SuitKing.KamiToolKit` and uses the `SuitKing.TypeMappedCustomNodes` data key. Local changes guard title and subtitle updates during closing and finalization, clear released window references after native destruction, wait asynchronously for native allocation release, and check cancellation before registering native callbacks. See the [migration notes](docs/kamitoolkit-migration.md) for the prior fixes and their replacements.

Releases through 0.1.2.3 used MIT-licensed [source from the Dalamud-DailyRoutines fork](https://github.com/Dalamud-DailyRoutines/KamiToolKit/tree/e6f316bcb06da25020f2d300345b339789fa7efb). Its original license is retained with [the historical vendored snapshot](https://github.com/Momikk/SuitKing/blob/a39765ac9577186a1e5b8b728dde68f5edf230e6/vendor/KamiToolKit/LICENSE) and in the historical ZIPs as `licenses/KamiToolKit-MIT.txt`. Earlier patches covered CN API 15 builds, text ownership, native title and subtitle lifetime, and cancellable asynchronous startup.

## Cabinet workflow references

The cabinet candidate lookup and native storage entry point were checked against [HaselTweaks CabinetQuickStoreWindow](https://github.com/Haselnussbomber/HaselTweaks/blob/main/HaselTweaks/Windows/CabinetQuickStoreWindow.cs) (AGPL-3.0) and [FFXIVClientStructs](https://github.com/aers/FFXIVClientStructs). SuitKing implements its own inventory filtering, batch controller and native UI; neither reference project is bundled as a runtime dependency. This project is distributed under AGPL-3.0-only.

Outfit restoration also references HaselTweaks `GlamourDresserAlertWindow.RestoreItem` and FFXIVClientStructs `MirageManager.RestorePrismBoxSetItem` / `StoreNewOutfit`. Quality normalization uses SuitKing's own preview, source tracking, confirmation validation and sequential operation controller.
