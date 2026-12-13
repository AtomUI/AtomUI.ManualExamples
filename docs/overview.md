# AtomUI 手册示例维护入口

本仓库提供手册中可操作的 Avalonia Browser 示例。每个案例有独立工程和稳定的键。Showcase 从 Git 提交读取清单并构建，DocsKit 在正文中嵌入案例。

| 任务 | 从哪里开始 |
| --- | --- |
| 在浏览器中保存草稿、切换设计语言、复位 | [快速开始](../README.zh-CN.md#快速开始) |
| 新增、改名、移除条目和维护依赖 | [仓库结构与清单](architecture.md) |
| 核对锁文件、封面、下载内容和手册引用 | [发布与在线预览](project-preview-architecture.md) |
| 提交改动 | [贡献指南](../CONTRIBUTING.md) |

## 常用命令

在仓库根目录运行。构建工具版本由 [global.json](../global.json) 锁定。使用 .NET SDK 11.0.100 和 `wasm-tools` 构建 .NET 11 Browser 应用。

```sh
dotnet --version
dotnet workload --version
dotnet workload list
./scripts/verify-repository.sh
./scripts/build-entry.sh Button_SaveCommand
```

校验脚本检查清单、工程、解决方案、字体、源码白名单和构建命令。构建脚本按键对单个工程执行锁定还原和 Release 发布。首次安装工作负载时，在仓库根目录执行 `dotnet workload install wasm-tools`。

## 交付边界

本地运行、后台收录、生成案例包、激活发布快照、文章实际可操作分别验收。示例库维护工程与公开源码范围，手册仓库维护正文、图示与引用。Showcase 管理版本发现、镜像快照、队列、托管和运行会话。仅修改仓库或校验清单不会更新线上内容。
