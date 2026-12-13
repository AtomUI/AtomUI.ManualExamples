<p align="center"><strong>English</strong> · <a href="README.zh-CN.md">简体中文</a></p>

<p align="center">
  <a href="https://github.com/AtomUI/AtomUIProgrammingBible/blob/release/6.0/src/zh-Hans/Index.md"><img src="resources/images/atomui-oss-cover.webp" width="720" alt="AtomUI OSS · Avalonia" /></a>
</p>

<h1 align="center">AtomUI Manual Examples</h1>

<p align="center">Explore AtomUI in the browser with C#, AXAML, and Avalonia WebAssembly.</p>

<p align="center">
  <a href="https://github.com/AtomUI/AtomUI"><img src="https://img.shields.io/badge/AtomUI-6.3.5-cc1730?style=flat-square" alt="AtomUI 6.3.5" /></a>
  <a href="https://github.com/AvaloniaUI/Avalonia"><img src="https://img.shields.io/badge/Avalonia-12.2.1-6D56CF?style=flat-square" alt="Avalonia 12.2.1" /></a>
  <a href="global.json"><img src="https://img.shields.io/badge/.NET-10-512BD4?style=flat-square" alt=".NET 10" /></a>
  <a href="catalog.json"><img src="https://img.shields.io/badge/WASM-1677ff?style=flat-square" alt="WebAssembly" /></a>
</p>

<p align="center">
  <a href="#quick-start">Quick start</a> ·
  <a href="#examples">Examples</a> ·
  <a href="https://github.com/AtomUI/AtomUIProgrammingBible/blob/release/6.0/src/zh-Hans/Index.md">Manual</a> ·
  <a href="CONTRIBUTING.md">Contribute</a>
</p>

This repository contains **91 interactive examples** for the [AtomUI Programming Bible](https://github.com/AtomUI/AtomUIProgrammingBible). Each example pairs a lesson in the Simplified Chinese manual with a standalone Avalonia Browser project you can run locally.

## Featured examples

<table>
  <tr>
    <td align="center" valign="top" width="50%"><strong>Edit a DataGrid row</strong><br />
      <a href="entries/controls/data-grid/row-editing/"><picture><source media="(prefers-color-scheme: dark)" srcset="resources/images/data-grid-dark.webp" />
      <img src="resources/images/data-grid.webp" alt="Change the name of order ORD-1001, then save or cancel the edit" /></picture></a><br />
      <a href="entries/controls/data-grid/row-editing/">Source</a> · <a href="https://github.com/AtomUI/AtomUIProgrammingBible/blob/release/6.0/src/zh-Hans/controls/data-grid/row-editing.md">Guide</a></td>
    <td align="center" valign="top" width="50%"><strong>Validate a form</strong><br />
      <a href="entries/controls/forms/basics/"><picture><source media="(prefers-color-scheme: dark)" srcset="resources/images/form-dark.webp" />
      <img src="resources/images/form.webp" alt="Submitting an empty order name brings focus back to the required field" /></picture></a><br />
      <a href="entries/controls/forms/basics/">Source</a> · <a href="https://github.com/AtomUI/AtomUIProgrammingBible/blob/release/6.0/src/zh-Hans/controls/forms/fields-and-layout.md">Guide</a></td>
  </tr>
  <tr>
    <td align="center" valign="top" width="50%"><strong>Switch themes</strong><br />
      <a href="entries/theming-and-localization/design-languages/"><picture><source media="(prefers-color-scheme: dark)" srcset="resources/images/languages-dark.webp" />
      <img src="resources/images/languages.webp" alt="The draft keeps its save count when switching to PrimeNG" /></picture></a><br />
      <a href="entries/theming-and-localization/design-languages/">Source</a> · <a href="https://github.com/AtomUI/AtomUIProgrammingBible/blob/release/6.0/src/zh-Hans/theming-and-localization/design-languages.md">Guide</a></td>
    <td align="center" valign="top" width="50%"><strong>Stream a reply</strong><br />
      <a href="entries/ai-support/conversation-stream/"><picture><source media="(prefers-color-scheme: dark)" srcset="resources/images/conversation-dark.webp" />
      <img src="resources/images/conversation.webp" alt="A local reply arrives in parts while the Stop button remains available" /></picture></a><br />
      <a href="entries/ai-support/conversation-stream/">Source</a> · <a href="https://github.com/AtomUI/AtomUIProgrammingBible/blob/release/6.0/src/zh-Hans/ai-support/conversation-ui.md">Guide</a></td>
  </tr>
</table>

## Quick start

Use the [`release/6.0` branch](https://github.com/AtomUI/AtomUI.ManualExamples/tree/release/6.0) with a [.NET 10.0.3xx SDK](global.json) and Python 3. From the repository root, check the SDK and install the WebAssembly workload if needed.

```sh
dotnet --version
dotnet workload install wasm-tools
```

With Bash and `jq`, use the key from [catalog.json](catalog.json) to build the save command example.

```sh
./scripts/build-entry.sh Button_SaveCommand
cd entries/controls/button/save-command
```

<details>
<summary>Windows PowerShell or .NET CLI without Bash</summary>

Run this alternative from the repository root. Both methods leave you in the same example directory.

```powershell
cd entries/controls/button/save-command
dotnet restore --locked-mode
dotnet publish -c Release --no-restore
```

</details>

### Serve the published example

```sh
cd bin/Release/net10.0-browser/publish/wwwroot
python3 -m http.server 8080 --bind 127.0.0.1
```

On Windows, use `py -3` in place of `python3`. Open [http://127.0.0.1:8080](http://127.0.0.1:8080/) and try the following steps.

1. Click **Save draft**. The counter reads `Saved: 1`.
2. Select **Shadcn** and save again. The button changes appearance and the counter reaches `Saved: 2`.
3. Click **Reset** to return to zero. Stop the server with Ctrl+C.

[Read the button guide](https://github.com/AtomUI/AtomUIProgrammingBible/blob/release/6.0/src/zh-Hans/controls/buttons-and-commands/button.md) · [Open the source](entries/controls/button/save-command/MainView.axaml)

## Examples

Browse **19 categories** by source folder. The first 16 contain 82 control examples. The last three cover themes and localization, order workflows, and chat.

| Category | Count | What to try |
| --- | ---: | --- |
| [Layout](entries/controls/layout/) | 7 | Grids, spacing and sidebars |
| [Buttons and commands](entries/controls/button/) | 5 | Saving a draft with a command |
| [Navigation](entries/controls/navigation/) | 6 | Menus, tabs and pagination |
| [Text and numbers](entries/controls/input/) | 7 | Search, verification codes and sliders |
| [Selection](entries/controls/selection/) | 8 | Single, multiple and tree selection |
| [Date and time](entries/controls/date-and-time/) | 4 | Date ranges and time intervals |
| [Color pickers](entries/controls/color-selection/) | 2 | Solid colors and gradients |
| [File uploads](entries/controls/upload/) | 1 | Queue limits, cancellation and retries |
| [Forms](entries/controls/forms/) | 1 | Validation, submission and reset |
| [Text and images](entries/controls/text-and-images/) | 8 | Icons, image previews and QR codes |
| [Content display](entries/controls/content-display/) | 9 | Cards, badges and timelines |
| [Lists and trees](entries/controls/lists-and-trees/) | 4 | Grouping and lazy loading |
| [DataGrid](entries/controls/data-grid/) | 7 | Frozen columns and row editing |
| [Loading and feedback](entries/controls/loading-and-feedback/) | 6 | Progress, messages and notifications |
| [Overlays and dialogs](entries/controls/overlays-and-dialogs/) | 6 | Focus, drawers and confirmation |
| [Window startup](entries/controls/desktop-windows/) | 1 | Inline splash screen |
| [Themes and localization](entries/theming-and-localization/) | 6 | Design tokens, motion and RTL layouts |
| [Order workbench](entries/order-workbench/) | 2 | Filtering orders and editing drafts |
| [AI chat](entries/ai-support/) | 1 | Streaming, stopping and retrying |

## Inside an example

Start with [`controls/button/save-command`](entries/controls/button/save-command/). Compare the command binding in [MainView.axaml](entries/controls/button/save-command/MainView.axaml) with the save counter in [MainView.axaml.cs](entries/controls/button/save-command/MainView.axaml.cs).

```text
save-command/
├── MainView.axaml      UI and bindings
├── MainView.axaml.cs   Event handlers
├── Program.cs          App startup
├── App.axaml           App resources
├── App.axaml.cs        View lifetime
├── metadata.json       Preview settings
├── packages.lock.json  Package versions
└── wwwroot/            Browser host
```

Each folder has its own `.csproj`. The [solution](AtomUI.ManualExamples.slnx) lets you browse all projects in your IDE. Use the [catalog](catalog.json) to find the key and project path for a specific example.

## Related projects

[AtomUI](https://github.com/AtomUI/AtomUI) · [Programming Bible](https://github.com/AtomUI/AtomUIProgrammingBible) · [Desktop samples](https://github.com/AtomUI/AtomUIProgrammingBible/tree/release/6.0/samples) · [AgentDocs](https://github.com/AtomUI/AtomUI.AgentDocs) · [Avalonia](https://github.com/AvaloniaUI/Avalonia)

#### Sponsor and Incubator

Thank you to Tongming Lake Center for sponsoring and incubating AtomUI OSS.

<div style="margin-top: 50px">
  <img src="./resources/images/TLAIC.svg" width="400" alt="Tongming Lake Center" />
</div>

#### Community

<div align="center">
    <table>
      <tr>
        <th>Telegram</th>
        <th>WhatsApp</th>
        <th>WeChat Group</th>
        <th>QQ Group</th>
      </tr>
      <tr>
        <td><img src="resources/images/atomui-telegram.png" width="240" alt="Telegram QR code" /> </td>
        <td><img src="resources/images/atomui-whatsapp.png" width="240" alt="WhatsApp QR code" /> </td>
        <td><img src="resources/images/atomui-wechat.png" width="240" alt="WeChat Group QR code" /></td>
        <td><img src="resources/images/atomui-qq.png" width="240" alt="QQ Group QR code" /></td>
      </tr>
    </table>
</div>

## Contributing

To add an example or improve an existing one, see the [contribution guide](CONTRIBUTING.md). When [reporting a problem](https://github.com/AtomUI/AtomUI.ManualExamples/issues), include the example key, SDK version, browser, and steps to reproduce it.

## License

This repository does not currently include a separate license file. For questions about reusing example code, [contact the maintainers](https://github.com/AtomUI/AtomUI.ManualExamples/issues).
