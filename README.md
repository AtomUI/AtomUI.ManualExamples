# AtomUI Manual Examples

Official, independently buildable Avalonia Browser entries used by the AtomUI manual.

## Documentation

- [Documentation overview](docs/overview.md): maintenance entry point, reading order, ownership, invariants, and commands.
- [Repository architecture](docs/architecture.md): project structure, design rationale, catalog, metadata, dependencies, shared source, and build contract.
- [AtomIdea project preview architecture](docs/project-preview-architecture.md): WebOS synchronization, Docker build, Nginx artifacts, Markdown hydration, source display, and SPA shared Runtime.

## Repository rules

- `catalog.json` is the only authoritative index for entry discovery and project location.
- Every entry is an independent executable project with its own `.csproj`, `Program.cs`, `App.axaml`, dependencies, and lock file.
- The root solution is an IDE catalog only. Build an entry by targeting its project file directly.
- Entries do not share an executable Browser host. Shared class libraries are allowed only when registered in `catalog.json`.
- Every entry references `AtomUI.Fonts.AlibabaSans` 6.3.2 and registers Alibaba Sans as its default Latin font. Pass `AlibabaSansFontConstants.FontFamily` directly to `WithDefaultFontFamily`. In the Browser theme compiler, a composite value with `$Default` can resolve to the Noto Mono fallback.
- Entries must not reference Chinese font packages or Chinese system font families.
- Published artifacts are generated offline and loaded lazily by the manual application.

## Included entries

| Key | Source | AtomUI |
| --- | --- | --- |
| `Button_Basic` | [`controls/button/basic`](entries/controls/button/basic/) | `6.1.2` |
| `Layout_Responsive` | [`controls/layout/responsive`](entries/controls/layout/responsive/) | `6.3.3` |
| `Space_Compact` | [`controls/layout/space-compact`](entries/controls/layout/space-compact/) | `6.3.3` |
| `Separator_Basic` | [`controls/layout/separator`](entries/controls/layout/separator/) | `6.3.3` |
| `Masonry_Resize` | [`controls/layout/masonry`](entries/controls/layout/masonry/) | `6.3.3` |
| `Splitter_Resize` | [`controls/layout/splitter`](entries/controls/layout/splitter/) | `6.3.3` |
| `ScrollViewer_NestedScroll` | [`controls/layout/nested-scrolling`](entries/controls/layout/nested-scrolling/) | `6.3.3` |
| `Button_SaveCommand` | [`controls/button/save-command`](entries/controls/button/save-command/) | `6.3.3` |
| `IconButton_Toggle` | [`controls/button/icon-toggle`](entries/controls/button/icon-toggle/) | `6.3.3` |
| `HyperLinkButton_Activate` | [`controls/button/link-activation`](entries/controls/button/link-activation/) | `6.3.3` |
| `SplitButton_Actions` | [`controls/button/split-actions`](entries/controls/button/split-actions/) | `6.3.3` |
| `FloatButton_Scroll` | [`controls/button/float-scroll`](entries/controls/button/float-scroll/) | `6.3.3` |
| `Menu_CommandPaths` | [`controls/navigation/menu-command-paths`](entries/controls/navigation/menu-command-paths/) | `6.3.4` |
| `NavMenu_Path` | [`controls/navigation/navigation-path`](entries/controls/navigation/navigation-path/) | `6.3.4` |
| `Breadcrumb_Path` | [`controls/navigation/breadcrumb-path`](entries/controls/navigation/breadcrumb-path/) | `6.3.4` |
| `Steps_Status` | [`controls/navigation/steps-status`](entries/controls/navigation/steps-status/) | `6.3.4` |
| `Tabs_Selection` | [`controls/navigation/tabs-selection`](entries/controls/navigation/tabs-selection/) | `6.3.4` |
| `Pagination_PageAndSize` | [`controls/navigation/pagination-page-size`](entries/controls/navigation/pagination-page-size/) | `6.3.4` |
| `TextEdit_Input` | [`controls/input/text-edit`](entries/controls/input/text-edit/) | `6.3.4` |
| `SearchEdit_Requests` | [`controls/input/search-edit`](entries/controls/input/search-edit/) | `6.3.4` |
| `AutoComplete_Commit` | [`controls/input/auto-complete`](entries/controls/input/auto-complete/) | `6.3.4` |
| `Mentions_Trigger` | [`controls/input/mentions`](entries/controls/input/mentions/) | `6.3.4` |
| `NumericInput_Step` | [`controls/input/numeric-input`](entries/controls/input/numeric-input/) | `6.3.4` |
| `SliderAndRate_Value` | [`controls/input/slider-and-rate`](entries/controls/input/slider-and-rate/) | `6.3.4` |
| `CheckBox_Selection` | [`controls/selection/check-box`](entries/controls/selection/check-box/) | `6.3.4` |
| `RadioOption_Exclusive` | [`controls/selection/radio-option`](entries/controls/selection/radio-option/) | `6.3.4` |
| `ToggleSwitch_States` | [`controls/selection/toggle-switch`](entries/controls/selection/toggle-switch/) | `6.3.4` |
| `Segmented_Switch` | [`controls/selection/segmented`](entries/controls/selection/segmented/) | `6.3.4` |
| `Select_FilterAndCommit` | [`controls/selection/combo-box-and-select`](entries/controls/selection/combo-box-and-select/) | `6.3.4` |
| `Cascader_SelectPath` | [`controls/selection/cascader`](entries/controls/selection/cascader/) | `6.3.4` |
| `TreeSelect_Filter` | [`controls/selection/tree-select`](entries/controls/selection/tree-select/) | `6.3.4` |
| `Transfer_MoveItems` | [`controls/selection/transfer`](entries/controls/selection/transfer/) | `6.3.4` |
| `RangeDatePicker_Confirm` | [`controls/date-and-time/date-picker`](entries/controls/date-and-time/date-picker/) | `6.3.4` |
| `DateViewer_Inline` | [`controls/date-and-time/date-viewer`](entries/controls/date-and-time/date-viewer/) | `6.3.4` |
| `TimePicker_Intervals` | [`controls/date-and-time/time-picker`](entries/controls/date-and-time/time-picker/) | `6.3.4` |
| `Calendar_Month` | [`controls/date-and-time/calendar`](entries/controls/date-and-time/calendar/) | `6.3.4` |
| `ColorPicker_Gradient` | [`controls/color-selection/color-picker`](entries/controls/color-selection/color-picker/) | `6.3.4` |
| `ColorPicker_Inline` | [`controls/color-selection/color-picker-view`](entries/controls/color-selection/color-picker-view/) | `6.3.4` |
| `Upload_Queue` | [`controls/upload/queue`](entries/controls/upload/queue/) | `6.3.4` |

## Build one entry

```bash
./scripts/build-entry.sh Button_Basic
```

## Verify the repository

```bash
./scripts/verify-repository.sh
```
