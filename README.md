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
- Use the bundled Alibaba PuHuiTi fallback only for entries that display Chinese text. Keep Alibaba Sans as the Latin default.
- Published artifacts are generated offline and loaded lazily by the manual application.

## Included entries

| Key | Source | AtomUI |
| --- | --- | --- |
| `Layout_Responsive` | [`controls/layout/responsive`](entries/controls/layout/responsive/) | `6.3.5` |
| `Space_Compact` | [`controls/layout/space-compact`](entries/controls/layout/space-compact/) | `6.3.5` |
| `Separator_Basic` | [`controls/layout/separator`](entries/controls/layout/separator/) | `6.3.5` |
| `Masonry_Resize` | [`controls/layout/masonry`](entries/controls/layout/masonry/) | `6.3.5` |
| `Splitter_Resize` | [`controls/layout/splitter`](entries/controls/layout/splitter/) | `6.3.5` |
| `SplitView_Toggle` | [`controls/layout/split-view`](entries/controls/layout/split-view/) | `6.3.5` |
| `ScrollViewer_NestedScroll` | [`controls/layout/nested-scrolling`](entries/controls/layout/nested-scrolling/) | `6.3.5` |
| `Button_SaveCommand` | [`controls/button/save-command`](entries/controls/button/save-command/) | `6.3.5` |
| `IconButton_Toggle` | [`controls/button/icon-toggle`](entries/controls/button/icon-toggle/) | `6.3.5` |
| `HyperLinkButton_Activate` | [`controls/button/link-activation`](entries/controls/button/link-activation/) | `6.3.5` |
| `SplitButton_Actions` | [`controls/button/split-actions`](entries/controls/button/split-actions/) | `6.3.5` |
| `FloatButton_Scroll` | [`controls/button/float-scroll`](entries/controls/button/float-scroll/) | `6.3.5` |
| `Menu_CommandPaths` | [`controls/navigation/menu-command-paths`](entries/controls/navigation/menu-command-paths/) | `6.3.5` |
| `NavMenu_Path` | [`controls/navigation/navigation-path`](entries/controls/navigation/navigation-path/) | `6.3.5` |
| `Breadcrumb_Path` | [`controls/navigation/breadcrumb-path`](entries/controls/navigation/breadcrumb-path/) | `6.3.5` |
| `Steps_Status` | [`controls/navigation/steps-status`](entries/controls/navigation/steps-status/) | `6.3.5` |
| `Tabs_Selection` | [`controls/navigation/tabs-selection`](entries/controls/navigation/tabs-selection/) | `6.3.5` |
| `Pagination_PageAndSize` | [`controls/navigation/pagination-page-size`](entries/controls/navigation/pagination-page-size/) | `6.3.5` |
| `TextEdit_Input` | [`controls/input/text-edit`](entries/controls/input/text-edit/) | `6.3.5` |
| `SearchEdit_Requests` | [`controls/input/search-edit`](entries/controls/input/search-edit/) | `6.3.5` |
| `AutoComplete_Commit` | [`controls/input/auto-complete`](entries/controls/input/auto-complete/) | `6.3.5` |
| `Mentions_Trigger` | [`controls/input/mentions`](entries/controls/input/mentions/) | `6.3.5` |
| `OtpLineEdit_Paste` | [`controls/input/otp-line-edit`](entries/controls/input/otp-line-edit/) | `6.3.5` |
| `NumericInput_Step` | [`controls/input/numeric-input`](entries/controls/input/numeric-input/) | `6.3.5` |
| `SliderAndRate_Value` | [`controls/input/slider-and-rate`](entries/controls/input/slider-and-rate/) | `6.3.5` |
| `CheckBox_Selection` | [`controls/selection/check-box`](entries/controls/selection/check-box/) | `6.3.5` |
| `RadioOption_Exclusive` | [`controls/selection/radio-option`](entries/controls/selection/radio-option/) | `6.3.5` |
| `ToggleSwitch_States` | [`controls/selection/toggle-switch`](entries/controls/selection/toggle-switch/) | `6.3.5` |
| `Segmented_Switch` | [`controls/selection/segmented`](entries/controls/selection/segmented/) | `6.3.5` |
| `Select_FilterAndCommit` | [`controls/selection/combo-box-and-select`](entries/controls/selection/combo-box-and-select/) | `6.3.5` |
| `Cascader_SelectPath` | [`controls/selection/cascader`](entries/controls/selection/cascader/) | `6.3.5` |
| `TreeSelect_Filter` | [`controls/selection/tree-select`](entries/controls/selection/tree-select/) | `6.3.5` |
| `Transfer_MoveItems` | [`controls/selection/transfer`](entries/controls/selection/transfer/) | `6.3.5` |
| `RangeDatePicker_Confirm` | [`controls/date-and-time/date-picker`](entries/controls/date-and-time/date-picker/) | `6.3.5` |
| `DateViewer_Inline` | [`controls/date-and-time/date-viewer`](entries/controls/date-and-time/date-viewer/) | `6.3.5` |
| `TimePicker_Intervals` | [`controls/date-and-time/time-picker`](entries/controls/date-and-time/time-picker/) | `6.3.5` |
| `Calendar_Month` | [`controls/date-and-time/calendar`](entries/controls/date-and-time/calendar/) | `6.3.5` |
| `ColorPicker_Gradient` | [`controls/color-selection/color-picker`](entries/controls/color-selection/color-picker/) | `6.3.5` |
| `ColorPicker_Inline` | [`controls/color-selection/color-picker-view`](entries/controls/color-selection/color-picker-view/) | `6.3.5` |
| `Upload_Queue` | [`controls/upload/queue`](entries/controls/upload/queue/) | `6.3.5` |
| `Form_Basics` | [`controls/forms/basics`](entries/controls/forms/basics/) | `6.3.5` |
| `Text_Variants` | [`controls/text-and-images/text`](entries/controls/text-and-images/text/) | `6.3.5` |
| `Text_Overflow` | [`controls/text-and-images/long-text`](entries/controls/text-and-images/long-text/) | `6.3.5` |
| `Icon_Presentation` | [`controls/text-and-images/icons`](entries/controls/text-and-images/icons/) | `6.3.5` |
| `AsyncImage_Load` | [`controls/text-and-images/async-image`](entries/controls/text-and-images/async-image/) | `6.3.5` |
| `ImagePreviewer_Zoom` | [`controls/text-and-images/image-preview`](entries/controls/text-and-images/image-preview/) | `6.3.5` |
| `Avatar_Variants` | [`controls/text-and-images/avatar`](entries/controls/text-and-images/avatar/) | `6.3.5` |
| `QrAndWatermark_Render` | [`controls/text-and-images/qr-and-watermark`](entries/controls/text-and-images/qr-and-watermark/) | `6.3.5` |
| `TextMotion_Preview` | [`controls/text-and-images/text-motion`](entries/controls/text-and-images/text-motion/) | `6.3.5` |
| `CardAndGroup_Content` | [`controls/content-display/card-and-group-box`](entries/controls/content-display/card-and-group-box/) | `6.3.5` |
| `Descriptions_FieldLayout` | [`controls/content-display/descriptions`](entries/controls/content-display/descriptions/) | `6.3.5` |
| `ExpanderCollapse_Toggle` | [`controls/content-display/expand-and-collapse`](entries/controls/content-display/expand-and-collapse/) | `6.3.5` |
| `Tag_Selection` | [`controls/content-display/tag`](entries/controls/content-display/tag/) | `6.3.5` |
| `Badge_Targets` | [`controls/content-display/badge`](entries/controls/content-display/badge/) | `6.3.5` |
| `Statistic_Variants` | [`controls/content-display/statistic`](entries/controls/content-display/statistic/) | `6.3.5` |
| `Carousel_Navigation` | [`controls/content-display/carousel`](entries/controls/content-display/carousel/) | `6.3.5` |
| `Timeline_Events` | [`controls/content-display/timeline`](entries/controls/content-display/timeline/) | `6.3.5` |
| `BorderBeam_States` | [`controls/content-display/border-beam`](entries/controls/content-display/border-beam/) | `6.3.5` |
| `ListBox_Selection` | [`controls/lists-and-trees/list-box`](entries/controls/lists-and-trees/list-box/) | `6.3.5` |
| `ListView_Groups` | [`controls/lists-and-trees/list-view`](entries/controls/lists-and-trees/list-view/) | `6.3.5` |
| `TreeView_LazySelection` | [`controls/lists-and-trees/tree-view`](entries/controls/lists-and-trees/tree-view/) | `6.3.5` |
| `FloatableTreeView_Open` | [`controls/lists-and-trees/floatable-tree-view`](entries/controls/lists-and-trees/floatable-tree-view/) | `6.3.5` |
| `DataGrid_Basics` | [`controls/data-grid/basic`](entries/controls/data-grid/basic/) | `6.3.5` |
| `DataGrid_Columns` | [`controls/data-grid/columns-and-headers`](entries/controls/data-grid/columns-and-headers/) | `6.3.5` |
| `DataGrid_Selection` | [`controls/data-grid/selection-and-navigation`](entries/controls/data-grid/selection-and-navigation/) | `6.3.5` |
| `DataGrid_RowEditing` | [`controls/data-grid/row-editing`](entries/controls/data-grid/row-editing/) | `6.3.5` |
| `DataGrid_RowDetails` | [`controls/data-grid/row-details-and-order`](entries/controls/data-grid/row-details-and-order/) | `6.3.5` |
| `DataGrid_RangeQuery` | [`controls/data-grid/remote-source`](entries/controls/data-grid/remote-source/) | `6.3.5` |
| `DataGrid_Appearance` | [`controls/data-grid/appearance`](entries/controls/data-grid/appearance/) | `6.3.5` |
| `LoadingAndSkeleton_State` | [`controls/loading-and-feedback/loading-and-skeleton`](entries/controls/loading-and-feedback/loading-and-skeleton/) | `6.3.5` |
| `Progress_Variants` | [`controls/loading-and-feedback/progress`](entries/controls/loading-and-feedback/progress/) | `6.3.5` |
| `EmptyAndResult_States` | [`controls/loading-and-feedback/empty-and-result`](entries/controls/loading-and-feedback/empty-and-result/) | `6.3.5` |
| `Alert_Actions` | [`controls/loading-and-feedback/alert`](entries/controls/loading-and-feedback/alert/) | `6.3.5` |
| `MessageNotification_Display` | [`controls/loading-and-feedback/message-and-notification`](entries/controls/loading-and-feedback/message-and-notification/) | `6.3.5` |
| `Tour_StepNavigation` | [`controls/loading-and-feedback/tour`](entries/controls/loading-and-feedback/tour/) | `6.3.5` |
| `ToolTip_Trigger` | [`controls/overlays-and-dialogs/tooltip`](entries/controls/overlays-and-dialogs/tooltip/) | `6.3.5` |
| `Popup_AnchorAndFocus` | [`controls/overlays-and-dialogs/popups-and-flyouts`](entries/controls/overlays-and-dialogs/popups-and-flyouts/) | `6.3.5` |
| `Flyout_MenuAndTree` | [`controls/overlays-and-dialogs/menu-and-tree-flyouts`](entries/controls/overlays-and-dialogs/menu-and-tree-flyouts/) | `6.3.5` |
| `PopupConfirm_ConfirmCancel` | [`controls/overlays-and-dialogs/popup-confirm`](entries/controls/overlays-and-dialogs/popup-confirm/) | `6.3.5` |
| `Drawer_OpenClose` | [`controls/overlays-and-dialogs/drawer`](entries/controls/overlays-and-dialogs/drawer/) | `6.3.5` |
| `Dialog_OverlayResult` | [`controls/overlays-and-dialogs/dialog-and-message-box`](entries/controls/overlays-and-dialogs/dialog-and-message-box/) | `6.3.5` |
| `Splash_Inline` | [`controls/desktop-windows/splash`](entries/controls/desktop-windows/splash/) | `6.3.5` |
| `Theme_DesignLanguages` | [`theming-and-localization/design-languages`](entries/theming-and-localization/design-languages/) | `6.3.5` |
| `Theme_ScopedOverride` | [`theming-and-localization/scoped-theme`](entries/theming-and-localization/scoped-theme/) | `6.3.5` |
| `Theme_SemanticParts` | [`theming-and-localization/semantic-parts`](entries/theming-and-localization/semantic-parts/) | `6.3.5` |
| `Theme_MotionLifecycle` | [`theming-and-localization/motion-and-transitions`](entries/theming-and-localization/motion-and-transitions/) | `6.3.5` |
| `Theme_FontsAndIcons` | [`theming-and-localization/fonts-and-icons`](entries/theming-and-localization/fonts-and-icons/) | `6.3.5` |
| `Localization_OrderLayout` | [`theming-and-localization/localization`](entries/theming-and-localization/localization/) | `6.3.5` |
| `OrderWorkbench_Query` | [`order-workbench/query`](entries/order-workbench/query/) | `6.3.5` |
| `Order_Edit` | [`order-workbench/edit`](entries/order-workbench/edit/) | `6.3.5` |

The Browser projects use Avalonia.Browser 12.2.1 with WebAssembly threads disabled. Publish the complete `wwwroot` output, including the input initializer `AtomUI.Native.lib.module.js` supplied by AtomUI 6.3.5.
| `AI_ConversationStream` | [`ai-support/conversation-stream`](entries/ai-support/conversation-stream/) | `6.3.5` |

## Build one entry

```bash
./scripts/build-entry.sh Button_SaveCommand
```

## Verify the repository

```bash
./scripts/verify-repository.sh
```
