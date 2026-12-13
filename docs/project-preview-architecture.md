# 发布与在线预览

## 定位案例

DocsKit 负责正文，Showcase 负责案例。Markdown 在独立块中引用已发布的案例。下面是保存命令的写法。

```html
<case-preview version="release/6.0" library="AtomUIManualExamples" key="Button_SaveCommand" height="400" source="true" />
```

| 字段 | 取值 |
| --- | --- |
| version | 原始 Git ref。当前维护线用 `release/6.0`。站点种子将其映射到 URL 段 `6.0-snapshot`，实际值以目标站点为准。 |
| library | 根清单的 libraryKey。 |
| key | 根清单中区分大小写的稳定条目键。 |
| height | 可省略，范围 120–1200。仅覆盖本次引用的基线高度。 |
| source | 默认 true。设为 false 隐藏面板，已公开的文件仍可访问。 |

围栏内的标签只作为代码展示。即使演示暂时不可用，正文也应保留必要代码和操作结果。

## 从源码到快照

1. WebOS 按库同步 Git，Worker 解析各 ref 对应提交的清单。检查目标版本、提交、目录状态及目标键。同步成功仍可能伴随个别版本清单无效。
2. 构建草稿固定来源，提交时绑定清单与已验证的 Builder 快照。Worker 在只读的源码目录上按条目还原和发布。当前 Builder 使用 SDK 11、目标 .NET 11、`wasm-tools`。已有锁文件会复制到构建目录后锁定还原。
3. 每个成功条目输出一个独立的 CaseBundle。Worker 校验并打包，发布服务核对制品后替换该版本的活动快照。真实发布和本地演练应使用不同的交付目标。

| 构建范围 | 对当前版本的影响 |
| --- | --- |
| Full | 覆盖当前清单全部案例。无快照时首次必须 Full，首次激活会公开。移除旧案例或整体更换构建工具链时核对全量结果。 |
| Selection | 要求已有快照。更新指定键，保留旧快照中的未选案例。已下线的版本重建后仍保持隐藏。 |

每个版本只有一个活动快照。分支可以前进，旧文章引用相同 ref 时会读到后来激活的内容。回溯时记录提交、目录哈希、镜像摘要、版本清单哈希和相关案例的制品哈希。

## 案例包

```text
{entryKey}/
├── runtime/index.html
├── runtime/_framework/
├── metadata.json
├── preview/light.webp
├── preview/dark.webp
├── source.json
└── source.zip
```

运行目录还包括脚本、样式、资源和程序集。页面须能从内容寻址的子目录启动。保存案例等教学场景有意固定亮色，可以使用相同的明暗封面。支持深色的案例要核对主题切换效果。截图应显示实际控件，不能只检查扩展名或文件是否存在。

源码 JSON 和下载 ZIP 都严格按 `catalog.json` 的 `source.files` 生成。获取完整可运行工程时检出对应提交，保留仓库根目录的 SDK 配置和构建设置。评估容量以交付 ZIP 总量为准，默认单请求 512 MiB、单任务 4 GiB，实际值由部署配置决定。

## 在手册中验证

阅读器解析独立块，在接近视口时请求 `POST /api/public/showcase/resolve`。核对返回的定位、可用状态、最小尺寸、源码链接和 `runtime.canLaunch`。HTTP 200 仍可能返回 Unavailable。页面可以自动调用 `POST /api/public/showcase/launch`，通过会话 URL 在独立 iframe 中加载应用。打开源码面板时按需读取 JSON。

- 在与目标站点一致的静态服务器上检查 HTML、CSS、JavaScript、WASM 类型和模块加载。iframe 使用 `allow-scripts`。独立运行正常仍需检查嵌入。
- 确认加载提示消失，点击 Save draft 后看到 Saved: 1，切换 Shadcn 并再次保存得到 Saved: 2，Reset 回到 0。离页再返回，确认旧实例已释放且新案例可用。
- 核对源码主文件、顺序和 ZIP 内容。检查实际文章宽度、提示区域和滚动行为。任一环节失败，按提交、清单、构建、静态资源、公开解析、iframe 和交互逐层定位。

平台实现以 AtomIdeaCMS 的 Showcase 模块为准。仓库维护规范见 [工程与清单](architecture.md)。
