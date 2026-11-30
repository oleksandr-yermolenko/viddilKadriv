[English](README.md) | [Українська](README.uk.md)

# HR Department (Відділ кадрів)

[![Build](https://github.com/oleksandr-yermolenko/viddilKadriv/actions/workflows/build.yml/badge.svg)](https://github.com/oleksandr-yermolenko/viddilKadriv/actions/workflows/build.yml)
[![.NET 8](https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet)](https://dotnet.microsoft.com/download/dotnet/8.0)
[![License: MIT](https://img.shields.io/badge/License-MIT-green.svg)](LICENSE)

A desktop application built with **C# / Windows Forms (.NET 8)** for managing company employee records and generating staff reduction lists based on retirement and pre-retirement criteria.

Originally created as a first-year university coursework project (KhNURE, 2024), later debugged, polished, and localized.

## Features

- **Employee Management (CRUD)**
  - Add employee profiles with required-field checks, date-of-birth/salary/experience validation, and duplicate detection.
  - Edit records via the button or by double-clicking a table row.
  - Delete records with confirmation.
- **Search & Filtering**
  - Instant search across all fields (full name, date of birth, gender, position, salary, experience, benefits) with safe escaping for special characters and apostrophes.
  - Press `Enter` to search and `Esc` (or the reset button) to clear the filter.
- **JSON Import & Export**
  - Create a new list (`Ctrl+N`), open (`Ctrl+O`), and save (`Ctrl+S`) in formatted JSON.
  - Prompts to save before clearing data or closing the application.
- **Staff Reduction Report**
  - Automatically identifies employees who have reached **retirement age** or **pre-retirement age** (within 3 years of retirement) based on age, work experience, gender, and benefit categories:
    - general rules (age 60 / 30+ yrs, age 63 / 20–29 yrs, age 65 / 15–19 yrs);
    - disability;
    - pituitary dwarfism;
    - parents of large families;
    - Chornobyl NPP liquidators and disaster-affected individuals.
  - Export the filtered list to JSON and copy `.docx` document templates for dismissal orders and notices.
- **Bilingual UI (Ukrainian / English)**
  - Live language switcher under **Language → Українська / English** that translates all menus, dialogs, forms, columns, and benefit/gender/reason values on the fly.

## Tech Stack

- **Language:** C#
- **Framework:** .NET 8 (`net8.0-windows`)
- **UI:** Windows Forms
- **Packages:** [Newtonsoft.Json](https://www.newtonsoft.com/json) `13.0.3`

## Requirements

- Windows 10/11 (on macOS, run via Parallels Desktop or another Windows VM)
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

## Getting Started

### Command Line (PowerShell / CMD)

```powershell
git clone https://github.com/oleksandr-yermolenko/viddilKadriv.git
cd viddilKadriv
dotnet run --project viddilKadriv
```

### Visual Studio / VS Code

- **Visual Studio 2022+:** open `viddilKadriv.sln` and press `F5`.
- **VS Code:** install the **C# Dev Kit** extension, open the repository root, and press `F5` or run `dotnet run --project viddilKadriv`.

### Try with Sample Data

Open `examples/sample-employees.json` via **File → Open (`Ctrl+O`)** to immediately test search, editing, live UA/EN switching, and the Staff Reduction report (includes retirement-age, pre-retirement, and benefit-eligible employees).

## Document Templates (Optional)

To enable **Templates → Dismissal order / Reduction notice** in the Staff Reduction window, place your `.docx` templates next to the compiled executable:

```text
bin/Debug/net8.0-windows/Documents/
├── Order.docx
└── Message.docx
```

## JSON Data Format

```json
[
  {
    "FirstName": "Oleksandr",
    "LastName": "Shevchenko",
    "FatherName": "Ivanovych",
    "DateOfBirth": "15.04.1963",
    "Gender": "Male",
    "Status": "Engineer",
    "Salary": "25 000,00",
    "Experience": "32",
    "Benefits": "None",
    "Reason": ""
  }
]
```

> Lists saved in Ukrainian or English are automatically translated to the active UI language on load.

## Project Structure

```text
viddilKadriv/
├── .github/workflows/build.yml     # GitHub Actions CI build (windows-latest)
├── examples/sample-employees.json  # Sample dataset for quick testing
├── LICENSE                         # MIT License
├── viddilKadriv.sln
├── README.md
├── README.uk.md
└── viddilKadriv/
    ├── viddilKadriv.csproj
    ├── Program.cs                  # Application entry point
    ├── Localization.cs             # UA/EN dictionaries & live data translation
    ├── Employee.cs                 # Employee data model
    ├── MainForm.cs                 # Main window, search, JSON I/O, language menu
    ├── AddProfileForm.cs           # Add employee dialog
    ├── EditProfileForm.cs          # Edit employee dialog
    ├── StaffReductionForm.cs       # Staff reduction rules & export
    ├── AboutForm.cs                # About dialog
    └── Properties/                 # Application resources
```

## Author

**Oleksandr Yermolenko** — KhNURE Students, Inc.

---

> **P.S.** I stumbled across this project by chance while browsing through my repositories on GitHub. I almost shed a tear remembering how hard it was for me to build this program. Still, it gave me a great moment for reflection and clearly showed how much my programming skills have grown since then. At first I didn't want to keep it public on GitHub, but let it stay here.
