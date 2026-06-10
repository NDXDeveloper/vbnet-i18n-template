# Localization system — developer guide

This template ships a small, self-contained internationalization (i18n) engine: a
single file, [`src/LocaleManager.vb`](../src/LocaleManager.vb), plus one `.lang`
file per language in `locale/`. There is **no** `.resx`-based localization, **no**
satellite assemblies, **no** `ResourceManager`, and **no** NuGet dependency — just
a hand-written INI reader wrapped in a friendly API.

Its public API (the `LocaleManager` class, the global `Locale` property and the
`_T` shortcut) is intentionally small and kept stable, so you can drop the engine
into your own projects unchanged.

**Contents:**
[1. Architecture](#1-architecture) ·
[2. Detection](#2-automatic-language-detection) ·
[3. Search paths](#3-where-lang-files-are-searched) ·
[4. `.lang` format](#4-lang-file-format) ·
[5. Startup & switching](#5-startup-the-updatelocale-pattern-and-hot-switching) ·
[6. Naming](#6-naming-conventions) ·
[7. Best practices](#7-best-practices) ·
[8. API](#8-localemanager-api) ·
[9. Debugging](#9-debugging)

---

## 1. Architecture

```
VbNetI18nTemplate.exe
locale/
├── en.lang     ← English (default / fallback language)
├── fr.lang     ← French
└── xx.lang     ← any other language
```

The template ships **10 languages**: `en`, `fr`, `de`, `es`, `it`, `ru`, `zh`
(Simplified Chinese), `ar`, plus Moroccan (`ary`) and Algerian (`arq`) Darija in
Arabic script — all with identical key sets.

* Translations live in `.lang` files written in **INI format**.
* A single manager, `LocaleManager`, loads one file at a time and answers lookups
  by `(Section, Key)`.
* A process-wide instance is exposed through the global `Locale` property (created
  lazily on first use).

```vb
Caption = Locale.Menu("File", "&File")        ' [Menu] File=...
Dialogs.Info(Me, Locale.Dialog("Welcome", "Hi"))   ' [Dialog] Welcome=...
```

The engine has no UI and no WinForms coupling beyond `Application.StartupPath`
(used to locate `locale/`), so it is easy to reuse in any .NET app.

---

## 2. Automatic language detection

At startup `LocaleManager` reads the **Windows display language**:

```vb
Dim code = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName.ToLowerInvariant()
```

`CurrentUICulture` is the language Windows uses for its own UI (Settings ▸ Time &
Language ▸ Language). It is reduced to a two-letter ISO 639-1 code
(`fr-FR` → `fr`). If `locale/fr.lang` exists it is loaded; otherwise the engine
falls back to English.

> **OS detection is only the default.** Once the user has chosen a language it is  
> saved and takes priority over the OS on the next launch — see  
> [§5 Choosing the language at startup](#choosing-the-language-at-startup).

> **`CurrentUICulture` vs `CurrentCulture`.** We deliberately read  
> `CurrentUICulture` (the *display* language), not `CurrentCulture` (number/date  
> formats). A French user with US regional formats still gets a French UI.

---

## 3. Where `.lang` files are searched

`LocaleManager` resolves the folder next to the executable
(`Application.StartupPath`), keeping the first match:

| # | Location | Typical use |
|---|----------|-------------|
| 1 | `<exe>\locale\` | normal layout (the `.vbproj` copies `.lang` here) |
| 2 | `<exe>\lang\` | alternative portable layout |

If neither exists it defaults to `<exe>\locale\`. The active path is exposed as
`Locale.LangPath` (handy for debugging).

Because the `.lang` files are declared `CopyToOutputDirectory=PreserveNewest` in
the project, they are copied to `bin\<Config>\net8.0-windows\locale\` on every
build and to `publish\locale\` on `dotnet publish` — so option 1 always works with
no manual copy step.

---

## 4. `.lang` file format

### Required header: `[Language]`

Every file **must** start with this section:

```ini
[Language]
Name=English
Code=en
Author=Your Name
```

| Key | Description |
|-----|-------------|
| `Name` | Display name shown in the language menu and selector. Convention: **`English name - Endonym`** (e.g. `French - Français`, `German - Deutsch`); `en.lang` is the exception and uses just `English` |
| `Code` | Language code, must match the file name. ISO 639-1 (2 letters: `en`, `fr`, …). 3-letter codes also work but are selectable only — OS auto-detection reads the 2-letter `TwoLetterISOLanguageName` |
| `Author` | Translation author (free text) |

`LocaleManager` reads `Name` from each file to build the `AvailableLanguages` /
`LanguageNames` lists that feed the Options combo box and the Language menu.

### Translation sections

| Section | Purpose | Shortcut method |
|---------|---------|-----------------|
| `[Menu]` | Menu item captions | `Locale.Menu(key, default)` |
| `[Dialog]` | Dialog titles / prompts / filters | `Locale.Dialog(key, default)` |
| `[Status]` | Status-bar messages | `Locale.Status(key, default)` |
| `[Message]` | Formatted messages | `Locale.Msg(key, default)` |
| `[Button]` | Button captions | `Locale.Button(key, default)` |
| `[Tooltip]` | Tooltips / hints | `Locale.Tooltip(key, default)` |
| `[Label]` | Generic labels | `Locale.Lbl(key, default)` |
| *(any)* | e.g. `[Options]`, `[About]` | `Locale.GetString(section, key, default)` |

> **Why `Lbl` and `Msg`?** `Label` and `Message` are framework/WinForms type names,  
> so the shortcut methods for `[Label]` and `[Message]` are named `Lbl` and `Msg`  
> to avoid clashes. Everything else maps 1:1 to its section name.

A comment starts with `;` (first non-blank character) and runs to the end of the
line. Use comments to group related keys:

```ini
[Menu]
; File menu
File=&File
FileOpen=&Open File...
FileExit=E&xit

; Edit menu
Edit=&Edit
EditCopy=&Copy
```

> The shortcut methods (`Menu`, `Dialog`, …) are thin wrappers around `GetString`  
> with a fixed section name. Anything they do, `GetString` can do too — use it for  
> your own sections such as `[Options]` and `[About]`.

### The parser

`LocaleManager` includes its **own** INI reader (no NuGet): it skips blank lines
and `;` comments, tracks `[Section]` headers, and splits `Key=Value` on the **first**
`=` (so values may contain `=`). Section and key names are **case-insensitive**.
Files are read as **UTF-8**; a BOM, if present, is stripped automatically.

---

## 5. Startup, the `UpdateLocale` pattern and hot switching

### Choosing the language at startup

`MainForm.InitializeLanguage` (called from the `Load` event, before the first
`UpdateLocale`) decides which language to load, in this priority order:

1. the **saved** language from the configuration (the user's last choice);
2. otherwise the **OS** language detected by `LocaleManager`;
3. otherwise **English**.

```vb
Private Sub InitializeLanguage()
    Dim lang = Config.Language                       ' empty until the user picks one
    If String.IsNullOrEmpty(lang) Then
        If Not String.IsNullOrEmpty(Locale.CurrentLanguage) AndAlso
           Locale.IndexOfLanguage(Locale.CurrentLanguage) >= 0 Then
            lang = Locale.CurrentLanguage            ' OS-detected
        Else
            lang = "en"
        End If
    End If
    Locale.LoadLanguage(lang)
End Sub
```

### Applying the strings — `UpdateLocale`

Every form owns a public `UpdateLocale` method that re-applies **all** of its
visible strings from the active language:

```vb
Public Sub UpdateLocale()
    Me.Text          = Locale.Lbl("AppTitle", "VB.NET i18n Template")
    mnuFile.Text     = Locale.Menu("File", "&File")
    btnGreet.Text    = Locale.Button("Greet", "Greet")
    txtName.PlaceholderText = Locale.Lbl("NameHint", "Type your name here")
    ' …re-apply every caption, tooltip, status text, formatted label, etc.
End Sub
```

Call it:

* **once at startup**, from each form's `Load`; and
* **again on every language change**, so the change is visible immediately without
  restarting.

### How the live switch is wired

The Options dialog ([`src/OptionsForm.vb`](../src/OptionsForm.vb)) does **not** know
about the rest of the app. It raises a `LanguageApplied` event that the host
handles:

```vb
' OptionsForm.vb — the dialog only raises the event
Private Sub btnApply_Click(sender As Object, e As EventArgs) Handles btnApply.Click
    RaiseEvent LanguageApplied(Me, EventArgs.Empty)
End Sub

' MainForm.vb — the host switches, persists the choice, and refreshes every form
Private Sub OnOptionsLanguageApplied(sender As Object, e As EventArgs)
    Dim dlg = TryCast(sender, OptionsForm)
    Dim code = dlg.SelectedLanguageCode
    If Not String.IsNullOrEmpty(code) Then SwitchLanguage(code)  ' load + persist
    UpdateLocale()          ' refresh the main window
    dlg.UpdateLocale()      ' refresh the dialog itself
End Sub
```

`SelectedLanguageCode` maps the combo selection back to a code because
`AvailableLanguages(i)` and `LanguageNames(i)` are parallel lists:

```vb
Public ReadOnly Property SelectedLanguageCode As String
    Get
        Dim i = cmbLanguage.SelectedIndex
        If i >= 0 AndAlso i < Locale.AvailableLanguages.Count Then
            Return Locale.AvailableLanguages(i)
        End If
        Return ""
    End Get
End Property
```

### The Options ▸ Language menu

The same switch is also offered as a checkable submenu, rebuilt by
`MainForm.UpdateLanguageMenu` — one item per available language (sorted by display
name), the current one ticked:

```vb
Dim item As New ToolStripMenuItem(names(idx)) With {
    .Tag = codes(idx),
    .Checked = String.Equals(codes(idx), Locale.CurrentLanguage, StringComparison.OrdinalIgnoreCase)
}
AddHandler item.Click, AddressOf OnLanguageMenuItemClick
```

`OnLanguageMenuItemClick` does the same load + persist as the dialog, then **defers**
the refresh so the clicked item is not disposed during its own click:

```vb
SwitchLanguage(code)
' UpdateLocale rebuilds this very submenu (disposing the sender); defer it.
BeginInvoke(New Action(AddressOf UpdateLocale))
```

`UpdateLanguageMenu` is called from `UpdateLocale`, so the tick mark and the
language names refresh automatically on every language change.

> **Why `BeginInvoke`?** Rebuilding a `ToolStrip`'s items from inside one item's own  
> `Click` handler disposes the sender mid-event. `BeginInvoke` posts the rebuild to  
> run after the click handler has returned.

### Remembering the choice (`AppConfig`)

The preference lives in [`../src/AppConfig.vb`](../src/AppConfig.vb), a small,
extensible configuration object persisted as INI:

```
%APPDATA%\VbNetI18nTemplate\config.ini
```

```ini
[General]
Language=fr
```

```vb
Config.Language            ' saved code; "" means "no preference, detect the OS"
Config.Language = "fr"     ' set…
Config.Save()              ' …and write the INI now
```

An empty `Language` means *no preference yet*, which is why a fresh install follows
OS detection (§2). To persist more settings, add fields to `AppConfig` and
read/write them in `Load`/`Save` exactly like `Language`.

---

## 6. Naming conventions

### Menu keys — `[Parent][Action]`

```ini
[Menu]
File=&File
FileOpen=&Open File...
FileRecent=&Recent Files
FileExit=E&xit
Edit=&Edit
EditCopy=&Copy
```

### Action / shortcut keys — `Act[ActionName]`

If you add a keyboard-shortcuts editor, name its action labels with an `Act` prefix
in a dedicated `[Shortcuts]` section:

```ini
[Shortcuts]
ActSave=Save
ActFind=Find
ActFullscreen=Fullscreen
```

### Alt accelerators — `&`

`&` marks the Alt accelerator letter; it is part of the translated value because
the chosen letter differs per language:

```ini
FileOpen=&Open File...   ; en → Alt+O
FileOpen=&Ouvrir...      ; fr → Alt+O
```

To print a literal ampersand, double it: `&&`.

### Format variables — `{0}`, `{1}` and a literal `%`

Dynamic values use .NET's `String.Format`:

```ini
[Dialog]
Welcome=Welcome, {0}!
[Message]
ProgressFormat=Progress: {0} %
SummaryFormat=Hello {0} — {1} character(s), {2} % done
```

```vb
Dialogs.Info(Me, String.Format(Locale.Dialog("Welcome", "Welcome, {0}!"), userName))
lblProgress.Text = String.Format(Locale.Msg("ProgressFormat", "Progress: {0} %"), tbProgress.Value)
```

* `{0}`, `{1}`, … are positional placeholders. `{0:N2}` formats with 2 decimals.
* **A `%` is a literal character in .NET** — there is
  **no `%%` escaping**. Just write `%`.
* **Keep the placeholders and their order identical in every translation** — only
  the surrounding words change. (To reorder visually, reuse indices, e.g. `{1} {0}`.)

---

## 7. Best practices

1. **Always pass a default** (in English) as the last argument. It is shown if the
   key is missing, so the UI never breaks:
   ```vb
   Locale.Menu("FileOpen", "&Open File...")   ' good
   Locale.Menu("FileOpen", "")                ' bad: no fallback
   ```
2. **Keys stay in English**, values get translated. Never translate a key.
3. **Comment and group** related keys (`; File menu`, `; Edit menu`).
4. **Keep every file in sync** — same set of keys everywhere. Verify with
   `scripts/check-keys.ps1` (see §9).
5. Put each translatable string in **one** `UpdateLocale` so a language change
   re-applies it.
6. **Buttons of `MessageBox` are not translatable** — use the home-grown
   [`Dialogs.vb`](../src/Dialogs.vb) helpers so even Yes/No/OK go through `Locale.*`.

---

## 8. `LocaleManager` API

```vb
Public NotInheritable Class LocaleManager
    Function LoadLanguage(code As String) As Boolean
    Function GetString(section As String, key As String, Optional defaultValue As String = "") As String

    Function Menu(key As String, Optional defaultValue As String = "") As String
    Function Dialog(key As String, Optional defaultValue As String = "") As String
    Function Status(key As String, Optional defaultValue As String = "") As String
    Function Button(key As String, Optional defaultValue As String = "") As String
    Function Tooltip(key As String, Optional defaultValue As String = "") As String
    Function Lbl(key As String, Optional defaultValue As String = "") As String   ' [Label]
    Function Msg(key As String, Optional defaultValue As String = "") As String   ' [Message]

    Function IndexOfLanguage(code As String) As Integer

    ReadOnly Property CurrentLanguage As String                 ' active code, e.g. "fr"
    ReadOnly Property AvailableLanguages As IReadOnlyList(Of String)  ' {"en", "fr", …}
    ReadOnly Property LanguageNames As IReadOnlyList(Of String)       ' {"English", "French - Français", …}
    ReadOnly Property LangPath As String                        ' resolved locale\ folder
End Class

' Global access (in module LocaleModule):
Public ReadOnly Property Locale As LocaleManager                ' lazy singleton
Public Function _T(section As String, key As String, Optional defaultValue As String = "") As String
```

`_T` is a free-function alias for `Locale.GetString`:

```vb
Me.Text = _T("About", "Title", "About")
```

---

## 9. Debugging

```vb
Debug.WriteLine($"Current language: {Locale.CurrentLanguage}")
Debug.WriteLine($"Locale path     : {Locale.LangPath}")

For i = 0 To Locale.AvailableLanguages.Count - 1
    Debug.WriteLine($"{Locale.AvailableLanguages(i)} = {Locale.LanguageNames(i)}")
Next

Debug.WriteLine(Locale.GetString("Menu", "FileOpen", "*** MISSING ***"))
```

* Nothing translated? Check `Locale.LangPath` actually points at your `locale/`
  folder (it must sit next to the executable; the build copies it there for you).
* A single string falls back to English? The key is missing or empty in that
  language file — run the key check below.
* Accented or non-Latin characters look garbled? Save the `.lang` file as
  **UTF-8** (the parser reads UTF-8; a BOM is fine).
* The detected language looks off? `CurrentUICulture` is the Windows **display**
  language, which can differ from the regional format settings.

### Check that all languages expose the same keys

```powershell
pwsh scripts/check-keys.ps1                      # compares every locale/*.lang against en.lang
pwsh scripts/check-keys.ps1 -RefCode fr          # use fr.lang as the reference instead
```

It prints, per language, the **missing** and **extra** keys and exits non-zero on
any mismatch — drop it into CI to keep translations honest (this template already
does, see [`.github/workflows/build.yml`](../.github/workflows/build.yml)).

---

## Appendix — the application entry point

The template uses a **custom `Sub Main`** ([`Program.vb`](../Program.vb)) with
`MyType=WindowsFormsWithCustomSubMain` in the project. The VB WinForms source
generator only emits `ApplicationConfiguration.Initialize()` when the VB
application framework owns startup, so with a custom `Sub Main` we call the exact
same APIs explicitly:

```vb
<STAThread()>
Public Sub Main()
    Application.EnableVisualStyles()
    Application.SetCompatibleTextRenderingDefault(False)
    Application.SetHighDpiMode(HighDpiMode.SystemAware)   ' = ApplicationConfiguration.Initialize()
    Application.Run(New MainForm())
End Sub
```
