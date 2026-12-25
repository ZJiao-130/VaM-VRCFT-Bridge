![VRCFT to VaM · Real-time expressions and gaze via OSC](bridge.svg)

<p align="center">
  <strong><a href="https://github.com/ZJiao-130/VaM-VRCFT-Bridge/releases/download/vam%26vrcft/Custom.zip">↓ 下载插件 · Download v1.2</a></strong>　 ·　 <a href="#快速安装">快速安装</a>　 ·　 <a href="#english">English</a>　 ·　 <a href="https://github.com/ZJiao-130/VaM-VRCFT-Bridge/releases">Releases</a>
</p>

**VRCFT to VaM** 将你的眨眼、微笑和嘴型实时同步到 Virt-A-Mate 1.x 人物。通过 [VRCFaceTracking](https://github.com/benaclejames/VRCFaceTracking) 接入头显或摄像头，使用本机 OSC 通信，无需启动 VRChat。

## 快速安装

1. **安装插件**　解压上方的 `Custom.zip`，将 `Custom` 文件夹合并到 `VaM.exe` 所在目录。更新已有安装时，在插件栏点 **Reload**。
2. **连接设备**　启动 VRCFT，按[设备指南](https://docs.vrcft.io/) 启用对应模块，确认追踪已激活。检查下表中的 OSC 设置。
3. **加载人物插件**　在一个 Person 上选择 **Plugins → Add Plugin → Select File**，加载 `Custom/Scripts/VRCFTBridge/VRCFTBridge.cs`。
4. **验证动作**　打开 **Custom UI → Test face**。四秒自测结束后，试着张嘴、眨眼。面板显示 **LIVE** 且 **Jaw** 和 **Blink L** 随动作变化，就说明数据已经传入。

| VRCFT 目标地址 · Host | 输出 · Send | 输入 · Receive |
| :---: | :---: | :---: |
| `127.0.0.1` | `9000` → VaM | `9001` ← VaM |

## 表情与控制

| 想调整的效果 | 在 Custom UI 中操作 |
| --- | --- |
| 眉眼与嘴型 | **Expression gain** 调幅度，**Response** 调响应速度。可分别关闭眉眼或下半脸追踪。 |
| 视线 | 打开 **Drive eye target**，用 **Gaze range** 调整范围。若方向相反，反转对应的 X 或 Y 轴。 |
| 伸舌与弯曲 | 开启 **Lower face**，点 **Test tongue** 自测。**Tip bend** 控制弯曲幅度，**Auto bend** 设为 0 可关闭模拟弯曲。 |

<details>
<summary><strong>常见问题 · 收不到数据、表情缺失或舌头不动</strong></summary>

- **Waiting for v2 floats**　检查设备模块和端口，开启 **Request VRCFT full output**，再点 **Reconnect**。该选项会影响其他 VRCFT 客户端。
- **Port unavailable**　关闭占用 9000 端口的 VRChat 或其他接收器，确保场景中只加载了一份插件。
- **LIVE 但部分表情不动**　检查 **Missing**，换人物后点 **Rescan morphs**。部分表情需要另装 `Jackaroo.JarModularExpressions.2.var`。暂停控制同一部位的其他插件。
- **舌头自测正常，但真人动作无效**　自测绕过追踪设备。观察 **Out** 和 **Arch** 是否变化，设备和模块决定了可用的动作范围。

</details>

## English

**VRCFT to VaM** streams facial expressions from VRCFaceTracking to a Virt-A-Mate 1.x Person over local OSC. Use a headset or webcam with a compatible [VRCFT module](https://docs.vrcft.io/). VRChat can stay closed.

1. [Download Custom.zip](https://github.com/ZJiao-130/VaM-VRCFT-Bridge/releases/download/vam%26vrcft/Custom.zip) and merge its **Custom** folder into the directory containing **VaM.exe**.
2. Start VRCFT and confirm tracking is active. Set the host to **127.0.0.1**, **Send** to **9000** and **Receive** to **9001**.
3. On one Person, open **Plugins → Add Plugin → Select File** and load `Custom/Scripts/VRCFTBridge/VRCFTBridge.cs`.
4. Run **Custom UI → Test face**. After the test, check for **LIVE** and watch **Jaw** and **Blink L** change as you move.

<details>
<summary><strong>Controls and troubleshooting</strong></summary>

- **Gaze** is optional. Enable **Drive eye target** and disable other controllers that move the same target.
- **Test tongue** checks the character without sensor input. Set **Auto bend** to zero to use only tracked bend data.
- **No data** — free UDP port 9000, enable **Request VRCFT full output** and click **Reconnect**. This request can affect other VRCFT clients.
- **Missing expressions** — click **Rescan morphs** after changing looks. Some expressions use the optional `Jackaroo.JarModularExpressions.2.var` package. Available channels depend on your tracking module.

</details>

---

[Plugin source](Custom/Scripts/VRCFTBridge/VRCFTBridge.cs) · [VRCFaceTracking](https://github.com/benaclejames/VRCFaceTracking) · [Virt-A-Mate](https://www.vrwaregroup.com/)
