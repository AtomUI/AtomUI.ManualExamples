<p align="center"><a href="README.md">English</a> · <strong>简体中文</strong></p>

<p align="center">
  <a href="https://github.com/AtomUI/AtomUIProgrammingBible/blob/release/6.0/src/zh-Hans/Index.md"><img src="resources/images/atomui-oss-cover.webp" width="720" alt="AtomUI OSS · Avalonia" /></a>
</p>

<h1 align="center">AtomUI 手册配套示例</h1>

<p align="center">使用 C# 和 AXAML，在浏览器中体验 AtomUI 控件与交互。</p>

<p align="center">
  <a href="https://github.com/AtomUI/AtomUI"><img src="https://img.shields.io/badge/AtomUI-6.3.5-cc1730?style=flat-square" alt="AtomUI 6.3.5" /></a>
  <a href="https://github.com/AvaloniaUI/Avalonia"><img src="https://img.shields.io/badge/Avalonia-12.2.1-6D56CF?style=flat-square" alt="Avalonia 12.2.1" /></a>
  <a href="global.json"><img src="https://img.shields.io/badge/.NET-10-512BD4?style=flat-square" alt=".NET 10" /></a>
  <a href="catalog.json"><img src="https://img.shields.io/badge/WASM-1677ff?style=flat-square" alt="WebAssembly" /></a>
</p>

<p align="center">
  <a href="#快速开始">快速开始</a> ·
  <a href="#示例目录">示例目录</a> ·
  <a href="https://github.com/AtomUI/AtomUIProgrammingBible/blob/release/6.0/src/zh-Hans/Index.md">编程手册</a> ·
  <a href="CONTRIBUTING.md">参与贡献</a>
</p>

本仓库包含《[AtomUI 编程手册](https://github.com/AtomUI/AtomUIProgrammingBible/blob/release/6.0/README.zh-CN.md)》的 **91 个交互示例**。每个示例对应一篇手册文章，都是可以独立构建和运行的 Avalonia Browser 工程。

## 精选示例

<table>
  <tr>
    <td align="center" valign="top" width="50%"><strong>表格行编辑</strong><br />
      <a href="entries/controls/data-grid/row-editing/"><picture><source media="(prefers-color-scheme: dark)" srcset="resources/images/data-grid-dark.webp" />
      <img src="resources/images/data-grid.webp" alt="修改 ORD-1001 的名称，可在行内保存或取消" /></picture></a><br />
      <a href="entries/controls/data-grid/row-editing/">源码</a> · <a href="https://github.com/AtomUI/AtomUIProgrammingBible/blob/release/6.0/src/zh-Hans/controls/data-grid/row-editing.md">手册</a></td>
    <td align="center" valign="top" width="50%"><strong>表单校验</strong><br />
      <a href="entries/controls/forms/basics/"><picture><source media="(prefers-color-scheme: dark)" srcset="resources/images/form-dark.webp" />
      <img src="resources/images/form.webp" alt="提交空名称后，输入框获得焦点并显示必填提示" /></picture></a><br />
      <a href="entries/controls/forms/basics/">源码</a> · <a href="https://github.com/AtomUI/AtomUIProgrammingBible/blob/release/6.0/src/zh-Hans/controls/forms/fields-and-layout.md">手册</a></td>
  </tr>
  <tr>
    <td align="center" valign="top" width="50%"><strong>切换设计语言</strong><br />
      <a href="entries/theming-and-localization/design-languages/"><picture><source media="(prefers-color-scheme: dark)" srcset="resources/images/languages-dark.webp" />
      <img src="resources/images/languages.webp" alt="切换到 PrimeNG 后，草稿保留原来的保存计数" /></picture></a><br />
      <a href="entries/theming-and-localization/design-languages/">源码</a> · <a href="https://github.com/AtomUI/AtomUIProgrammingBible/blob/release/6.0/src/zh-Hans/theming-and-localization/design-languages.md">手册</a></td>
    <td align="center" valign="top" width="50%"><strong>流式会话</strong><br />
      <a href="entries/ai-support/conversation-stream/"><picture><source media="(prefers-color-scheme: dark)" srcset="resources/images/conversation-dark.webp" />
      <img src="resources/images/conversation.webp" alt="本地回复逐段显示，生成期间可以随时停止" /></picture></a><br />
      <a href="entries/ai-support/conversation-stream/">源码</a> · <a href="https://github.com/AtomUI/AtomUIProgrammingBible/blob/release/6.0/src/zh-Hans/ai-support/conversation-ui.md">手册</a></td>
  </tr>
</table>

## 快速开始

使用 [`release/6.0` 分支](https://github.com/AtomUI/AtomUI.ManualExamples/tree/release/6.0)，准备符合 [global.json](global.json) 要求的 .NET 10 SDK（10.0.3xx）和 Python 3。在仓库根目录检查 SDK 版本，按需安装 WebAssembly 工作负载。

```sh
dotnet --version
dotnet workload install wasm-tools
```

以保存命令为例。用 Bash 和 `jq` 按 [catalog.json](catalog.json) 中的示例键构建工程。

```sh
./scripts/build-entry.sh Button_SaveCommand
cd entries/controls/button/save-command
```

<details>
<summary>使用 Windows PowerShell 或直接使用 .NET CLI</summary>

也可以从仓库根目录执行以下命令。两种方式完成后都位于同一个示例目录。

```powershell
cd entries/controls/button/save-command
dotnet restore --locked-mode
dotnet publish -c Release --no-restore
```

</details>

### 在浏览器中运行

```sh
cd bin/Release/net10.0-browser/publish/wwwroot
python3 -m http.server 8080 --bind 127.0.0.1
```

Windows 下可将 `python3` 换成 `py -3`。打开 [http://127.0.0.1:8080](http://127.0.0.1:8080/)，按以下步骤验证保存命令。

1. 点击 **Save draft**，计数变为 `Saved: 1`。
2. 选择 **Shadcn**，再次保存。按钮外观随设计语言改变，计数累加到 `Saved: 2`。
3. 点击 **Reset**，计数归零。体验结束后，在终端按 Ctrl+C 停止服务。

[阅读按钮章节](https://github.com/AtomUI/AtomUIProgrammingBible/blob/release/6.0/src/zh-Hans/controls/buttons-and-commands/button.md) · [查看界面源码](entries/controls/button/save-command/MainView.axaml)

## 示例目录

点击分类名称进入源码目录。共 **19 个分类**，前 16 类包含 82 个控件示例，后三类涵盖主题与本地化、订单工作台和 AI 会话。

| 示例分类 | 数&#8288;量 | 练习内容 |
| --- | ---: | --- |
| [布局容器](entries/controls/layout/) | 7 | 栅格、间距与侧栏 |
| [按钮与命令](entries/controls/button/) | 5 | 用命令保存草稿 |
| [导航](entries/controls/navigation/) | 6 | 菜单、标签页与分页 |
| [文本与数值输入](entries/controls/input/) | 7 | 搜索、验证码与滑块 |
| [选择控件](entries/controls/selection/) | 8 | 单选、多选与树选择 |
| [日期与时间](entries/controls/date-and-time/) | 4 | 日期范围与时间间隔 |
| [颜色选择](entries/controls/color-selection/) | 2 | 纯色与渐变 |
| [文件上传](entries/controls/upload/) | 1 | 队列限制、取消与重试 |
| [表单](entries/controls/forms/) | 1 | 校验、提交与重置 |
| [文本与图像](entries/controls/text-and-images/) | 8 | 图标、图片预览与二维码 |
| [内容展示](entries/controls/content-display/) | 9 | 卡片、徽标与时间线 |
| [列表与树](entries/controls/lists-and-trees/) | 4 | 分组与按需加载 |
| [数据表格](entries/controls/data-grid/) | 7 | 冻结列与行编辑 |
| [加载与反馈](entries/controls/loading-and-feedback/) | 6 | 进度、消息与通知 |
| [浮层与对话框](entries/controls/overlays-and-dialogs/) | 6 | 焦点、抽屉与确认框 |
| [桌面窗口](entries/controls/desktop-windows/) | 1 | 内嵌启动屏 |
| [主题与本地化](entries/theming-and-localization/) | 6 | 设计令牌、动效与双向布局 |
| [订单工作台](entries/order-workbench/) | 2 | 筛选订单与编辑草稿 |
| [AI 会话](entries/ai-support/) | 1 | 流式回复、停止与重试 |

## 示例工程结构

从 [`controls/button/save-command`](entries/controls/button/save-command/) 开始，先看 [MainView.axaml](entries/controls/button/save-command/MainView.axaml) 中的命令绑定，再到 [MainView.axaml.cs](entries/controls/button/save-command/MainView.axaml.cs) 中查看保存计数如何更新。

```text
save-command/
├── MainView.axaml      界面与绑定
├── MainView.axaml.cs   交互逻辑
├── Program.cs          启动与注册
├── App.axaml           应用资源
├── App.axaml.cs        视图生命周期
├── metadata.json       预览配置
├── packages.lock.json  依赖版本
└── wwwroot/            浏览器宿主
```

每个示例目录都有独立的 `.csproj`。在 IDE 中打开[解决方案](AtomUI.ManualExamples.slnx)可以浏览全部工程。要构建指定示例，可在[示例清单](catalog.json)中查找对应的键和项目路径。

## 相关项目

[AtomUI](https://github.com/AtomUI/AtomUI) · [编程手册](https://github.com/AtomUI/AtomUIProgrammingBible) · [桌面示例](https://github.com/AtomUI/AtomUIProgrammingBible/tree/release/6.0/samples) · [AgentDocs](https://github.com/AtomUI/AtomUI.AgentDocs) · [Avalonia](https://github.com/AvaloniaUI/Avalonia)

#### 赞助与孵化

感谢通明湖中心为 AtomUI OSS 提供赞助与孵化支持。

<div style="margin-top: 50px">
  <img src="./resources/images/TLAIC.svg" width="400" alt="通明湖中心" />
</div>

#### 社区交流

<div align="center">
    <table>
      <tr>
        <th>Telegram</th>
        <th>WhatsApp</th>
        <th>微信交流群</th>
        <th>QQ 交流群</th>
      </tr>
      <tr>
        <td><img src="resources/images/atomui-telegram.png" width="240" alt="Telegram二维码" /> </td>
        <td><img src="resources/images/atomui-whatsapp.png" width="240" alt="WhatsApp二维码" /> </td>
        <td><img src="resources/images/atomui-wechat.png" width="240" alt="微信交流群二维码" /></td>
        <td><img src="resources/images/atomui-qq.png" width="240" alt="QQ 交流群二维码" /></td>
      </tr>
    </table>
</div>

## 参与贡献

新增或改进示例前请阅读[贡献指南](CONTRIBUTING.md)。[反馈问题](https://github.com/AtomUI/AtomUI.ManualExamples/issues)时，请附上示例键、SDK 版本、浏览器和复现步骤。

## 许可证

本仓库目前没有单独的许可证文件。如需了解示例代码的使用授权，请[联系维护者](https://github.com/AtomUI/AtomUI.ManualExamples/issues)。
