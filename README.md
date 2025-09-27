# Live2D 桌面虚拟助手

一个基于Unity和Live2D技术开发的桌面虚拟助手应用，具备AI对话、语音合成和透明窗口等功能。

## 📋 项目概述

这是一个集成了Live2D虚拟角色的桌面应用程序，用户可以与虚拟角色进行文字对话，并且支持语音合成回复。应用使用透明窗口技术，可以让虚拟角色悬浮在桌面上，不遮挡其他应用程序的使用。

## ✨ 主要功能

- **Live2D角色展示**: 使用Live2D技术展示生动的虚拟角色
- **视线追踪**: 虚拟角色会跟随鼠标光标移动视线
- **AI对话系统**: 集成大语言模型，支持智能对话
- **语音合成**: 将AI回复转换为语音播放
- **透明桌面窗口**: 支持透明背景，悬浮在桌面上
- **配置管理**: 可自定义LLM和TTS服务地址

## 🎮 场景结构

项目包含三个主要场景：

1. **Start.unity** - 启动菜单场景
2. **Game.unity** - 主游戏场景（虚拟助手交互）
3. **Setting.unity** - 设置页面

## 📁 项目结构

```
Assets/
├── Gaming/              # 游戏核心功能
│   ├── DialogSystem.cs  # 对话系统，处理AI交互
│   ├── SimpleJSON.cs    # JSON解析工具
│   └── WavUtility.cs    # WAV音频处理工具
├── Menu/               # 菜单系统
│   └── Menu.cs         # 主菜单控制
├── Setting/            # 设置系统
│   ├── Setting.cs      # 设置界面控制
│   └── GlobalSetting.cs # 全局设置管理
├── Live2D/             # Live2D相关资源
├── Scenes/             # Unity场景文件
├── LookAtTarget.cs     # 视线追踪目标
├── Manage.cs           # 主管理器
├── mycontroller.cs     # Live2D控制器
├── TransparentWindow.cs # 透明窗口实现
└── TransparentWindow2.cs # 透明窗口备用实现
```

## 🛠️ 技术栈

- **Unity 2022.3.x** - 游戏引擎
- **Live2D Cubism SDK** - Live2D角色渲染
- **TextMeshPro** - UI文本渲染
- **C# .NET Framework** - 主要编程语言
- **Windows API** - 透明窗口实现

## 🚀 快速开始

### 环境要求

- Unity 2022.3.x 或更高版本
- Windows 10/11 操作系统
- Live2D Cubism SDK for Unity
- 可访问的LLM API服务
- 可访问的TTS API服务

### 安装步骤

1. **克隆项目**
   ```bash
   git clone [项目地址]
   cd live2d-learn
   ```

2. **打开Unity项目**
   - 启动Unity Hub
   - 点击"打开"选择项目文件夹
   - 等待Unity导入项目资源

3. **配置Live2D**
   - 确保Live2D Cubism SDK已正确导入
   - 检查Live2D模型文件是否完整

4. **配置API服务**
   - 在设置界面配置LLM API地址
   - 配置TTS API地址
   - 确保API服务可正常访问

### 构建运行

1. **开发环境运行**
   - 在Unity中打开Start场景
   - 点击Play按钮开始运行

2. **构建exe文件**
   - File → Build Settings
   - 选择Windows平台
   - 添加所需场景到构建列表
   - 点击Build生成可执行文件

## 🎯 使用说明

### 基本操作

1. **启动应用**: 运行后首先进入启动菜单
2. **开始游戏**: 点击"开始"按钮进入主界面
3. **设置配置**: 点击"设置"配置API服务地址
4. **退出应用**: 点击"退出"或按ESC键退出

### 交互功能

- **视线追踪**: 移动鼠标，Live2D角色会跟随鼠标移动视线
- **文字对话**: 在输入框中输入文字与AI角色对话
- **语音播放**: AI回复会自动转换为语音播放

### 快捷键

- `ESC` - 退出应用程序

## ⚙️ 配置说明

### API配置

在设置界面可以配置以下内容：

- **LLM URL**: 大语言模型API服务地址
- **TTS URL**: 语音合成API服务地址

### 系统配置

项目使用`GlobalSetting`单例管理全局配置，包括：
- API服务地址
- 系统提示词
- 其他运行时参数

## 🔧 开发指南

### 核心组件

1. **DialogSystem**: 处理用户输入和AI响应
2. **TransparentWindow**: 实现透明桌面窗口
3. **LookAtTarget**: 实现Live2D视线追踪
4. **GlobalSetting**: 管理全局配置

### 扩展开发

- 添加新的Live2D动作
- 扩展对话功能
- 添加更多交互方式
- 自定义UI界面

## 📝 API接口

### LLM API格式
项目期望LLM API返回JSON格式响应，包含对话内容。

### TTS API格式
项目期望TTS API返回WAV格式音频数据。

## 🤝 贡献指南

欢迎提交Issue和Pull Request来改进项目！

1. Fork项目
2. 创建特性分支
3. 提交更改
4. 发起Pull Request

## 📄 许可证

本项目遵循MIT许可证。详见[LICENSE](LICENSE)文件。

## 🙏 致谢

- Live2D Inc. 提供的Cubism SDK
- Unity Technologies 提供的游戏引擎
- 开源社区提供的各种工具和库

## 📞 联系方式

如有问题或建议，请通过以下方式联系：

- 项目Issues: [GitHub Issues页面]
- 邮箱: [luckuino@outlook.com]

---

**注意**: 本项目仅供学习和研究使用，请确保遵循相关API服务的使用条款。