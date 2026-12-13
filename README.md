<div align="center">

# 🚀 Unity Scene Auto Save

### Never lose scene changes again.

<p align="center">
  <img src="https://your-image-url-here/banner.png" alt="Unity Auto Save Banner" width="100%">
</p>

![Unity](https://img.shields.io/badge/Unity-2021%2B-black?logo=unity)
![C#](https://img.shields.io/badge/C%23-Editor%20Tool-purple?logo=csharp)
![Platform](https://img.shields.io/badge/Platform-Unity%20Editor-blue)
![License](https://img.shields.io/badge/License-MIT-green)

</div>

---

## ✨ Overview

**Unity Scene Auto Save** is a lightweight Unity Editor tool that automatically saves dirty scenes after a configurable delay and before entering Play Mode.

No packages. No setup headaches. Just install and forget.

Perfect for developers who:

✅ Forget to save scenes frequently  
✅ Want protection from crashes  
✅ Switch between testing and editing constantly  
✅ Need a workflow that feels automatic

---

## 🖼 Preview

<p align="center">
  <img src="https://your-image-url-here/settings-window.png" width="700">
</p>

*Simple and clean auto-save settings window.*

---

## 🔥 Features

### ⏱ Auto Save After Delay

Automatically saves modified scenes after a configurable period of inactivity.

```text
Default Delay: 1000ms (1 second)
Range: 100ms - 10000ms
```

---

### 🎮 Save Before Play Mode

Before Unity enters Play Mode, all dirty scenes are saved automatically.

No more:

```text
Edit Scene
↓
Press Play
↓
Crash
↓
Lose Changes 😭
```

---

### ⚡ Lightweight

- Editor Only
- No Runtime Components
- No External Dependencies
- No Packages Required

---

## 📦 Installation

### Step 1

Copy:

```text
UnityAutoSave.cs
```

into:

```text
Assets/Editor/
```

### Step 2

Allow Unity to compile.

### Step 3

Open:

```text
Tools → Auto Save Settings
```

---

## ⚙️ Configuration

| Setting | Description |
|----------|-------------|
| Auto Save After Delay | Automatically saves dirty scenes |
| Delay (milliseconds) | Wait time before auto-save |
| Save Before Play Mode | Saves scenes before entering Play |

Settings are stored using Unity Editor Preferences and remain between sessions.

---

## 🚀 Usage

1. Open your project.
2. Navigate to:

```text
Tools → Auto Save Settings
```

3. Enable:

✅ Auto Save After Delay

4. Set your desired delay.

5. Continue working normally.

The tool will automatically handle the rest.

---

## 🛠 How It Works

The editor listens for scene modifications.

Whenever:

- A scene becomes dirty
- Enough idle time passes

The tool automatically executes:

```csharp
EditorSceneManager.SaveScene(...)
```

before data can be lost.

---

## 📸 Example Workflow

```text
Scene Modified
       ↓
Idle Timer Starts
       ↓
Delay Reached
       ↓
Auto Save Triggered
       ↓
Scene Safely Saved ✅
```

---

## ⚠️ Important Notes

- Only Unity Scenes are saved.
- C# scripts are NOT autosaved.
- New scenes must be manually saved once.
- The script must remain inside an `Editor` folder.

---

## 🧑‍💻 Author

### RixCOD

GitHub: https://github.com/RixCOD

Passionate about creating tools, automation systems, and developer productivity solutions for Unity and beyond.

---

## 🤝 Contributing

Pull requests, issues, and suggestions are always welcome.

If this project helped you, consider giving it a ⭐

---

<div align="center">

### ⭐ Star the repo if it saves you from losing work!

Made with ❤️ by **RixCOD**

</div>