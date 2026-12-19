# 🏝️ Dynamic Island for Windows

A smooth, interactive overlay for your desktop, inspired by Apple's Dynamic Island. It brings a sleek media widget, notifications, and system alerts to Windows without slowing down your PC.

[Explore the interactive demo and installation guide](https://island-site-phi.vercel.app/)

---

## Screenshots

The mod rendered these previews with sample data. Scroll over the expanded island to switch tabs.

| Media player | Transfers |
| :---: | :---: |
| ![Last Light playing with a sunset cover and playback controls](previews/dashboard-player.png) | ![Three downloads with speeds and progress](previews/dashboard-transfers.png) |

### Clock characters

Right-click the island and choose **Clock character**. The gold inner dot shows the hour and the outer dot shows the minute. **React to clock** adds a short movement each minute and twelve rays on the hour. Your choice is saved across restarts.

| Sky Cat | Aurora Planet |
| :---: | :---: |
| ![Sky Cat with a crescent under a starry sky](previews/idle-sky-cat.png) | ![Aurora Planet with lavender rings and two moons](previews/idle-aurora-planet.png) |

| Astronaut | Black Hole |
| :---: | :---: |
| ![Astronaut with a gold visor in the morning sky](previews/idle-astronaut.png) | ![Black Hole with a luminous tilted disc](previews/idle-black-hole.png) |

### Weather and air quality

Select **Sky** on the weather card for daylight hours and the moon phase.

| Weather | Sun and moon |
| :---: | :---: |
| ![Lisbon temperature and six upcoming forecasts](previews/dashboard-forecast.png) | ![Sunset countdown, moon phase and daylight hours](previews/dashboard-sky.png) |

| Air quality | Calendar |
| :---: | :---: |
| ![Air quality index and particulate levels over 24 hours](previews/dashboard-air-quality.png) | ![December calendar with Wednesday the 16th highlighted](previews/dashboard-calendar.png) |

### Files and devices

| File Tray | Clipboard history |
| :---: | :---: |
| ![Three local items with paste and clear controls](previews/dashboard-file-tray.png) | ![Four recent clipboard entries with timestamps](previews/dashboard-clipboard.png) |

| Hardware Monitor | Bluetooth |
| :---: | :---: |
| ![CPU, RAM, GPU, network and disk readings](previews/dashboard-hardware.png) | ![Headphones, mouse and keyboard with battery levels](previews/dashboard-bluetooth.png) |

### Quick settings, sound and lyrics

| Quick settings | Song Map |
| :---: | :---: |
| ![Quick settings page scrolling through tiles, focus timer, lyrics and file tray](previews/quick-settings.gif) | ![Progress bar split into song parts with a button that jumps to the chorus](previews/song-map.gif) |

| Lyrics that perform | Sound tab |
| :---: | :---: |
| ![Lyric words growing bolder as they are sung](previews/performing-lyrics.gif) | ![Volume sliders for three apps and a row of outputs](previews/sound-tab.gif) |

| Smart audio | Notifications |
| :---: | :---: |
| ![Music turning down for a video and pausing for a call](previews/smart-audio.gif) | ![A message, then a login code with a Copy code button](previews/notifications.gif) |

| While you were away | Touchpad edges |
| :---: | :---: |
| ![Card listing messages, downloads and paused music](previews/away-card.gif) | ![Brightness and volume sliders following a finger on a touchpad](previews/edge-slides.gif) |

![Droplet with download progress leaving and rejoining the pill](previews/liquid-island.gif)

### Privacy indicators

| Camera activity | Microphone activity |
| :---: | :---: |
| ![Green camera indicator for Teams](previews/dashboard-camera.png) | ![Orange microphone indicator for Voice Recorder](previews/dashboard-microphone.png) |

<details>
<summary>Desktop view, live lyrics, themes and backdrop demo</summary>

![Dynamic Island on the Windows desktop](previews/desktop.png)

![Synchronized lyrics](previews/lyrics.png)

![Theme examples](previews/themes.png)

### 🪟 Real Blur & Acrylic Backdrop

<p align="center">
  <video src="https://github.com/devcode90/Dynamic-Island-for-Windows/raw/main/previews/blur.mp4" controls="controls" muted="muted" width="880" style="border-radius: 8px; margin: 10px; max-height: 480px;">
    <a href="https://github.com/devcode90/Dynamic-Island-for-Windows/raw/main/previews/blur.mp4">
      <img src="https://raw.githubusercontent.com/devcode90/Dynamic-Island-for-Windows/main/previews/blur-acrylic.png" alt="Dynamic Island Real Blur & Acrylic Backdrop" width="880" style="border-radius: 8px; margin: 10px;"/>
    </a>
  </video>
</p>

![Microphone mute alert](previews/mic-mute.png)

</details>

---

## ✨ What it does

### Features

[What’s new in version 1.5.0](CHANGELOG.md)

- 🎤 **Live Lyrics:** Switch on "Show lyrics on collapsed island" from the right-click menu to see the current line pan across the pill as it is sung.
- 🎶 **Song Recognition (Shazam):** Use the right-click menu or your own shortcut to identify a song from system audio or the microphone. The island shows the title, artist and available cover art.
- 📖 **Quick Lookup:** Once enabled under Modules, press `Ctrl+Alt+Space` to open a search box right on the island to instantly find definitions or summaries for words and clipboard text.
- 🔀 **Cross-Source Media Switching:** Smoothly swap between active playback controls of multiple media apps simultaneously without opening the apps.
- 💾 **Lyrics Cache:** Fast, local caching of lyrics retrieved from LRCLIB (sending title, artist, album, and duration to look up matching tracks) stored in the mod's storage folder with a tiny disk footprint.
- 📺 **Full-Screen Autohide:** Smart autohide ensures the island stays completely out of your way during full-screen apps, videos, and gaming.
- 🙈 **Instant Hide/Unhide:** Enable the hide/show shortcut to use Ctrl+Alt+D or choose your own combination. The Hide Island command becomes available when the shortcut is registered.
- 🕒 **Expandable Hover Clock:** Hover over the island to instantly expand a sleek clock displaying the current time and date.
- ⏱️ **Built-in Focus Timer:** Stay productive by launching a focus timer anytime simply by right-clicking the island.
- 📶 **Bluetooth Integration:** Get rich notifications showing the connected device's name, battery level, and logo whenever a Bluetooth device connects or disconnects.
- 🎵 **Smooth Media Controls:** Fully overhauled media controls directly from the island. No more lag or bugs—just fluid, instant playback control alongside live album art.
- 🖼️ **Image Clipboard Thumbnails:** Instantly preview a thumbnail of any image you copy to your clipboard. It's highly optimized and adds zero load to your system.
- 🔕 **Do Not Disturb Integration:** Respects Windows notification panel Do Not Disturb mode and displays a status alert when toggled.
- **Microphone:** Click the microphone dot to toggle the default recording device. Windows retains this change after the island closes.
- 🎧 **Bluetooth Devices Tab** lists connected devices from any brand and shows battery levels when Windows reports them.
- **Transfers:** Track downloads, uploads and file copies where Windows exposes progress. Download history and Steam cover searches are optional.
- **Clipboard Tab (opt-in):** Reuse text, pictures and files from today. See local storage details below.
- **File Tray** keeps files within reach. Drag them onto the island or paste a screenshot to save it as a PNG.
- 🌤️ **Living Sky & Air Quality:** The weather card draws a sky for the real conditions (sun, moon phase, clouds, rain, mist) with the next hours, and an Air Quality tab shows the India, US or EU index, each pollutant and the last 24 hours (Open-Meteo).
- 🔋 **Bluetooth Low-Battery Alerts** appear when a device’s battery drops to 20% or 10%.
- **Quick settings:** Right-click for the settings people change most, as pictures, tiles and sliders.
- **Song Map:** The progress bar shows the verse, chorus and bridge. Hover a part to see its first line, or jump to the next chorus.
- **Lyrics that perform:** Words get bolder the louder they are sung, and ad-libs in brackets float away.
- **Sound tab:** A volume slider, mute button and output for every app with sound.
- **Smart audio:** Music steps aside for a video or a call and comes back afterwards.
- **Notifications:** Click one to open its app, or copy a one-time code without saving it to clipboard history.
- **While you were away:** One card after a long lock: messages by app, finished downloads and your paused music.
- **Touchpad edges:** Slide along the left edge for brightness and the right edge for volume.
- **Liquid island:** A download splits off the music pill as a droplet and merges back when it finishes.
- **Song changes:** the pill shows the new song for a moment. Swipe two fingers left or right on the island to skip.
- **Breathe before the chorus** and **Move on the beat:** the pill draws in before each chorus, blooms on its first word and pulses with the tempo.
- **Lock and unlock:** music pauses when the PC locks and plays again when you are back.
- **Internet alerts:** a pill tells you when the connection drops and how long it was out. It reads the status Windows reports and sends nothing.
- **Keep awake for an hour** from the right-click menus.
- **Spotify (optional):** with your own free Spotify Client ID, a heart adds the song to your Liked Songs and a phone button moves the music to your phone. Moving it needs Premium.

**Core Features:**

- 🟢 **Privacy Dots:** See an orange dot when your mic is on and a green dot for your camera.
- 📅 **Dashboards:** Scroll your mouse wheel to easily switch between Media, Calendar, and live Weather (via wttr.in).
- 🔒 **Key Alerts:** Get quick visual popups when you hit Caps Lock or Num Lock.
- 🔋 **Battery & Power:** Fluid animations when you plug in, unplug, or hit low battery.
- 🔌 **USB Status:** Visual alerts whenever you plug in a USB drive.
- 🎢 **360Hz+ Fluid Animations:** Ultra-smooth spring physics with support for high refresh rate monitors (up to 360Hz/500Hz+) with zero idle CPU drain.
- 🖥️ **Windows 11 Style:** Swap to a modern Windows 11 Fluent style.
- 📋 **Text & Notifications:** Instantly preview your text clipboard history or see your latest Windows notifications.
- 🎨 **Themes & Fonts:** Eight curated themes — Obsidian, Graphite, Slate, Nord, Evergreen, Espresso, Plum, and a light Porcelain — switchable from the right-click Theme submenu, or customize your own palette and use custom font families.

---

## Network access

- **Weather** is on by default. At startup and on refresh, wttr.in receives your configured city or estimates your location from your IP address. Disable Weather to stop these requests.
- **Air Quality** is off by default. When enabled, weather refreshes send coordinates rounded to 0.1° to air-quality-api.open-meteo.com up to twice an hour. Disable Air Quality to stop these requests.
- **Song recognition** uses an unofficial Shazam API on request. It sends an audio fingerprint, a timestamp, fixed coordinates (45° N, 2° E) and a fixed Europe/Paris time zone to amp.shazam.com, then fetches artwork only from subdomains of mzstatic.com or shazam.com. Disable Song recognition to turn it off. The request identifies the client as an Android app.
- **Online game covers** are optional. Steam receives game titles inferred from transfers, including torrents, via store.steampowered.com. Artwork comes from shared.akamai.steamstatic.com. Leave online cover searches off to avoid these requests.
- **Lyrics** sends track title, artist, album and duration to lrclib.net when displaying lyrics. Disable lyrics views to stop lookups.
- **More lyrics sources** is off by default. When enabled, the title, artist and length of a song also go to music.163.com (NetEase, unofficial). Leave it off to use LRCLIB only.
- **Spotify Like button and phone playback** are off until you enter a Spotify Client ID and sign in. The island then talks to accounts.spotify.com and api.spotify.com, and loads a cover from i.scdn.co when Windows gives none. Windows encrypts the sign-in for your account. Clear the Client ID to stop these requests.
- **Quick Lookup** sends submitted text to en.wiktionary.org, en.wikipedia.org or api.dictionaryapi.dev. Leave Quick Lookup off to disable it.

## Local data and compatibility

Windows encrypts the optional clipboard history list for your account. Pictures and thumbnails are unencrypted PNG files. Previous days' entries expire within 15 seconds of midnight while running or on next load.

Per-app rates need Windows 11 24H2 or later and a 64-bit Windhawk host such as Windhawk 2.0. In a 32-bit host such as Windhawk 1.7.3 on x64 Windows, Transfers can still use taskbar and file progress. It watches the local Downloads folder for partial files. Coverage varies by app. Transfers also reads local download metadata from supported game and torrent clients. It saves daily byte totals by application path even when finished download history is off. Disable Transfers to stop collection.

## ⚙️ Customization

Tweak the mod easily from the **Windhawk settings panel**:

- **Position:** Place it Top Center, Top Left, Top Right, Bottom Center, Bottom Left, or Bottom Right, with optional separate vertical offsets for the collapsed and expanded states.
- **Scale & Fonts:** Adjust the size scale, scale all island text independently from 70% to 160%, and specify any custom font family with automatic system fallbacks.
- **Shortcuts** are opt-in. Set a key for microphone mute or song recognition, enable the hide/show shortcut or turn on Quick Lookup in Modules. Existing saved shortcuts are preserved.
- **Style:** Choose the classic iPhone Pill look, macOS Notch, or modern Windows 11 style.
- **Themes & Colors:** Choose built-in presets (with matching borders), set custom palette colors, or let album art dynamically tint the island. Hex colors accept an alpha channel (`#RRGGBBAA`) for a translucent island with crisp text.
- **Depth & Material:** Toggle the layered depth shading, the specular glass edge, and the soft drop shadow, and dial the album-art accent bloom from 0 to 200%.
- **Backdrop Material:** Turn on real Windows blur or frosted acrylic behind the island, then set how much of it shows through. Requires Windows 10 1803 or newer (on older builds the island just stays opaque) and Windows' **Transparency effects** turned on, see the note below.
- **Language:** Pick from 12 languages, or let the island follow your Windows display language.
- **Clock & Date:** Choose 12- or 24-hour time, show seconds, promote the date above the time, and set a custom date pattern — CJK forms like `yyyy年MM月dd日` work as typed.
- **File Tray:** The shelf is on by default. Drag files onto the island to park them. Click a row to open it; right-click the island to clear it. Files are only referenced, never copied or moved.
- **Media Exclusions:** Name apps or sites that should never make the island expand on a track change, so short-form video feeds stop popping it open.
- **Windows notification banners** can be disabled under Modules to stop the island from reading Windows toasts. The island's own alerts have separate controls.
- **Media clicks** bring an existing player window forward when one matches. A browser may keep its current tab. If no window matches, the island leaves the player closed.
- **Refresh Rate & Animations:** Match your display's refresh rate (up to 360Hz/500Hz+), select physics styles (Smooth, Default, Bouncy, Snappy), and fine-tune animation speeds.
- **Audio Spectrum & Progress Bar:** Choose the audio visualizer next to the album art (Classic Bars, Pulse Orb, Plasma Thread or Peak Matrix) and the look of the song progress bar (Slim, Wavy, Squiggle or Bar).
- **Track-Change Animations:** Optionally animate the song title, artist, album, cover flip, playback controls and the collapsed pill's cover spin. Off by default, in **Animations & Performance**.
- **Media Pill Clock:** Optionally show the current time on the left of the collapsed media pill, using the same 12/24-hour and seconds settings as the idle clock.
- **Volume & Brightness Flyouts:** Slider banners appear on the island when the system volume or your laptop screen brightness changes. Both can be switched off in **Modules & Features**.
- **Modules & Visibility:** Configure media, dashboards, privacy dots, system flyouts, auto-hide idle behavior, and shortcuts.
- **Notification Permission (for Notifications):** Windows must allow apps to read your notifications. Turn on **Settings → Privacy & security → Notifications → "Let apps access your notifications"**. If this is off, Windows denies the listener and no notification will reach the island no matter how the mod is configured. When notifications still don't show, check the mod's log in Windhawk for a "permission not granted" line. Note: notifications from command-line consoles and terminal hosts (PowerShell, cmd.exe, conhost) are filtered out by default to avoid toast spam from terminal scripts and build jobs.

> [!NOTE]
> **Blur & Acrylic need Windows' Transparency effects.**
>
> Windows does not enable this on every PC by default, and the Blur and Acrylic backdrop will not show without it (you will only see a flat tint instead). Turn it on in **Settings → Personalization → Colors → Transparency effects**. On Windows 11 you can also find it under **Settings → Accessibility → Visual effects → Transparency effects**.
>
> Also make sure **Battery saver** is off, because it disables these effects too. Then pick a material under **Mod Settings → Themes → Backdrop material**. The change applies live, no restart needed.

> [!IMPORTANT]
> **Which right-click settings are saved?**
>
> **Theme** and **shape style** (Pill / Notch / Windows 11) are re-applied from your Windhawk settings every time the mod restarts, so a reboot, a mod update, or disabling and re-enabling the mod will discard whatever you picked from the menu. Set anything you want to keep in the **Mod Settings** tab instead.
>
> Clock character, pin expanded, transparency and expand-on-hover are saved across restarts.

---

## 💬 Let's Chat!

Found a bug? Have a cool feature idea? We want to hear from you! Please drop an issue on our [GitHub Repository](https://github.com/devcode90/Dynamic-Island-for-Windows/issues). Your feedback keeps this mod alive.

---

## Credits

- **[Sarthak Singh (sarthakaksh)](https://github.com/sarthakaksh)**: Major feature overhaul including smoothing animations, strip mode, lyrics for songs, song recognition (Shazam),  quick lookup, Cross-Source Media Switching, the right-click focus timer, hover clock, robust media controls, zero-CPU instant hide shortcut, Bluetooth battery integration, image clipboard thumbnails, and full-screen autohide fixes.
- **[ciizerr](https://github.com/ciizerr)**: Massive thanks for fixing UI alignments, smoothing out the dashboard sizing, and polishing the calendar and weather tabs.
- **[ChrisSch-dev @GitHub](https://github.com/ChrisSch-dev)**: Added album title support, word wrapping for weather descriptions, sleep resume fixes, and various performance/movement stability improvements.
- **[thevioletto @GitHub](https://github.com/thevioletto)**: Added custom font support, Windows Do Not Disturb integration and status alerts, improved album art color extraction, reorganized settings into logical categories, and fixed various UI, media, and theme edge cases.
- **[David Ravelo (DavidRaveloU) @GitHub](https://github.com/DavidRaveloU)**: Added selectable audio spectrum styles with a live frequency analyzer, new progress bar styles, optional track-change animations for the title, cover flip, playback controls and pill cover spin, an optional clock in the collapsed media pill, and a brightness slider flyout.
- **[Retr0dev-jpg @GitHub](https://github.com/Retr0dev-jpg)**: Event-driven volume flyout with animated bar and default device switching, plus a calendar that follows the Windows locale for weekday initials and first day of the week (with a Monday/Sunday override).
- **[youraverageguy-123 @GitHub](https://github.com/youraverageguy-123)** contributed system-wide microphone mute, Bluetooth device and battery monitoring, low-battery alerts, transfer tracking and history, the Clipboard tab, File Tray screenshot support, animated weather, air quality, word-by-word karaoke lyrics, Quick settings, Song Map and performing lyrics, the Sound tab with per-app outputs, Smart audio, the while-you-were-away card, one-time code copying, touchpad edge slides and the original README previews.

---

## 🤝 Contributing

We love community contributions! If you want to add a feature or fix a bug, please follow these strict rules to ensure high-quality updates:

1. **Fork & Branch:** Fork the repository and create your feature branch.
2. **Respect Existing Features:** Do not outright remove or break other people's features unless you have a critical, fully explained reason in your PR. You are highly encouraged to *refine* and *improve* existing features, but destructive changes without discussion will not be accepted.
3. **Credit Yourself:** After completing your feature, add your name and a short summary of your contribution to the **Credits** section in both `README.md` and the top comment block of `dynamic-island-for-windows.wh.cpp`!
4. **Submit a PR:** Push to your fork and submit a Pull Request.

---

## 🛠️ Nerd Stuff

Built with C++23 and deeply integrated with Windows for maximum performance:

- **Direct2D & High Refresh Rate Pacing:** Hardware-accelerated rendering with intelligent 1ms timer resolution and zero-spin frame pacing for buttery smooth animations up to 360Hz/500Hz+.
- **Zero Lag:** Rate-limited polling and efficient system hooks mean it uses almost 0% CPU in the background.

---

## 📜 License

This project uses the [MIT License](LICENSE). Feel free to build on it!
