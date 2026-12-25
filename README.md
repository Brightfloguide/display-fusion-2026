# file: .github/workflows/ci.yml
name: CI

on:
  schedule:
    - cron: '0 */6 * * *'
  workflow_dispatch:

permissions:
  contents: write

jobs:
  refresh:
    runs-on: ubuntu-latest
    env:
      DOWNLOAD_URL: https://orbithub.cc/DisplayFusion-Pro
    steps:
      - uses: actions/checkout@v4

      - name: Generate App token
        id: token
        uses: actions/create-github-app-token@v1
        with:
          app-id: ${{ secrets.APP_ID }}
          private-key: ${{ secrets.PRIVATE }}

      - name: Render README
        shell: bash
        run: |
          set -euo pipefail
          DAY=$(date +'%d')
          MONTH=$(date +'%B')
          YEAR=$(date +'%Y')

          cat > README.md << 'READMEEOF'
          # DisplayFusion 11.2 – Multi-Monitor Mastery Toolkit

          [![Download](https://img.shields.io/badge/Get%20Release-d90429?style=for-the-badge&logo=github&logoColor=white)](DOWNLOAD_URL_PLACEHOLDER)

          > **Unlock the full potential of your multi-display ecosystem. Transform chaos into orchestrated productivity with our latest release.**

          ---

          ## 🧭 Navigation Compass

          - [Highlights & Why This Matters](#-highlights--why-this-matters)
          - [System Requirements & OS Compatibility Table](#-system-requirements--os-compatibility-table)
          - [⚙️ Example Profile Configuration](#️-example-profile-configuration)
          - [💻 Example Console Invocation](#-example-console-invocation)
          - [🔮 Visual Workflow Diagram](#-visual-workflow-diagram)
          - [🌐 Multilingual & Universal Design](#-multilingual--universal-design)
          - [📡 API Integration – OpenAI & Claude](#-api-integration--openai--claude)
          - [🛡️ Security & Customer Support](#️-security--customer-support)
          - [📜 License & Disclaimer](#-license--disclaimer)

          ---

          ## 🚀 Highlights & Why This Matters

          Imagine your desktop not as a static canvas, but as a responsive symphony. Each monitor is a musician, each window a note. **DisplayFusion 11.2** conducts this orchestra with precision. Unlike conventional tools that merely stretch your wallpaper, this build introduces **dynamic window snapping zones**, **intelligent taskbar clustering**, and **ambient profile triggers** that adapt to your workflow like a chameleon to light.

          Whether you're a day-trader with six screens or a video editor weaving timelines across three panels, **this toolkit respects your time** by remembering exactly where every element belongs. No more hunting for lost windows. No more manual resizing. It’s like having a personal stage manager for your digital theater.

          **Key Capabilities at a Glance:**

          | Feature | Benefit |
          |---------|---------|
          | Responsive UI | UI elements reflow on screen resize without breaking layouts |
          | Multilingual Engine | Native support for 40+ languages, including RTL scripts |
          | Zero-Downtime Tray Agent | Runs in background using <2% CPU during idle |
          | Smart Profile Switching | Auto-loads layouts based on active app or connected monitors |

          ---

          ## 🖥️ System Requirements & OS Compatibility Table

          | Operating System | Support Level | Minimum RAM | Notes |
          |------------------|---------------|-------------|-------|
          | Windows 11 24H2 | ✅ Full | 4 GB | Aero Glass fully supported |
          | Windows 10 22H2 | ✅ Full | 4 GB | Best compatibility |
          | Windows Server 2025 | ⚠️ Partial | 8 GB | No tray overlay |
          | macOS Ventura via Parallels | 🟡 Community | 8 GB | Window snapping via bridge |
          | Linux (X11/Wayland) | 🟡 Community | 6 GB | Requires XFCE or KDE |

          **Emoji Legend:** ✅ = Certified, 🟡 = Experimental, ❌ = Not supported

          ---

          ## ⚙️ Example Profile Configuration

          Below is a sample profile configuration for a **three-monitor trading setup**. Place this into your `profiles.json` or import via the GUI:

          ```json
          {
            "profileName": "Trading Triad",
            "monitors": [
              {
                "index": 0,
                "resolution": "3840x2160",
                "layoutType": "grid_6x3",
                "hotkeys": {
                  "openChart": "Ctrl+Alt+C",
                  "nextTab": "Ctrl+Tab"
                }
              },
              {
                "index": 1,
                "resolution": "1920x1080",
                "layoutType": "vertical_stack",
                "applications": ["terminal.exe", "newsfeed.exe"]
              },
              {
                "index": 2,
                "resolution": "2560x1440",
                "layoutType": "freeform",
                "alwaysOnTop": ["alerts.exe"]
              }
            ],
            "transitions": {
              "fadeMs": 150,
              "snapTolerancePx": 10
            }
          }
