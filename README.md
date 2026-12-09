# Google Antigravity (AGY) - Portable Edition (v3.0.0)

A multi-platform, self-contained, USB-portable distribution of the **Google Antigravity CLI (`agy`)** for **Windows**, **macOS**, and **Linux**.

All platforms share the same root `data/` folder, allowing your login credentials, named account profiles, conversations, skills, and settings to persist seamlessly across operating systems on a single USB drive.

---

## Directory Structure (Minimal Root)

```text
AGY-Portable/
├── RUNME.exe               # Windows native launcher (double-click or CLI)
├── RUNME.command           # macOS launcher (Finder double-click or Terminal)
├── RUNME.sh                # Linux launcher (Terminal or file manager)
├── core/                   # Internal platform scripts, binaries, and updaters
│   ├── win/
│   │   ├── agy.cmd
│   │   ├── accounts.ps1    # Windows Credential Manager vault manager (CredRead/Write/Delete)
│   │   ├── updater.ps1
│   │   ├── RUNME.cs        # Source for RUNME.exe
│   │   └── bin/agy.exe     # Windows CLI binary (ignored by git)
│   ├── mac/bin/agy         # macOS CLI binary (ignored by git)
│   └── linux/bin/agy       # Linux CLI binary (ignored by git)
├── data/                   # Shared portable storage (ignored by git)
│   ├── accounts/           # Named account profiles (credential.json + token + .active)
│   ├── home/.gemini/       # Shared OAuth tokens, SQLite DBs, conversations, skills
│   └── AppData/            # Local and roaming caches
├── LICENSE
└── README.md
```

---

## Quick Start

| Operating System | Launcher |
|:---|:---|
| **Windows** | Double-click `RUNME.exe` (or run `RUNME.exe [args]` in CMD/PowerShell) |
| **macOS** | Double-click `RUNME.command` (or run `./RUNME.command [args]` in Terminal) |
| **Linux** | Run `./RUNME.sh [args]` |

### Auth-Gated Menu & Automatic Login Capture
1. **First run (not signed in)**: Launch options are hidden until credentials exist—`[1] Sign In via Browser (/login)` is the primary action.
2. **Automatic capture**: As soon as `/login` finishes, AGY-Portable automatically captures your login into `data/accounts/default/` (both the Windows Credential Manager vault blob `credential.json` and the portable `token` file).
3. **Unlocked menu**: Once signed in, the menu unlocks **Launch AGY (Safe)**, **Launch AGY (Danger / Auto-Approve)**, and **Manage / Add Accounts**.

---

## Unified Command Reference

Replace `<launcher>` with `RUNME.exe`, `./RUNME.command`, or `./RUNME.sh`:

| Command | Action |
|:---|:---|
| `<launcher>` | Open the interactive menu (auth-gated) |
| `<launcher> /help` | Display command reference |
| `<launcher> /danger` | Launch with `--dangerously-skip-permissions` |
| `<launcher> /download` | Download official AGY binary from Google |
| `<launcher> /update` | Check for updates (GitHub scripts and/or Google CLI) |
| `<launcher> /status` | Display binary readiness, vault/OAuth status, and active account |
| `<launcher> /login` | Sign in via Google OAuth and auto-capture into the active/default profile |
| `<launcher> /import [name]` | Import host machine credentials (`~/.gemini`) as a USB account |
| `<launcher> /export` | Export USB credentials to host machine (`~/.gemini`) |
| `<launcher> /clear` | Sign out (clears Windows Credential Manager `gemini:antigravity` + portable tokens; saved profiles kept) |
| `<launcher> /clear all` | Wipe active login AND all saved accounts for safe lending |
| `<launcher> /account list` | List saved accounts (`*` marks active) |
| `<launcher> /account use <name>` | Switch active account (instant swap, no re-login) |
| `<launcher> /account add <name>` | Automated flow: snapshots active vault, clears login, opens browser login, captures `<name>` (or rolls back on cancel) |
| `<launcher> /account save <name>` | Save current login as `<name>` |
| `<launcher> /account status` | Show currently signed-in account |
| `<launcher> /account remove <name>` | Delete an inactive saved account |
| `<launcher> /account rename <old> <new>` | Rename a saved account |
| `<launcher> /shell` | Open an isolated shell with portable paths preconfigured |

### Direct CLI Pass-Through

```bash
RUNME.exe models
RUNME.exe -p "Explain relativity in one sentence"
RUNME.exe --version
```

---

## Credits & Acknowledgments
- **lbjlaq/Antigravity-Manager** (`github.com/lbjlaq/Antigravity-Manager`): CloudCode `fetchAvailableModels` live quota endpoint discovery and OAuth refresh patterns.
- **Draculabo/AntigravityManager** (`github.com/Draculabo/AntigravityManager`): Independent model-family quota buckets (merged Gemini vs Claude) and account affinity architecture.

---

## Ecosystem & You May Also Be Interested In

These are independent products that layer cleanly on top of each other:

- **[AGY-Portable](https://github.com/r0bledas/AGY-Portable)** *(this repo)* — Portable multi-OS AGY CLI runtime & multi-account vault manager (`RUNME.exe` / `RUNME.command` / `RUNME.sh`).
- **[WAHA-AGY-Bridge](https://github.com/r0bledas/WAHA-AGY-Bridge)** — Built on top of AGY-Portable; 24/7 WhatsApp AI bridge with warm worker pool, live 2-bucket quota auto-rotation, Tunnel SSH, and zero-rate Web Engine.
- **[WaHarness](https://github.com/r0bledas/WaHarness)** — Built on top of WAHA-AGY-Bridge; native macOS SwiftUI app + OpenCode-style terminal TUI client over zero-rated WhatsApp.
- **[WAHA-SSH](https://github.com/r0bledas/WAHA-SSH)** *(standalone edition)* — A stripped-down, zero-AI Tunnel SSH-over-WhatsApp utility for remote shell access over zero-rated mobile data (while full Tunnel SSH remains built into WAHA-AGY-Bridge & WaHarness).
