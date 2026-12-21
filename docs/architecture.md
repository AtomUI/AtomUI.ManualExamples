# 仓库结构与清单

## 目录和身份

[根清单](../catalog.json) 是 Showcase 发现条目的入口。维护线为 `release/6.0`，库键为 `AtomUIManualExamples`。条目按教学任务命名，目录按主题组织。以[保存命令](../entries/controls/button/save-command/)为例。

```text
AtomUIManualExamples/
├── global.json
├── Directory.Build.targets
├── catalog.json
├── AtomUI.ManualExamples.slnx
├── entries/controls/button/save-command/
│   ├── AtomUI.ManualExamples.Controls.Button.SaveCommand.csproj
│   ├── packages.lock.json
│   ├── metadata.json
│   ├── Program.cs
│   ├── App.axaml / App.axaml.cs
│   ├── MainView.axaml / MainView.axaml.cs
│   └── wwwroot/
│       ├── index.html
│       ├── app.css
│       └── main.js
├── docs/
├── resources/
└── scripts/
```

一个 key 对应一个可执行工程。每项独立启动，依赖不会随其他案例的注册表变化。保持案例之间没有项目引用。新增条目可复用同类工程的宿主和注册方式，保留每项自己的入口。解决方案供 IDE 导航和批量还原，Worker 直接选取清单指定的项目。

## 清单契约

下面是一份仅含保存命令的清单。完整内容以仓库中的实际文件为准。

```json
{
  "schema": "showcase-catalog-v1",
  "libraryKey": "AtomUIManualExamples",
  "entries": [
    {
      "key": "Button_SaveCommand",
      "title": "Save command",
      "description": "Execute the same save command, switch design language, and compare a scoped content style.",
      "category": "Button",
      "project": "entries/controls/button/save-command/AtomUI.ManualExamples.Controls.Button.SaveCommand.csproj",
      "preview": {
        "minWidth": 760,
        "minHeight": 400
      },
      "source": {
        "primary": "entries/controls/button/save-command/MainView.axaml",
        "files": [
          "entries/controls/button/save-command/MainView.axaml",
          "entries/controls/button/save-command/MainView.axaml.cs"
        ]
      }
    }
  ]
}
```

- 库键须与后台登记完全一致。条目 key 使用英文字母、数字和下划线，首字符不能是数字，最长 64 个字符。标题、说明、类别可调整。移动目录保留 key，同步修改项目路径、公开文件路径和解决方案。
- 路径相对仓库根目录，大小写要和 Git 一致。提交所有构建输入。不要使用绝对路径、上级路径或符号链接。解析器拒绝未知字段，包括旧文档中的 `sharedProjects`。
- `preview.minWidth` 为 640–1920，`minHeight` 为 120–1200，均为整数。按此尺寸检查初始状态、关键操作后新增的提示和明暗封面。再检查手册中真正可用的宽度。
- `source.files` 是有序的公开文件白名单，使用 UTF-8 文本，每项只出现一次。`source.primary` 必须在该列表中。需要讲解注册、模型或本地化时，显式列出相应文件。仅提供可公开的样本数据。

## 案例内元数据

每项的 [metadata.json](../entries/controls/button/save-command/metadata.json) 供本地维护使用。其 key、标题、说明、预览尺寸、源码顺序和主文件对齐根清单。源码路径相对条目目录。`entryControlType` 记录视图类名，`supportsDarkMode` 说明教学场景是否支持深色。二者不控制 Worker 的启动和截图。

[Directory.Build.targets](../Directory.Build.targets) 把这份描述排除在应用发布目录之外。Builder 根据清单、提交和实际文件另行生成包级元数据。面板和 ZIP 使用同一份公开文件列表，不再维护单独的归档开关。

## 构建和运行

- SDK 和工作负载集由 [global.json](../global.json) 选择，目标框架为 `net11.0-browser`，RID 为 `browser-wasm`。保持单线程。当前控件与生成器使用 6.4.0-preview.1，Avalonia.Browser 使用 12.2.2。
- 本机有多个 SDK 时，可将独立安装目录放到仓库根的 `.dotnet/`，也可将该路径链接到本机的 SDK 目录。根配置优先在这里解析 SDK，再从系统安装查找。该路径由 Git 忽略。查验独立安装的工作负载时，直接执行 `.dotnet/dotnet workload list`。在 CI 和容器中可直接使用镜像内的 SDK。
- 每项提交自己的 `packages.lock.json`。有意升级依赖时，在相同 SDK 下对受影响项目执行 `dotnet restore --force-evaluate`，审阅锁文件差异，再执行 `./scripts/build-entry.sh <EntryKey>`。不要用解锁还原掩盖工具链漂移。
- Browser 页面包含 `#out`，模块从相对路径加载 `_framework/dotnet.js`。保留 `AtomUI.Native.lib.module.js`。应用启动进入 `Program.Main`，完成注册后挂载视图。保留加载和启动失败提示。
- 用 `WithFontAlibabaSans()` 登记英文字体，并把 `AlibabaSansFontConstants.FontFamily` 设为默认字体。含中文的案例按需登记 Alibaba PuHuiTi。字体包当前为 6.3.2。图片、字体和样本资源随工程提供。

## 提交前校验

1. 新建工程时同步更新清单、本地描述和解决方案。删除前检查仍提供的历史手册引用。
2. 运行 `./scripts/verify-repository.sh` 和受影响条目的构建命令。更换 SDK 时另跑 `dotnet restore AtomUI.ManualExamples.slnx --locked-mode`。
3. 有本地 CMS 构建产物时，可让脚本额外运行 Worker 的实际解析器。以下路径适用于相邻仓库的默认构建输出。该命令离线运行，不会启动服务、写入后台或提交构建。

```sh
SHOWCASE_WORKER_DLL=../AtomIdeaCMS/output/AtomIdea.Showcase.Worker/bin/net11.0/AtomIdea.Showcase.Worker.dll \
  ./scripts/verify-repository.sh
```

4. 用 HTTP 访问发布目录，执行读者将要进行的操作和复位。对照 [发布与在线预览](project-preview-architecture.md) 检查候选环境。将示例 key、提交和验证范围写入变更说明，排除 bin、obj、发布目录和本机状态文件。
