# UI: Widgets, Unity Layout, Pickers

> **Wrath-Historie.** Engine-Aussagen in dieser Datei stammen aus Wrath Tactics; für Kingmaker gilt `../../claude-context/engine-verification.md`.

Operative rules for `UI/` (TacticsPanel, RuleEditorWidget, ConditionRowWidget, PresetPanel, pickers, UIHelpers). Persistence routing rules (`onChanged` / `PersistEdit`) live in [`gotchas-persistence.md`](gotchas-persistence.md). Shared Unity/TMP gotchas: `pathfinder-mods/wrath/CLAUDE.md` reference (`pathfinder-mods/wrath/docs/engine-api.md` §Unity UI & TMP).

## Unity Layout

- **Unity Rebuild pattern**: `Destroy()` on VLG/CSF is deferred — use `DestroyImmediate()` for layout components in `Rebuild()` to avoid duplicate layout calculators for one frame.
- **Clear-then-rescan: detach before `Destroy()`** — `Destroy()` lands end-of-frame; if the same frame re-iterates the container's children (`RefreshRuleList` → `ApplyFilter`), doomed cards still get counted. Fix: `SetParent(null, false)` before `Destroy`. NOT `SetActive(false)`+Destroy — `ApplyFilter` re-activates matching doomed cards.
- **Rebuild after a click moves things under the cursor**: `RefreshRuleList` rebuilds every card and keeps only the scroll offset, so a reordered card lands elsewhere and the next click hits the neighbour's button (Up/Down, Deck 2026-10-06). `TacticsPanel.KeepCardInPlace` + `ScrollAnchor` re-anchor the moved card in the same frame (scroll first, then VLG padding where the scroll range ends). Any new "click → reorder/insert → rebuild" control should anchor the same way.
- **Nested ScrollRects**: Inner steals scroll events from outer. Disable `inner.ScrollRect.enabled` unless content overflows; re-enable conditionally in `UpdateHeight()`.

## Widgets & Helpers

- **Input fields**: always use `UIHelpers.CreateTMPInputField` (or `CreateTMPInputFieldInRow` inside a layout-group row) — auto-attaches `ManualInputCaret` and sets `onFocusSelectAll = false`. Rolling a fresh `TMP_InputField` resurrects invisible-caret + wipe-on-click bugs.
- **Every surface and control comes from `UI/Widgets.cs`, every colour and metric from `UI/Theme.cs`** (spec `docs/superpowers/specs/2026-09-26-ui-ink-on-parchment-design.md`). No `new Color` and no `AddBackground` outside those two files (`PackPalette` excepted, `UIHelpers.AddBackground` is the primitive); regression check before merge: `grep -rn 'new Color' KingmakerTactics/UI | grep -v -E 'Theme|PackPalette|Widgets|UIHelpers'` must be empty.
- **Nothing is drawn on the book illustration** — the page sheet (`TacticsPanel.CreatePanel`, "PageSheet") sits under everything below the tab bar. Text goes on the sheet in ink (`Widgets.InkLabel`), on a band in `BandText`, or in a hint card. The 2026-07 outline/dark-surface experiments are history.
- **Band sprites multiply `Image.color`** — tint a band only through `Theme.PackBandTint` (channel-normalised, unit-tested in `ThemeTests`), never with a raw palette colour: rust/plum would black the band out.
- **Never put a `LayoutElement` with `preferredWidth >= 0` on a GameObject that also carries a LayoutGroup** — `LayoutElement` (priority 1) beats the group's own content size (priority 0), so the group collapses to its padding; `Widgets.InlineLink` shipped like that once (review finding, 2026-09-26) and every inline link was 6 px wide and unclickable. Let the group report its size, or set only `flexibleWidth`.
- **TMP inside a nested LayoutGroup reports 0 width in the game's TMP build** — a link/button that should size to its text must measure it (`tmp.GetPreferredValues(text).x`, font assigned first) and pin the root's `LayoutElement.preferredWidth`; `Widgets.InlineLink` / `ActionButton` do this. Observed on the Deck 2026-09-26: every inline link collapsed to its padding.
- **A LayoutGroup with `childForceExpandHeight = true` reports `flexibleHeight = 1` to ITS parent** — a button row inside a VLG then shares the spare height with the scroll list (Save-as-Pack buttons grew to 110 px). Pin `LayoutElement.flexibleHeight = 0` on such rows; conversely a child of a row with force-expand OFF needs `flexibleHeight = 1` or a `preferredHeight`, or it is 0 px tall (rule names vanished).
- **`Image.color` multiplies the sprite — a tint can only darken.** Grey glyphs (chevron, arrows, X) on the mauve band are tinted to `Theme.Ink`, never to a light colour; pack colours go through `Theme.PackBandTint` onto the pale `toggle_off` circle / the band, never onto the purple `toggle_on` sprite (near-black dots).
- **Band sprites have ~112 px brush-stroke fades at both ends** — `Widgets.ApplyBand` renders them at `pixelsPerUnitMultiplier = 2` and `Theme.BandPaddingX` (26 × scale) keeps text out of the fade; band text carries a soft ink outline (`Theme.BandTextOutline`) so it survives the translucent ends. Neighbouring bands with less padding overlap each other.
- **`Theme.BaseScale` (1.15) is folded into `UIHelpers.FontScale`** on top of the game's font slider (which caps at 1.2); every Theme metric and font size already includes it.
- **Rows are HorizontalLayoutGroups with proportional `flexibleWidth`** (`Widgets.Row` + `Widgets.InRow`; `PopupSelector.CreateInRow`, `CreateTMPInputFieldInRow`). Sibling order = visual order — reposition with `SetSiblingIndex`, not anchors. The fractional-anchor call sites are gone; do not reintroduce `SetAnchor` inside a row.
- **Popups are `Widgets.PaperPopup`** — dim + paper + inset content; callers attach outside-click to `OverlayButton` and their own Escape handler (`EscapeCloser` for transient pickers). The controller MonoBehaviour sits on `Popup`, so `transform.parent` is the overlay.
- **`Widgets.HintCard` keeps a fixed `preferredHeight`** (`Theme.HintHeight` / `HintHeightShort`): a longer string clips silently — keep replacements no longer, or raise the height.
- **Fixed pixel heights on text rows must multiply `UIHelpers.FontScale`** — take them from `Theme` (`RowHeight`, `HeaderHeight`, …), which already do; `LayoutElement.preferredHeight` does NOT auto-scale on its own.
- **UI display labels for compound enum names**: `ConditionRowWidget.PropertyLabel` maps identifiers like `SpellDCMinusSave` → `"DC − Save"`. New compound `ConditionProperty` needs a `PropertyLabel` case. Use an en dash `–`; the game font has no U+2212.
- Equality conditions use inline `=`/`!=` operator dropdowns. Extend the operator pattern to new properties (HasBuff, HasCondition, CreatureType, Alignment) rather than adding a perpendicular Negate/NOT button.

## Pickers

- **Buff picker search ranking**: `BuffPickerOverlay.RenderFilteredLayout` sorts by (prefix-match first, shorter-name first). Pure alphabetical breaks search.

## Target defaults on action change (v1.31 dev)

- **`TargetDefaults` (Models) is the SSoT for "what target does a fresh rule get when the action changes"** — Attack/ThrowSplash → `EnemyHighestThreat`, MoveToTarget → `EnemyNearest`, enemy-only ability pick (`CanTargetEnemies && !Friends && !Self`, variant blueprint wins over parent) → `EnemyHighestThreat`. It only ever replaces `TargetType.Self` (the constructor default, enum index 0), so an explicit player choice survives. Extend the switch there, not in the widget; unit-tested in `TargetDefaultsTests`.
- The action-type handler in `RuleEditorWidget.Action.cs` calls `RebuildBody()` when a default applied (the target row is a separate `PopupSelector` and would otherwise show the stale value). Rebuilding from inside a popup callback is the established pattern (target-type handler does the same). The auto-first-entry paths (`SetupSpellSelector`, `RefreshSpellSelector`) deliberately do NOT apply the ability default — the first spell in a book is arbitrary and would flip the target before the player picked anything.
- **Deploy check for identifiers**: `strings -el` finds only UTF-16 user strings (log text). Method/type names live in UTF-8 metadata — use plain `strings` for those.

- **`RuleEditorWidget` preset mode is the explicit `editsPreset` flag, never `unitId == null`** (Wrath 1.35.1; Kingmaker report 2026-11-09): the Global tab also passes `unitId = null`. Keyed on that, Global edits went to `Presets/` as stray "New Rule" preset files (never into the config), and its `onChanged` (`RefreshRuleList`) turned a build-time `PersistEdit` (spell picker adopting the empty-Guid "(none available)" placeholder) into an endless rebuild loop that hung the game on opening the Global tab. Never call `PersistEdit` from build code unless the value actually changes.
- **Rotated sprites: check the sprite's native direction, then remember Unity z rotation is counter-clockwise.** `icon_arrow.png` points LEFT; +90° turns it DOWN. v1.32.0 shipped up/down reorder arrows swapped (Nexus report 2026-10-17). Rotation lives once in `Widgets.ArrowUpRotation`; check the direction with an alpha dump of the PNG (PIL), not by looking at the 48 px thumbnail. Kingmaker Tactics carried the same swap through 1.0.3 (DevBridge screenshot 2026-11-10).

## Clicks, drags and the camera (Kingmaker, Deck-measured 2026-12-22)

- **Never rebuild the rule list from a field edit.** `onEndEdit` fires on focus loss, i.e. on the mouse-down of the next click; `RefreshRuleList` then destroys the control under the cursor and the click is lost. A rebuild with ~26 full rule cards also freezes the game for 2.4–3.7 s on the Deck (`Frame with RefreshRuleList` in the mod log). Condition rows only persist; the row rebuilds itself.
- **Scroll views use `ClickSafeScrollRect`, not `ScrollRect`** — the input module turns > 5 px of movement during a click into a list drag and cancels the click. A press on a control becomes a list drag only after 4 % of the screen height vertically (it hands `pointerDrag` back to the input module); popup lists are all buttons, so without that they cannot be dragged on a touchscreen.
- **`CameraInputBlock` stops edge scroll and wheel zoom while `TacticsPanel.IsOpen`** — `CameraRig` never checks whether the cursor is over UI.
- **Never set `tmp.outlineWidth` / `outlineColor`** — each setter clones the font material and `TextMeshProUGUI.OnDestroy` does not free it (35 leaked materials per list rebuild). Use `Widgets.ApplyBandOutline`, which shares one material per font.
- **Testing a click with movement:** move sideways and stay inside the control; in the Deck's desktop mode the window is 800x1280 and buttons are only 13 px tall.

## Collapsed cards, tooltips, colours (Kingmaker, 2026-12-22)

- **Cards start collapsed** and build only header + summary line; the editor is built on unfolding. 28 rules: 0.85 s per list rebuild on the Deck instead of 2.4–3.7 s. State = `RuleEditorWidget.expandedRules`, by reference, session only, cleared in `TacticsPanel.ToggleCore`. Code that creates a rule for the player calls `MarkExpanded`.
- **Summary text = `RuleSummary`** (pure, tested) for collapsed AND preset-linked cards. A new property/action with a special value format needs a case there.
- **Every dropdown enum value needs a help text** (`HelpKeys` → `help.*` in all 5 locales, format `text|example`); `LocalizationParityTests` fails otherwise. Attach with `TooltipTrigger.Attach` or `PopupSelector.WithHelp` / `WithFieldHelp`. The sheet is never a raycast target.
- **NexusSerif (game font) has no ≤ ≥ ≠ − ▾ ↥ ↳ ★**: they render as nothing. Use `<=`, `>=`, `!=`, en dash; a test guards the locale files.
- **Tinted bands use `band_neutral`**, not the leather band: `Image.color` multiplies, so a coloured sprite would mix hues. `BandStyle.Mauve` is only a name kept for cherry-picks from Wrath.
- **`ResourcesLibrary.TryGetBlueprint<T>` casts hard** (`unbox.any`, IL): a GUID of another type throws `InvalidCastException` instead of returning null. In UI code one such rule stopped the whole list from rendering (collapsed card with a Resource condition, 2026-12-22). Load `TryGetBlueprint<BlueprintScriptableObject>(guid)` and use `as`.
- **Never rebuild an inactive card**: TMP measures label widths only on active objects, so the header buttons overlap afterwards. Activate, rebuild, then `ApplyFilter()` (`SetAllCollapsed`).
- **`TMP_InputField.OnEnable` sets `ignoreRectMaskCulling` on its text** (KM IL; Wrath's TMP does not). It only bites on the second enable (hide/show by the name filter): texts scrolled out of the list stayed visible on top of the tabs. `ManualInputCaret.OnEnable` resets it.
