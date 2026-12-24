# VRCFT to VaM

**Real-time facial tracking from VRCFaceTracking to Virt-A-Mate via OSC.**

将 VRCFaceTracking 的面部追踪数据实时传输到 Virt-A-Mate，让 VaM 角色拥有更加自然、生动的面部表情。

---

## 🇨🇳 中文介绍

### 项目简介

VRCFT to VaM 是一个用于连接 **VRCFaceTracking（VRCFT）** 和 **Virt-A-Mate（VaM）** 的插件。

项目通过 **OSC（Open Sound Control）协议** 接收和传输 VRCFT 的面部追踪数据，使 VaM 能够获取实时面部表情信息，并将其应用于角色的面部动画。

目标是让 VRCFT 的面部追踪能力能够在 VaM 中得到充分利用，带来更加自然、流畅和真实的角色表情表现。

### ✨ 主要功能

- **OSC 数据传输**：通过 OSC 协议接收 VRCFT 面部追踪数据。
- **实时面部追踪**：将面部追踪数据传入 VaM。
- **表情驱动**：让 VaM 角色能够根据面部追踪数据表现相应的表情。
- **扩展性**：为 VaM 提供更多面部追踪和表情控制的可能性。

### 📦 安装与使用

1. 前往 GitHub Releases 下载最新版本。
2. 将插件按照对应的安装说明部署到 VaM。
3. 确保 VRCFaceTracking 已正常运行，并启用 OSC 数据输出。
4. 配置 OSC 通信参数，确保发送端与接收端能够正常通信。
5. 启动插件，开始使用面部追踪功能。

### 🔗 相关项目

- [VRCFaceTracking](https://github.com/benaclejames/VRCFaceTracking)
- [Virt-A-Mate](https://www.vrwaregroup.com/)

### ⚠️ 注意事项

- 请确保 VRCFT 与 VaM 之间的 OSC 通信正常。
- 具体配置方式请参考项目后续文档。
- 本项目仍在开发中，功能和兼容性可能随版本更新而变化。

---

## 🇺🇸 English

### Introduction

VRCFT to VaM is a plugin that connects **VRCFaceTracking (VRCFT)** with **Virt-A-Mate (VaM)**.

Using the **OSC (Open Sound Control) protocol**, the plugin receives facial tracking data from VRCFT and makes it available to VaM for real-time facial animation.

The goal is to bring VRCFT's facial tracking capabilities into VaM, enabling more natural, fluid, and expressive character animations.

### ✨ Features

- **OSC Communication** – Receives facial tracking data from VRCFT via OSC.
- **Real-time Tracking** – Transfers facial tracking data into VaM.
- **Expression-driven Animation** – Allows VaM characters to respond to tracked facial expressions.
- **Extensibility** – Opens up more possibilities for facial tracking and expression control in VaM.

### 📦 Installation & Usage

1. Download the latest release from GitHub Releases.
2. Install the plugin into VaM according to the installation instructions.
3. Make sure VRCFaceTracking is running and OSC output is enabled.
4. Configure the OSC communication settings to ensure the sender and receiver can communicate.
5. Launch the plugin and start using facial tracking.

### 🔗 Related Projects

- [VRCFaceTracking](https://github.com/benaclejames/VRCFaceTracking)
- [Virt-A-Mate](https://www.vrwaregroup.com/)

### ⚠️ Notes

- Make sure OSC communication between VRCFT and VaM is configured correctly.
- Refer to the project documentation for detailed configuration instructions.
- This project is under active development. Features and compatibility may change in future releases.

---

**VRCFT × VaM — Bringing facial tracking to life.** ❤️
