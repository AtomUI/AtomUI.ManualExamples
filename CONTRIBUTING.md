# Contributing to AtomUI Manual Examples

[English README](README.md) · [中文首页](README.zh-CN.md) · [中文投稿说明](#中文投稿说明)

## Suggest a change

For a bug, [open an issue](https://github.com/AtomUI/AtomUI.ManualExamples/issues) with the example key, browser, OS, output of `dotnet --version`, and the steps that led to the unexpected result. Use sample data in code and screenshots.

For a code change, target `release/6.0`. Describe the action a reader should take and the result they should see. If the lesson changes too, link the corresponding pull request in the [manual repository](https://github.com/AtomUI/AtomUIProgrammingBible).

## Add or update an example

1. Locate the example in [catalog.json](catalog.json). Keep its key stable if you move it or rename its folder. For a new example, choose a unique key and an appropriate category.
2. Keep each project independently executable. Use the [save command example](entries/controls/button/save-command/) as a reference for `Program.cs`, application startup, project settings, and the browser host. Add new projects to [the solution](AtomUI.ManualExamples.slnx) for IDE navigation.
3. Use `WithFontAlibabaSans()` and `WithDefaultFontFamily(AlibabaSansFontConstants.FontFamily)` for Latin text. Register Alibaba PuHuiTi when the example needs Chinese glyphs.
4. Match the preview dimensions and ordered source files in `metadata.json` and the catalog. Mark one file as primary. Include only files intended for public display and download.
5. Keep the project lock file current. When dependencies change, run `dotnet restore` in the project directory and review the changes to `packages.lock.json`. Exclude `bin/`, `obj/`, and published output from the pull request.

## Verify before submitting

Use [.NET SDK 11.0.100](global.json) and the `wasm-tools` workload. The scripts also require Bash, `jq`, and ripgrep (`rg`). Run them from the repository root, substituting the key of your example.

```bash
./scripts/build-entry.sh Button_SaveCommand
./scripts/verify-repository.sh
```

The optional `SHOWCASE_WORKER_DLL` check runs the [CMS catalog parser offline](docs/architecture.md#提交前校验). Both the source panel and the ZIP contain exactly the listed files.

Serve the published `wwwroot` folder over HTTP, including `AtomUI.Native.lib.module.js`. Follow the [quick start](README.md#quick-start) to run it locally. Check the main action, reset or cancellation, and supported color schemes. Record what you tried and any limits in the pull request.

Update both READMEs if the example counts, featured screenshots, or setup instructions change. Capture only the relevant example viewport, excluding other windows, notifications, and desktop content.

## 中文投稿说明

在仓库根目录使用 .NET SDK 11.0.100 和 `wasm-tools`，保持目标框架为 `net11.0-browser`。向 `release/6.0` 提交修改时，请写明示例键、对应手册章节、操作步骤与预期结果。报告故障时请附上操作系统、浏览器和 SDK 版本。

- 先查 [catalog.json](catalog.json)。移动已有示例要保留原键。新增示例要有独立的启动入口、工程文件和依赖锁文件，并加入解决方案。
- 英文统一使用 Alibaba Sans。需要显示中文时按需注册阿里巴巴普惠体。
- 核对清单与 `metadata.json` 中的预览尺寸、源码顺序和主文件。只登记可以公开展示和下载的文件。
- 在仓库根目录运行上面的构建与校验命令，按[快速开始](README.zh-CN.md#快速开始)启动发布物，检查主要操作、复位或取消，以及支持的明暗主题。
- 示例数量、精选截图或运行步骤发生变化时，同步更新中英文首页。截图只保留相关示例视口，使用合成数据，排除其他窗口、通知和桌面内容。
- 涉及手册正文的改动，请在[手册仓库](https://github.com/AtomUI/AtomUIProgrammingBible)同步提交，并在两个拉取请求中互相链接。

## Maintainer references / 维护资料

- [Documentation overview · 维护概览](docs/overview.md)
- [Repository architecture · 工程与清单](docs/architecture.md)
- [Project preview architecture · 构建与预览](docs/project-preview-architecture.md)
- [Manual guidelines · 手册与截图规范](https://github.com/AtomUI/AtomUIProgrammingBible/blob/release/6.0/docs/manual-guidelines.md)
