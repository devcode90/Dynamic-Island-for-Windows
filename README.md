# 🏝️ Dynamic Island for Windows

A smooth, interactive overlay for your desktop, inspired by Apple's Dynamic Island. It brings your music, notifications, downloads and phone to one island at the top of the screen, without slowing down your PC.

![A song with its lyrics, a photo dropped on the island and sent to a phone, photos coming back, Quick settings and the weather](previews/demo.gif)

[Explore the interactive demo and installation guide](https://island-site-phi.vercel.app/) · [What's new](CHANGELOG.md)

The mod drew every picture here itself, with made-up songs, files and messages. The mouse pointer, touchpad, lock screen and phone beside the island are illustrations.

## Contents

- [Getting started](#getting-started)
- [Music and lyrics](#music-and-lyrics)
- [Sound](#sound)
- [Island Drop: your phone and your PC](#island-drop-your-phone-and-your-pc)
- [Files, clipboard and downloads](#files-clipboard-and-downloads)
- [Weather, air quality and calendar](#weather-air-quality-and-calendar)
- [Everyday](#everyday)
- [Clock characters](#clock-characters)
- [Everything else](#everything-else)
- [Network access](#network-access) and [local data](#local-data-and-compatibility)
- [Customization](#️-customization)
- [Credits](#credits)

---

## Getting started

1. Install [Windhawk](https://windhawk.net) and open it.
2. Search for **Dynamic Island for Windows** and click **Install**. The island appears at the top of the screen.

| To do this | Do this |
| :--- | :--- |
| Open the island | Hover over it |
| Switch tabs | Scroll over the open island, or click a dot on its right edge |
| Quick settings | Right-click the island |
| The classic menu, with every command | **Shift** + right-click, or **Classic menu** in Quick settings |
| Previous or next song | Swipe two fingers left or right on the island |
| Volume and brightness | With the pointer on the island, slide one finger along the touchpad's right or left edge |
| Keep a file at hand, or send it | Drag it onto the island |
| Every option | The mod's **Settings** tab in Windhawk |

![Quick settings scrolling through themes, focus timer, lyrics, sound, phone and more](previews/quick-settings.gif)

---

## Music and lyrics

| Media player | Lyrics |
| :---: | :---: |
| ![Last Light playing with a sunset cover and playback controls](previews/dashboard-player.png) | ![The line being sung on the closed pill, in the player and on the Lyrics tab](previews/lyrics.gif) |
| Playback, seeking and a live spectrum, in the album's colors. | On the closed pill, in the player and on their own tab. Switch on **Lyrics on pill** in Quick settings. |

| Song Map | Lyrics that perform |
| :---: | :---: |
| ![Progress bar split into song parts with a button that jumps to the chorus](previews/song-map.gif) | ![Lyric words growing bolder as they are sung](previews/performing-lyrics.gif) |
| See the verse, chorus and bridge. Hover a part for its first line, or jump to the next chorus. | Words get bolder the louder they are sung. Ad-libs in brackets float away. |

| Breathe before the chorus | Song changes |
| :---: | :---: |
| ![The pill draws in and blooms on the first word of the chorus](previews/chorus-bloom.gif) | ![A two-finger swipe on a touchpad skipping to the next song](previews/song-swipe.gif) |
| The pill draws in before each chorus and blooms on its first word. | The pill shows the new song for a moment. Swipe two fingers to skip. |

**Spotify (optional):** with your own free Spotify Client ID, a heart adds the song to your Liked Songs and a phone button moves the music to your phone. Moving it needs Premium.

---

## Sound

| Sound tab | An output for each app |
| :---: | :---: |
| ![Volume sliders for three apps and a row of outputs](previews/sound-tab.gif) | ![A game moved from the headphones to the speakers while music stays](previews/app-outputs.gif) |
| A volume slider and mute button for every app with sound, and one click to change the PC's output. | Keep music on your headphones and send a game to the speakers. It uses an undocumented Windows interface, so a Windows update could break it. |

| Smart audio | Touchpad edges |
| :---: | :---: |
| ![Music turning down for a video and pausing for a call](previews/smart-audio.gif) | ![Brightness and volume sliders following a finger on a touchpad](previews/edge-slides.gif) |
| Music steps aside for a video or a call and comes back afterwards. | The left edge is brightness, the right edge volume. Needs a precision touchpad and, for brightness, a built-in screen. |

---

## Island Drop: your phone and your PC

Send files, photos and text both ways between the PC and an Android phone. There is no account and no server: over the same Wi-Fi the two talk directly, and what they send is encrypted. Until you connect a phone, nothing runs and nothing is sent.

**Set it up:** hover over the island, scroll to **Phone** and press **Set up**. Scan the first code with the phone's camera to get the [Island app](https://github.com/youraverageguy-123/island-drop/releases/latest) (Android 10 or later; Android asks before it installs an app from outside the Play Store). Then scan the second code in the app.

| Connect a phone | Send to the phone |
| :---: | :---: |
| ![Two codes to scan, then the phone is connected](previews/phone-setup.gif) | ![A photo dragged onto the island and let go on To phone](previews/drop-send.gif) |
| Two codes to scan, once. | Drag a file onto the island. Let go on **File Tray** to keep it, on **To phone** to send it. |

| Take back | From the phone |
| :---: | :---: |
| ![A sent photo taken back from the phone](previews/take-back.gif) | ![Three photos arriving on a card with Copy all, Open and Folder](previews/receive.gif) |
| Sent the wrong file? Take it off the phone again right after sending. | Share to **Island** on the phone. It lands in Downloads and on the clipboard, ready to paste. |

| Phone page | Shared tray |
| :---: | :---: |
| ![Newest phone photos and a list with remove, Undo and Disconnect](previews/phone-page.gif) | ![The same files on the PC and on the phone](previews/shared-tray.gif) |
| The phone's newest pictures (once you allow it), what went to and fro, **Ring** and **Disconnect**. | The File Tray shows the same things on both. A file only moves when you tap it. |

| Scan a document | Text and links in photos |
| :---: | :---: |
| ![The phone scanning three pages that arrive as one PDF](previews/scan.gif) | ![Copy the text, open the link or save a PDF from a photo](previews/photo-text.gif) |
| Your phone's own camera is the scanner. Several pages arrive as one PDF. | Copy the words in a photo, open its QR code or save it as a PDF. It is read on your PC. |

| Carry on watching | Clicker |
| :---: | :---: |
| ![A YouTube video going on on the phone at the same second](previews/continue-video.gif) | ![The phone becoming the clicker of a slideshow](previews/clicker.gif) |
| A YouTube video goes on on the phone where you left off. | In a slideshow the phone offers Next, Back, a timer and a red dot. |

**A friend without the app:** let go of a file on **A friend** and let them scan the code. It opens in their browser. They need to be on the same Wi-Fi, and this one page is not encrypted.

![A file offered to a friend with a code to scan](previews/friend.gif)

**On different networks?** The two can also use a small relay that you run yourself for free. It only ever sees encrypted data. The [Island Drop repository](https://github.com/youraverageguy-123/island-drop#3-different-networks-add-a-relay-optional) has the steps, the app's source code and the protocol.

**They don't find each other?** Open the Island app on the phone and the Phone page on the PC, and set the app's battery use to **Unrestricted** so Android doesn't close it. Turn a VPN off. Many college, office and hotel networks keep devices apart. The phone's own hotspot works there.

---

## Files, clipboard and downloads

Every list has an ✕ on each row and a button that clears it, with **Undo** for a few seconds. Your files are never deleted.

| File Tray | Clipboard history |
| :---: | :---: |
| ![A file taken off the tray, the tray cleared, and Undo](previews/file-tray.gif) | ![An entry pinned, the rest cleared, and Undo](previews/clipboard.gif) |
| Drag files here to keep them within reach, and out again into any app. Paste a screenshot to save it as a PNG. | Reuse today's text, pictures and files. Pin what you want to keep. Off by default. |

| Transfers | Recent downloads |
| :---: | :---: |
| ![Two downloads and a file copy with speed and progress](previews/transfers.gif) | ![The list of finished downloads by day, with remove and Undo](previews/recent-downloads.gif) |
| Downloads, uploads and file copies with speed and time left. | What finished, by day. Click one to open it. The history is optional. |

**Liquid island:** a download that starts while music plays splits off as a droplet and merges back when it finishes.

![Droplet with download progress leaving and rejoining the pill](previews/liquid-island.gif)

---

## Weather, air quality and calendar

The weather follows your internet address at first, which can be a city or even a state away. Choose **Weather place** in Quick settings to type your town or to use this PC's location.

| Weather and air | Sun and moon |
| :---: | :---: |
| ![The weather card and the air quality card](previews/weather.gif) | ![Sunset countdown, moon phase and daylight hours](previews/dashboard-sky.png) |
| A sky drawn for the real conditions, the next hours, and the air you breathe. | Select **Sky** for daylight hours and the moon phase. |

| Air quality | Calendar |
| :---: | :---: |
| ![Air quality index and particulate levels over 24 hours](previews/dashboard-air-quality.png) | ![December calendar with Wednesday the 16th highlighted](previews/dashboard-calendar.png) |
| The Indian, US or European index, each pollutant and the last 24 hours. Off by default. | The month at a glance. Weeks start as Windows does, or on the day you choose. |

---

## Everyday

| Notifications | While you were away |
| :---: | :---: |
| ![A message, then a login code with a Copy code button](previews/notifications.gif) | ![Card listing messages, downloads and paused music](previews/away-card.gif) |
| Click one to open its app, or copy a one-time code without it staying in the clipboard history. | One card after a long lock: messages by app, finished downloads and your paused music. |

| Lock, keep awake, internet | Bluetooth |
| :---: | :---: |
| ![Music pausing on lock, Keep awake, and the internet dropping and coming back](previews/lock-awake-internet.gif) | ![Headphones connecting with their battery, then a low battery warning](previews/bluetooth.gif) |
| Music pauses when you lock. Keep the PC awake for an hour. Know when the internet drops. | A device's battery when it connects, and a warning at 20% and 10%. |

| Bluetooth devices | Hardware Monitor |
| :---: | :---: |
| ![Headphones, mouse and keyboard with battery levels](previews/dashboard-bluetooth.png) | ![CPU, RAM, GPU, network and disk readings](previews/dashboard-hardware.png) |
| Every connected device, with its battery when Windows reports it. | CPU, RAM, GPU, disk and network use. |

| Camera activity | Microphone activity |
| :---: | :---: |
| ![Green camera indicator for Teams](previews/dashboard-camera.png) | ![Orange microphone indicator for Voice Recorder](previews/dashboard-microphone.png) |
| A green dot while an app uses the camera. | An orange dot while an app listens. Click it to mute the microphone. |

---

## Clock characters

In **Settings → Modules & Features**, turn off **Illustrated clock** for a centered time and date. **Calendar tab**, **Weather module** and **Transfers** can each be disabled. To keep the expanded cards and simplify the pill, turn off **Weather on the collapsed island** or **Transfer rings on the collapsed island**.

With **Illustrated clock** enabled under **Settings → Modules & Features**, press **Shift** + right-click on the island and choose **Clock character**. The gold inner dot shows the hour and the outer dot shows the minute. **React to clock** adds a short movement each minute and twelve rays on the hour. Your choice is saved across restarts.

| Sky Cat | Aurora Planet |
| :---: | :---: |
| ![Sky Cat with a crescent under a starry sky](previews/idle-sky-cat.png) | ![Aurora Planet with lavender rings and two moons](previews/idle-aurora-planet.png) |

| Astronaut | Black Hole |
| :---: | :---: |
| ![Astronaut with a gold visor in the morning sky](previews/idle-astronaut.png) | ![Black Hole with a luminous tilted disc](previews/idle-black-hole.png) |

---

## Everything else

- 🎶 **Song Recognition (Shazam):** identify a song from system audio or the microphone, from the classic menu or your own shortcut. The island shows the title, artist and available cover art.
- 📖 **Quick Lookup:** once enabled under Modules, press `Ctrl+Alt+Space` for a search box on the island with definitions and short summaries.
- ⏱️ **Focus timer:** start one from Quick settings, with optional Pomodoro cycles and breaks.
- 🔀 **Several players at once:** switch between the apps that are playing without opening them.
- 💾 **Lyrics cache:** lyrics are saved on your PC, up to 25 MB by default, so a song you know starts at once.
- 📺 **Full-screen autohide:** the island stays out of the way of full-screen apps, videos and games. You can also list apps to hide it in.
- 🙈 **Instant hide:** enable the hide/show shortcut to use `Ctrl+Alt+D` or your own combination.
- 🧘 **Strip mode:** the island rests as a thin strip and opens when you hover over it.
- 🔕 **Do Not Disturb:** the island respects it and tells you when it changes.
- 🖼️ **Copied pictures:** a small preview of any picture you copy.
- 🔋 **Alerts:** charger, low battery, USB drives, Caps Lock and Num Lock.
- 🪟 **Real blur and acrylic:** Windows' own blur behind the island. See the note under Customization. There is a [short video](https://github.com/devcode90/Dynamic-Island-for-Windows/raw/main/previews/blur.mp4) from an earlier version.
- 🎨 **Themes and fonts:** Obsidian, Graphite, Slate, Nord, Evergreen, Espresso, Plum and a light Porcelain, or your own colors and font. Choose the pill, the notch or the Windows 11 shape.
- 🎢 **Fluid animations:** spring physics at up to 360Hz/500Hz+, with next to no CPU use when idle.
- 🌍 **12 languages**, following Windows or your choice. Some newer pages are in English only.

---

## Network access

- **Weather** is on by default. At startup and on refresh, wttr.in receives your configured city, the place you chose (as coordinates) or, with neither, works out your location from your IP address. Disable Weather to stop these requests.
- **Weather place:** searching for a town sends what you type to geocoding-api.open-meteo.com. **This PC's location** asks Windows, which may use GPS or nearby Wi-Fi networks and follows your Windows location setting. The position is rounded to 0.01° (about 1 km). wttr.in gets it for the forecast and nominatim.openstreetmap.org for the town's name, which it is asked for only when you have moved. Neither happens until you choose a place. Place names: © OpenStreetMap contributors.
- **Air Quality** is off by default. When enabled, weather refreshes send coordinates rounded to 0.1° to air-quality-api.open-meteo.com up to twice an hour. Disable Air Quality to stop these requests.
- **Song recognition** uses an unofficial Shazam API on request. It sends an audio fingerprint, a timestamp, fixed coordinates (45° N, 2° E) and a fixed Europe/Paris time zone to amp.shazam.com, then fetches artwork only from subdomains of mzstatic.com or shazam.com. Disable Song recognition to turn it off. The request identifies the client as an Android app.
- **Online game covers** are optional. Steam receives game titles inferred from transfers, including torrents, via store.steampowered.com. Artwork comes from shared.akamai.steamstatic.com. Leave online cover searches off to avoid these requests.
- **Lyrics** sends track title, artist, album and duration to lrclib.net when displaying lyrics. Disable lyrics views to stop lookups.
- **More lyrics sources** is off by default. When enabled, the title, artist and length of a song also go to music.163.com (NetEase, unofficial). Leave it off to use LRCLIB only.
- **Spotify Like button and phone playback** are off until you enter a Spotify Client ID and sign in. The island then talks to accounts.spotify.com and api.spotify.com, and loads a cover from i.scdn.co when Windows gives none. Windows encrypts the sign-in for your account. Clear the Client ID to stop these requests.
- **Quick Lookup** sends submitted text to en.wiktionary.org, en.wikipedia.org or api.dictionaryapi.dev. Leave Quick Lookup off to disable it.
- **Island Drop** does nothing until you connect a phone. Then the PC and the phone find each other on the local network (port 47825) and send everything end-to-end encrypted, directly. Windows may ask to let the island through the firewall. If you set a relay address, encrypted data also goes through that relay. **A friend** opens a page on port 47826 only while its code is showing; that page is not encrypted. The first setup code links to the app on github.com. Turn off Island Drop under Modules to remove all of it.

## Local data and compatibility

Windows encrypts the optional clipboard history list for your account. Pictures and thumbnails are unencrypted PNG files. Previous days' entries expire within 15 seconds of midnight while running or on next load.

Per-app rates need Windows 11 24H2 or later and a 64-bit Windhawk host such as Windhawk 2.0. In a 32-bit host such as Windhawk 1.7.3 on x64 Windows, Transfers can still use taskbar and file progress. It watches the local Downloads folder for partial files. Coverage varies by app. Transfers also reads local download metadata from supported game and torrent clients. It saves daily byte totals by application path even when finished download history is off. Disable Transfers to stop collection.

Island Drop saves what arrives in Downloads (an Island subfolder) or the folder you choose. Windows encrypts the pairing key for your account. Text in photos is read on your PC with Windows' own text recognition.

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
- **File Tray:** The shelf is on by default. Drag files onto the island to park them. Click a row to open it, or press its ✕ to take it off. Files are only referenced, never copied or moved.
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
- **[youraverageguy-123 @GitHub](https://github.com/youraverageguy-123)** contributed system-wide microphone mute, Bluetooth device and battery monitoring, low-battery alerts, transfer tracking and history, the Clipboard tab, File Tray screenshot support, animated weather, air quality, word-by-word karaoke lyrics, Quick settings, Song Map and performing lyrics, the Sound tab with per-app outputs, Smart audio, the while-you-were-away card, one-time code copying, touchpad edge slides, Island Drop with its Android app, tidy lists with Undo, the weather place and the README pictures.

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
