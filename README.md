[marketplace]: <https://marketplace.visualstudio.com/items?itemName=MadsKristensen.ConsoleRunner>
[vsixgallery]: <http://vsixgallery.com/extension/CodeRunner.c4709ab7-dc50-46f9-9e08-e4a498535ad8/>
[repo]: <https://github.com/madskristensen/ConsoleRunner>

# Console Runner for Visual Studio

[![Build](https://github.com/madskristensen/ConsoleRunner/actions/workflows/build.yaml/badge.svg)](https://github.com/madskristensen/ConsoleRunner/actions/workflows/build.yaml)
![GitHub Sponsors](https://img.shields.io/github/sponsors/madskristensen)

Download this extension from the [Visual Studio Marketplace][marketplace]
or get the [CI build][vsixgallery].

--------------------------------------

**Run your scripts and executables with a single click.** Console Runner adds a context menu command to Solution Explorer that lets you quickly execute batch files, PowerShell scripts, and executables directly from Visual Studio.

## ✨ Key Features

- **Execute batch files** — Run `.cmd` and `.bat` files in a new command prompt window
- **Execute PowerShell scripts** — Run `.ps1` files in a new PowerShell window with execution policy bypassed
- **Execute programs** — Run `.exe` files directly
- **Smart working directory** — All scripts execute from their containing folder
- **Context-aware** — Command only appears when you select a supported file type

**Supported file types:** `.cmd`, `.bat`, `.ps1`, `.exe`

## How to Use

1. Right-click any `.cmd`, `.bat`, `.ps1`, or `.exe` file in Solution Explorer
2. Select **Execute File** from the context menu
3. The file will run in a new terminal window with the correct working directory

Batch files and PowerShell scripts will keep the terminal window open after execution, so you can see the output and any errors.

## Why Console Runner?

If you work with scripts or utilities in your solution, you know the friction:

- **Context switching** – Opening a separate terminal and navigating to the script location
- **Remembering paths** – Typing out the full path to run an executable
- **Extra steps** – Setting execution policies or working directories manually

Console Runner removes all of these barriers, giving you instant execution right from Solution Explorer.

## Use Cases

- **Build scripts** – Quickly run custom build or deployment batch files
- **DevOps automation** – Execute PowerShell scripts for provisioning or cleanup
- **Utility programs** – Run helper executables without leaving Visual Studio
- **Testing scripts** – Try out command-line tools that are part of your solution

## Requirements

- Visual Studio 2022 (version 17.0 or later)
- Windows operating system

## How can I help?

If you enjoy using the extension, please give it a ★★★★★ rating on the [Visual Studio Marketplace][marketplace].

Should you encounter bugs or have feature requests, head over to the [GitHub repo][repo] to open an issue if one doesn't already exist.

Pull requests are also very welcome, as I can't always get around to fixing all bugs myself. This is a personal passion project, so my time is limited.

Another way to help out is to [sponsor me on GitHub](https://github.com/sponsors/madskristensen).
