# GitIgnore.Cli

> Interactive `.gitignore` generator CLI powered by [Spectre.Console](https://spectreconsole.net/).

[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](https://opensource.org/licenses/MIT)
[![.NET](https://img.shields.io/badge/.NET-10.0-blueviolet.svg)](https://dotnet.microsoft.com/)

**GitIgnore.Cli** 是一个跨平台的 .NET 命令行工具，帮助你快速生成 `.gitignore` 文件。内置 **160+** 模板（来自 [github/gitignore](https://github.com/github/gitignore)），支持交互式多选和增量追加，告别手动拼接 `.gitignore` 的繁琐。

---

## ✨ 功能特性

- 🎨 **交互式选择** — 精美的多选菜单，无需记忆模板名称
- 📦 **160+ 内置模板** — 覆盖主流语言、框架、IDE 和操作系统
- 🔍 **模板浏览** — `list` 命令一览所有可用模板
- ➕ **增量追加** — `add` 命令向已有 `.gitignore` 添加规则，自动去重
- ⚡ **基于 .NET 10.0** — 跨平台运行，高性能
- 🛠️ **全局工具** — 安装一次，在任何目录使用

---

## 📥 安装

### 方式一：作为 .NET 全局工具安装（推荐）

```bash
dotnet tool install --global GitIgnore.Cli
```

安装后，`gitignore` 命令即可全局使用：

```bash
gitignore gen
```

### 方式二：从源码构建

```bash
git clone https://github.com/AndyFree96/gitignore.cli.git
cd gitignore.cli/GitIgnore.Cli
dotnet pack -c Release
dotnet tool install --global --add-source ./nupkg GitIgnore.Cli
```

---

## 🚀 快速开始

### 生成 `.gitignore`

在项目根目录运行，交互式选择你需要的模板：

```bash
gitignore gen
```

你会看到一个漂亮的多选菜单，用方向键和空格选择模板，回车确认：

```
选择模板
  [ ] C++
  [x] C#
  [ ] Java
  [x] VisualStudio
  [ ] Node
  ...
```

你也可以直接指定模板名称，跳过交互步骤：

```bash
# 单个模板
gitignore gen CSharp

# 多个模板
gitignore gen CSharp VisualStudio Dotnet

# 指定输出路径
gitignore gen CSharp -o ./src/.gitignore

# 强制覆盖已有文件
gitignore gen CSharp -f
```

### 查看可用模板

```bash
gitignore list
```

输出一个美观的表格，列出所有 160+ 模板的名称和描述。

### 向已有 `.gitignore` 追加规则

```bash
# 交互式选择要追加的模板
gitignore add

# 指定模板名称
gitignore add Unity VisualStudio

# 指定目标文件
gitignore add macOS -f ./project/.gitignore
```

`add` 命令会自动去重，不会添加已存在的规则行。

---

## 📋 命令参考

| 命令 | 说明 | 示例 |
|------|------|------|
| `gen` | 生成 `.gitignore` 文件 | `gitignore gen CSharp Dotnet -o .gitignore` |
| `add` | 向已有 `.gitignore` 追加规则 | `gitignore add Unity -f ./src/.gitignore` |
| `list` | 列出所有可用模板 | `gitignore list` |

### `gen` 命令参数

| 参数 | 说明 | 默认值 |
|------|------|--------|
| `[templates]` | 模板名称列表（可指定多个，用空格分隔） | 交互式选择 |
| `-o, --output` | 输出文件路径 | `.gitignore` |
| `-f, --force` | 覆盖已存在文件，不询问确认 | `false` |

### `add` 命令参数

| 参数 | 说明 | 默认值 |
|------|------|--------|
| `[templates]` | 模板名称列表 | 交互式选择 |
| `-f, --file` | 目标 `.gitignore` 文件路径 | `.gitignore` |

---

## 📦 内置模板

项目内置 **160 个** `.gitignore` 模板，源自 [github/gitignore](https://github.com/github/gitignore) 官方仓库。

部分模板一览：

`Actionscript` `Ada` `Android` `Angular` `Ballerina` `C` `C++` `CakePHP` `Clojure` `CMake` `CodeIgniter` `Composer` `CraftCMS` `CUDA` `D` `Dart` `Delphi` `Dotnet` `Drupal` `Elixir` `Elm` `Erlang` `Flutter` `Go` `Gradle` `Haskell` `Java` `Jekyll` `Kotlin` `Laravel` `Lua` `macOS` `Maven` `NextJS` `Node` `Objective-C` `Perl` `Python` `Qt` `R` `Rails` `React` `Rust` `Sass` `Scala` `Swift` `Symfony` `Terraform` `Unity` `UnrealEngine` `VBA` `VisualStudio` `WordPress` `Xojo` `Yeoman` `Zig`

> 使用 `gitignore list` 查看完整列表。

---

## 🏗️ 技术栈

- **.NET 10.0** — 运行时
- **[Spectre.Console](https://spectreconsole.net/)** — 终端 UI 框架（多彩输出、多选菜单、表格渲染）
- **[Spectre.Console.Cli](https://spectreconsole.net/cli/)** — 命令行解析与命令定义
- **[Microsoft.Extensions.DependencyInjection](https://learn.microsoft.com/dotnet/core/extensions/dependency-injection)** — 依赖注入

### 项目结构

```
GitIgnore.Cli/
├── Commands/
│   ├── GenCommand.cs       # gen 命令：生成 .gitignore
│   ├── AddCommand.cs       # add 命令：增量追加规则
│   └── ListCommand.cs      # list 命令：列出模板
├── Helpers/
│   └── FileHelper.cs       # 文件写入辅助（覆盖确认）
├── Models/
│   └── TemplateInfo.cs     # 模板信息模型
├── Services/
│   ├── ITemplateProvider.cs          # 模板提供者接口
│   ├── LocalTemplateProvider.cs      # 本地模板加载实现
│   ├── IGitignoreGenerator.cs        # .gitignore 生成器接口
│   └── GitignoreGenerator.cs         # .gitignore 生成/合并实现
├── Templates/              # 160+ .gitignore 模板文件
├── Program.cs              # 入口 & DI 配置
└── TypeRegistrar.cs        # Spectre.Console.Cli DI 适配
```

---

## 🤝 贡献

欢迎提交 Issue 和 Pull Request！

### 添加新模板

`.gitignore` 模板源自 [github/gitignore](https://github.com/github/gitignore)。如果你需要新增或更新模板：

1. 从 [github/gitignore](https://github.com/github/gitignore) 下载最新的 `.gitignore` 文件
2. 放入 `GitIgnore.Cli/Templates/` 目录
3. 文件命名遵循 `<模板名>.gitignore` 格式
4. 提交 PR

### 开发环境

- [.NET 10.0 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)

```bash
git clone https://github.com/AndyFree96/gitignore.cli.git
cd gitignore.cli/GitIgnore.Cli
dotnet run -- gen CSharp
```

---

## 📄 许可证

本项目代码采用 [MIT](LICENSE) 许可证。

模板文件来自 [github/gitignore](https://github.com/github/gitignore)，遵循 [CC0-1.0](https://creativecommons.org/publicdomain/zero/1.0/) 许可证。

---

## 🙏 致谢

- [github/gitignore](https://github.com/github/gitignore) — 提供所有 `.gitignore` 模板
- [Spectre.Console](https://github.com/spectreconsole/spectre.console) — 惊艳的 .NET 终端 UI 库
