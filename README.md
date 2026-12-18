# Bigkas: Tagalog–Bisaya Dictionary Translator

**Bigkas** is a user-friendly Tagalog–Bisaya dictionary and translator for Windows. It helps you translate words between Tagalog and Cebuano (Bisaya) with ease, whether you're a student, teacher, language enthusiast, or simply curious about regional Philippine languages.

> Developed in Midyear 2025 (around July 2025).

## Features

- **Two-way translation:** translate between Tagalog and Bisaya in either direction.
- **Built-in dictionary:** look up words and see their English meanings and definitions in a dedicated Dictionary window.
- **Simple, intuitive interface:** designed for beginners and tech-savvy users alike.
- **Swap languages:** switch the input and output languages (and their text) in a single click.
- **Offline use:** everything runs locally, so no internet connection is needed.
- **Database editor:** advanced users can add and edit words, translations and definitions directly in the app.

## System Requirements

| Requirement | Version |
|---|---|
| Operating system | Windows 7 or higher |
| .NET Framework | 4.7 or higher |
| Database driver | Microsoft Access Database Engine (ACE.OLEDB) 16.0 |

The Access Database Engine must match the bitness of the app (x64 or x86). If it isn't installed, download the *Microsoft Access Database Engine 2016 Redistributable* from Microsoft and install it first.

## Installation

### Using the installer or a release build

1. Download the installer or release ZIP from the official source (or the USB provided).
2. Extract the ZIP file, if applicable.
3. Double-click `setup.exe` or the application's `.exe`.
4. If prompted, allow the program through Windows Defender.
5. Follow the on-screen instructions to complete the installation.
6. Launch Bigkas from your desktop or Start menu.

### Building from source

1. Clone the repository:
   ```
   git clone https://github.com/FraiosLumen/bigkas-dictionarytranslator.git
   ```
2. Open `TagBissystem.sln` in **Visual Studio** (2019 or later, with the *.NET desktop development* workload).
3. Make sure `Data\dictionaryterms.accdb` is set to **Copy to Output Directory = Copy if newer**.
4. Build and run (**F5**).

## Getting Started

1. Open Bigkas from your desktop.
2. No login is required. The system is open to all users for quick access.

## How to Use

### Translator

The main window is where you translate words.

| Control | What it does |
|---|---|
| **Input combo box** | Select the input language (Tagalog or Bisaya). |
| **Input text** | Type the word you want to translate. |
| **Swap button** | Swaps the input and output languages, along with the text in both boxes. |
| **Output combo box** | Shows the output language, paired with the input language. |
| **Output text** | Displays the translated word. |
| **Dictionary hyperlink** | Opens the Dictionary window. |

If a word can't be found, the output box shows **"Translation not found."**

### Dictionary

Use the Dictionary window when you need the full entry for a word, including its English equivalent and definition.

| Control | What it does |
|---|---|
| **Search text box** | Type the word you want to look up. |
| **Language combo box** | Choose whether you're searching in Tagalog or Bisaya. |
| **Search button** | Runs the search using your input and selected language. |
| **Database Editor hyperlink** | Opens the editor where advanced users can add or edit words, translations and definitions. |

### Database Editor

For advanced users. From here you can load the word list, add new entries, edit existing ones, and save your changes to the dictionary database.

<!--
Add screenshots here once you've placed them in the repo, for example:

![Translator](docs/screenshots/translator.png)
![Dictionary](docs/screenshots/dictionary.png)
-->

## Project Structure

```
TagBissystem.sln
TagBissystem/
├── Form1.vb          # Translator window
├── Form2.vb          # Dictionary window
├── Form3.vb          # Database editor
├── DbConfig.vb       # Database path and connection string
├── Data/
│   └── dictionaryterms.accdb   # Dictionary database (Words table)
└── Resources/        # Logo and images
```

The `Words` table contains the columns `ID`, `TagalogWords`, `BisayaWords`, `EnglishWords` and `Definition`.

## Built With

- VB.NET (Windows Forms)
- .NET Framework 4.7.2
- Microsoft Access database (`.accdb`) via OleDb (ACE.OLEDB 16.0)

## Troubleshooting

- **"Database file not found":** make sure `dictionaryterms.accdb` is in the `Data` folder next to the `.exe`.
- **"The 'Microsoft.ACE.OLEDB.16.0' provider is not registered":** install the Microsoft Access Database Engine, and match its bitness (x64 or x86) to the app.
- **Changes can't be saved:** the database must be in a folder you have write access to. Avoid running the app from a protected folder such as `C:\Program Files`.

## Support

Need help or found a bug? Please [open an issue](https://github.com/FraiosLumen/bigkas-dictionarytranslator/issues) on this repository.
