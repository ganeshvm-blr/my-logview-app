# LogView - Client-Side Extractor & Log Viewer

LogView is a lightweight, high-performance, and completely self-contained Windows desktop application designed to extract `.tgz`/`.tar.gz` log archives and view them in a structured, color-coded grid. 

It is engineered for security and performance: all operations run **100% offline and client-side**, meaning no log data ever leaves your machine. The custom virtualization engine handles massive diagnostic archives (tested on files with over **780,000+ log lines**) with ease and zero DOM lag.

---

## Key Features

- **100% Client-Side Architecture**: Operates entirely within the browser sandbox with zero network calls, satisfying strict corporate privacy policies.
- **Native Decompression & Custom Extraction**:
  - Automatically detects archive headers (`0x1F`, `0x8B` for Gzip).
  - Decompresses files stream-by-stream using the browser's native `DecompressionStream('gzip')`.
  - Implements a custom block-level Tar extractor that handles standard ustar, GNU `L` extensions (long filenames), and directory files.
- **High-Performance Virtual Grid**:
  - Employs a custom paginated rendering system (1,000-line slices) to handle logs containing hundreds of thousands of entries smoothly.
  - Prevents call-stack overflows by avoiding recursion and using iterative memory buffer copy loops.
- **Robust Multi-Strategy Log Parser**:
  - Parses diverse log styles (syslog, Android logcat, etc.) using regex-based extraction.
  - Dynamically extracts columns: *File, Line, Session, Date, Time, Severity, Process, Proc, Component, Message*.
  - Excludes non-timestamped config/parameter files (e.g., `alldat.txt`) from the chronological Combined Timeline while keeping them selectable via the sidebar.
- **Rich Desktop Aesthetics**:
  - **OLED Jet Black Theme**: Pure black (`#000000`) theme default with subtle charcoal borders and glowing severity-specific colors.
  - **Light Mode Toggle**: Built-in theme switch to transition between OLED dark and desktop light modes.
  - **Segoe UI Typography**: Windows-native Segoe UI font stack cleanly applied to all text, tables, buttons, inputs, and dropdown selectors.
  - **Erase Mode**: Red trash-bin button instantly purges the log database from memory and resets all states.

---

## Project Structure

```text
desktop-log-viewer/
├── src/
│   └── Launcher.cs       # C# GUI-mode App Launcher source code
├── .gitignore            # Excludes build binaries
├── build.bat             # Automates C# compiler compilation
├── LogViewer.html        # Self-contained log parser and UI frontend
└── README.md             # Project documentation
```

---

## How to Build & Run

### Prerequisites
- **Windows OS**: Standard installation with .NET Framework (includes the built-in C# compiler `csc.exe`).
- **Microsoft Edge Browser**: Used in chromeless app mode to serve the desktop window.

### Step 1: Compile the Launcher
Run the C# build script by double-clicking `build.bat` or executing it in PowerShell:
```powershell
.\build.bat
```
This locates the native `csc.exe` compiler on your machine and builds `LogViewer.exe` in GUI-mode (`/target:winexe`), ensuring it launches silently with no command-prompt popups.

### Step 2: Running the Application
1. Place both `LogViewer.exe` and `LogViewer.html` in the **same directory** (or place them on your **Desktop**).
2. Double-click **`LogViewer.exe`**.
3. A borderless, standalone window will open immediately.
4. Drag and drop any `.tgz` or `.tar.gz` diagnostic archive onto the window to begin analyzing logs.

---

## Interactive Controls

- **Sidebar File Filter**: Click individual filenames on the left sidebar to isolate their entries, or select **Combined Timeline** to view all parsed files chronologically.
- **Toolbar Severity Filters**: Check or uncheck severity tags (`DEBUG`, `INFO`, `WARNING`, `ERROR`) to filter matching levels instantly.
- **Find / Search**: Focus the search bar (or press `Ctrl+F`) and type keywords. Matching rows are highlighted, and you can jump between matches using `F3` and `Shift+F3`.
- **Collapsible Stats Panel**: Toggle the statistics header to inspect charts displaying log frequency over time, alongside warning/error rates.
- **Theme Switcher**: Click the sun/moon icon in the top-right toolbar to toggle between dark mode and light mode.
- **Erase View**: Click the **Erase** button in the toolbar to clear the active database and drop a new archive file.
