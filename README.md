# VB.NET i18n Template

A ready-to-compile, reusable template for building **multilingual desktop
applications** in **VB.NET (.NET 8) with WinForms**, running on **Windows** —
using a lightweight, dependency-free `.lang` (INI) localization system.
*No `.resx` localization, no satellite assemblies, no `ResourceManager`, no NuGet.*

Un modèle réutilisable, prêt à compiler, pour créer des **applications de bureau
multilingues** en **VB.NET (.NET 8) avec WinForms**, fonctionnant sous **Windows**,
grâce à un système de localisation léger et sans dépendance basé sur des fichiers
`.lang` (format INI). *Ni localisation `.resx`, ni assemblies satellites, ni
`ResourceManager`, ni NuGet.*

**[Français](#-français)** · **[English](#-english)**

## Démarrage rapide · Quick start

```bat
git clone <repo-url> vbnet-i18n-template
cd vbnet-i18n-template
dotnet run --project VbNetI18nTemplate.vbproj
```

---

<a name="-français"></a>
## 🇫🇷 Français

### Présentation

Ce dépôt est un **squelette d'application** que vous pouvez cloner pour démarrer
n'importe quel logiciel de bureau multilingue. Le cœur est la classe
[`LocaleManager`](src/LocaleManager.vb), qui charge les traductions depuis des
fichiers `.lang` (INI) rangés dans `locale/`.

* **Détection automatique** de la langue d'affichage de Windows au démarrage, via
  `CultureInfo.CurrentUICulture.TwoLetterISOLanguageName` (ex. `fr`).
* **Changement de langue à chaud**, sans redémarrer.
* **Mémorisation du choix** : la langue sélectionnée est enregistrée dans la config
  utilisateur et **restaurée au lancement suivant** — priorité **choix sauvé →
  langue OS → anglais**.
* **Repli** systématique vers l'anglais : aucune chaîne d'interface n'est codée en
  dur sans valeur par défaut.

### L'application de démonstration

Une petite application générique (pas un lecteur média) qui exerce **toutes** les
catégories de traduction :

* un **MenuStrip** complet : `Fichier` (Ouvrir, Fichiers récents, Quitter),
  `Édition` (Couper/Copier/Coller/Tout sélectionner), `Options` (**Langue ▸** liste
  des langues, Préférences…), `Aide` (À propos) — avec mnémoniques `&` ;
* un **ToolStrip** (Ouvrir, Options, À propos) avec **tooltips** (`ToolTipText`) ;
* des **Label**, une **TextBox** avec texte d'invite (`PlaceholderText`) ;
* un **StatusStrip** (état + langue active) ;
* des **boîtes de dialogue maison** ([`Dialogs.vb`](src/Dialogs.vb)) : confirmation
  (Oui/Non) et message de bienvenue avec variable (`Bienvenue, {0} !`). Les boutons
  passent par `Locale.*` (voir l'encadré ci-dessous) ;
* un **dialogue Options** avec **sélecteur de langue** (`ComboBox` alimenté par
  `AvailableLanguages` / `LanguageNames`) qui bascule **à chaud** et **mémorise** le
  choix ;
* un **menu Options ▸ Langue** listant les langues (coche sur la langue active) ;
* des **messages formatés** démontrant `{0}` (chaîne), `{1}` (entier) et un signe
  `%` littéral (« Progression : 42 % »).

Chaque formulaire possède une méthode `UpdateLocale()` appelée au démarrage **et** à
chaque changement de langue.

> **Pourquoi un `Dialogs.vb` maison ?** Les boutons de `MessageBox` (Oui/Non/OK)  
> sont fournis par l'OS et **ne sont pas traduisibles** par notre système. Pour  
> rester fidèle au principe « tout passe par `Locale.*` », `Dialogs.vb` construit  
> un petit formulaire modal dont les boutons sont étiquetés via `Locale.Button(...)`.

### Prérequis

| Outil | Version | Remarque |
|-------|---------|----------|
| **.NET SDK** | 8.0+ | `net8.0-windows` ; testé avec le SDK 8 et 9 |
| **Windows** | 10/11 | WinForms = Windows uniquement |
| **Visual Studio 2022** | *(optionnel)* | ou simplement la **CLI `dotnet`** |

### Structure du projet

```
vbnet-i18n-template/
├── src/
│   ├── LocaleManager.vb            # moteur de localisation + module global Locale/_T
│   ├── AppConfig.vb                # config persistante INI (langue mémorisée)
│   ├── Dialogs.vb                  # boîtes Confirm/Info maison (boutons traduits)
│   ├── MainForm.vb / .Designer.vb / .resx   # fenêtre principale
│   └── OptionsForm.vb / .Designer.vb / .resx # dialogue Options + sélecteur de langue
├── Program.vb                      # point d'entrée (Sub Main)
├── locale/                         # 10 langues, mêmes clés partout
│   ├── en.lang fr.lang de.lang es.lang it.lang
│   ├── ru.lang zh.lang ar.lang
│   └── ary.lang arq.lang           # darija marocaine / algérienne (écriture arabe)
├── VbNetI18nTemplate.vbproj
├── docs/
│   ├── localization.md             # guide complet du système
│   └── add-a-language.md           # tutoriel : ajouter une langue
├── scripts/
│   └── check-keys.ps1              # compare les clés entre fichiers .lang
├── .github/workflows/build.yml     # CI : build + check-keys + publish (windows-latest)
├── .gitignore
├── LICENSE                         # MIT
└── README.md
```

### Compilation et exécution

#### Avec la CLI `dotnet`

```bat
dotnet build                 REM compile (Debug)
dotnet run                   REM compile et lance
dotnet build -c Release      REM build Release
```

#### Avec Visual Studio 2022

Ouvrez `VbNetI18nTemplate.vbproj` (VS crée une solution à la volée), puis **F5**
(Démarrer) ou **Ctrl+Maj+B** (Générer).

### Le dossier `locale/` doit être à côté de l'exécutable

`LocaleManager` cherche `locale/` (puis `lang/` en repli) **à côté du binaire**,
via `Application.StartupPath`. Les fichiers `.lang` sont déclarés en
`CopyToOutputDirectory` dans le `.vbproj`, donc ils sont **copiés automatiquement**
dans `bin\<Config>\net8.0-windows\locale\` (et dans `publish\locale\`). Aucune
copie manuelle n'est nécessaire.

### Mémorisation de la langue

Le choix est enregistré dans un petit INI de config utilisateur
([`src/AppConfig.vb`](src/AppConfig.vb)) :

```
%APPDATA%\VbNetI18nTemplate\config.ini
```

```ini
[General]
Language=fr
```

Au démarrage, `MainForm.InitializeLanguage` applique, dans l'ordre : **la langue
sauvée → la langue détectée du système → l'anglais**. Tant qu'aucune langue n'est
sauvée (`Language=` vide), la détection système s'applique ; dès que l'utilisateur
en choisit une, elle est mémorisée et restaurée aux lancements suivants.

### Langues fournies

10 langues prêtes à l'emploi, toutes avec le même jeu de clés : `en`, `fr`, `de`,
`es`, `it`, `ru`, `zh` (chinois simplifié), `ar`, plus la **darija marocaine**
(`ary`) et **algérienne** (`arq`) en écriture arabe.

> `ary`/`arq` sont des codes ISO 639-3 (3 lettres) : ces langues sont  
> **sélectionnables** dans le menu et le dialogue Options, mais l'auto-détection  
> (basée sur les 2 lettres de `CurrentUICulture`) retombe sur `ar`.

### Ajouter une langue

Résumé (détails dans [`docs/add-a-language.md`](docs/add-a-language.md)) :

```bat
copy locale\en.lang locale\pt.lang
REM 1. éditer l'en-tête [Language] : Name=Portuguese - Português, Code=pt, Author=…
REM 2. traduire les valeurs (garder les clés, les & et les {0}/{1})
pwsh scripts\check-keys.ps1
```

La langue apparaît automatiquement dans **Options ▸ Langue** et est détectée au
démarrage si la langue d'affichage de Windows est le portugais.

### Ajouter une chaîne traduisible

1. Ajoutez la clé dans **tous** les fichiers (`en.lang`, `fr.lang`, …), sous la
   bonne section :
   ```ini
   [Label]
   MyLabel=My text
   ```
2. Utilisez-la dans le `UpdateLocale` du formulaire, **avec une valeur par défaut
   anglaise** :
   ```vb
   lblMine.Text = Locale.Lbl("MyLabel", "My text")
   ```
3. Lancez `pwsh scripts\check-keys.ps1` pour confirmer que toutes les langues ont
   la clé.

### Intégration continue

Le workflow [`.github/workflows/build.yml`](.github/workflows/build.yml) tourne sur
**windows-latest** : `dotnet build -c Release`, exécution de `check-keys.ps1`, puis
`dotnet publish` et upload de l'exécutable + `locale/` en artefact.

> **Permissions :** le token est restreint à `contents: read` +  
> `artifact-metadata: write` (ce dernier requis depuis 2026 pour publier des  
> artefacts ; déclarer `permissions:` met tout scope non listé à `none`).

### Licence

Sous licence [MIT](LICENSE). Auteur : Nicolas DEOUX (NDXDev@gmail.com).

---

<a name="-english"></a>
## 🇬🇧 English

### Overview

This repository is an **application skeleton** you can clone to bootstrap any
multilingual desktop program. Its core is the
[`LocaleManager`](src/LocaleManager.vb) class, which loads translations from
`.lang` (INI) files stored in `locale/`.

* **Automatic detection** of the Windows display language at startup, via
  `CultureInfo.CurrentUICulture.TwoLetterISOLanguageName` (e.g. `fr`).
* **Live language switching**, no restart required.
* **Remembers your choice**: the selected language is saved to the user config and
  **restored on the next launch** — priority **saved choice → OS language →
  English**.
* **Always falls back** to English: no UI string is hard-coded without a default.

### The demo application

A small, generic application (not a media player) that exercises **every**
translation category:

* a full **MenuStrip**: `File` (Open, Recent Files, Exit), `Edit`
  (Cut/Copy/Paste/Select All), `Options` (**Language ▸** list, Preferences…),
  `Help` (About) — with `&` accelerators;
* a **ToolStrip** (Open, Options, About) with **tooltips** (`ToolTipText`);
* **labels** and a **TextBox** with a prompt (**`PlaceholderText`**);
* a **StatusStrip** (state + active language);
* **home-grown dialogs** ([`Dialogs.vb`](src/Dialogs.vb)): a confirmation (Yes/No)
  and a welcome message with a variable (`Welcome, {0}!`). The buttons go through
  `Locale.*` (see the note below);
* an **Options dialog** with a **language selector** (a `ComboBox` fed by
  `AvailableLanguages` / `LanguageNames`) that switches **live** and **remembers**
  the choice;
* an **Options ▸ Language** menu listing every language (the active one ticked);
* **formatted messages** demonstrating `{0}` (string), `{1}` (integer) and a
  literal `%` (“Progress: 42 %”).

Each form has an `UpdateLocale()` method, called at startup **and** on every
language change.

> **Why a home-grown `Dialogs.vb`?** The buttons of `MessageBox` (Yes/No/OK) are  
> provided by the OS and **cannot be translated** by our system. To stay faithful  
> to “every visible string goes through `Locale.*`”, `Dialogs.vb` builds a small  
> modal form whose buttons are labelled via `Locale.Button(...)`.

### Requirements

| Tool | Version | Note |
|------|---------|------|
| **.NET SDK** | 8.0+ | `net8.0-windows`; tested with SDK 8 and 9 |
| **Windows** | 10/11 | WinForms = Windows only |
| **Visual Studio 2022** | *(optional)* | or just the **`dotnet` CLI** |

### Project layout

```
vbnet-i18n-template/
├── src/
│   ├── LocaleManager.vb            # localization engine + global Locale/_T module
│   ├── AppConfig.vb                # persistent INI config (remembers the language)
│   ├── Dialogs.vb                  # home-grown Confirm/Info dialogs (translated buttons)
│   ├── MainForm.vb / .Designer.vb / .resx   # main window
│   └── OptionsForm.vb / .Designer.vb / .resx # Options dialog + language selector
├── Program.vb                      # entry point (Sub Main)
├── locale/                         # 10 languages, identical key sets
│   ├── en.lang fr.lang de.lang es.lang it.lang
│   ├── ru.lang zh.lang ar.lang
│   └── ary.lang arq.lang           # Moroccan / Algerian Darija (Arabic script)
├── VbNetI18nTemplate.vbproj
├── docs/
│   ├── localization.md             # full guide to the system
│   └── add-a-language.md           # tutorial: add a language
├── scripts/
│   └── check-keys.ps1              # diff keys between .lang files
├── .github/workflows/build.yml     # CI: build + check-keys + publish (windows-latest)
├── .gitignore
├── LICENSE                         # MIT
└── README.md
```

### Building and running

#### From the `dotnet` CLI

```bat
dotnet build                 REM compile (Debug)
dotnet run                   REM compile and launch
dotnet build -c Release      REM Release build
```

#### With Visual Studio 2022

Open `VbNetI18nTemplate.vbproj` (VS creates a solution on the fly), then **F5**
(Start) or **Ctrl+Shift+B** (Build).

### The `locale/` folder must sit next to the executable

`LocaleManager` looks for `locale/` (then `lang/` as a fallback) **next to the
binary**, via `Application.StartupPath`. The `.lang` files are marked
`CopyToOutputDirectory` in the `.vbproj`, so they are **copied automatically** into
`bin\<Config>\net8.0-windows\locale\` (and into `publish\locale\`). No manual copy
step is needed.

### Remembering the language

The choice is stored in a small per-user INI config file
([`src/AppConfig.vb`](src/AppConfig.vb)):

```
%APPDATA%\VbNetI18nTemplate\config.ini
```

```ini
[General]
Language=fr
```

At startup, `MainForm.InitializeLanguage` applies, in order: **the saved language →
the detected OS language → English**. While nothing is saved (`Language=` empty),
OS detection applies; as soon as the user picks a language it is remembered and
restored on the following launches.

### Bundled languages

10 ready-to-use languages, all sharing the same key set: `en`, `fr`, `de`, `es`,
`it`, `ru`, `zh` (Simplified Chinese), `ar`, plus **Moroccan** (`ary`) and
**Algerian** (`arq`) Darija in Arabic script.

> `ary`/`arq` are ISO 639-3 (3-letter) codes: these are **selectable** from the  
> menu and the Options dialog, but auto-detection (based on the 2-letter  
> `CurrentUICulture`) falls back to `ar`.

### Adding a language

Summary (details in [`docs/add-a-language.md`](docs/add-a-language.md)):

```bat
copy locale\en.lang locale\pt.lang
REM 1. edit the [Language] header: Name=Portuguese - Português, Code=pt, Author=…
REM 2. translate the values (keep keys, & accelerators and {0}/{1})
pwsh scripts\check-keys.ps1
```

The language shows up automatically in **Options ▸ Language** and is detected at
startup when the Windows display language is Portuguese.

### Adding a translatable string

1. Add the key to **all** files (`en.lang`, `fr.lang`, …) under the right section:
   ```ini
   [Label]
   MyLabel=My text
   ```
2. Use it in the form's `UpdateLocale`, **with an English default**:
   ```vb
   lblMine.Text = Locale.Lbl("MyLabel", "My text")
   ```
3. Run `pwsh scripts\check-keys.ps1` to confirm every language has the key.

### Continuous integration

The [`.github/workflows/build.yml`](.github/workflows/build.yml) workflow runs on
**windows-latest**: `dotnet build -c Release`, runs `check-keys.ps1`, then
`dotnet publish` and uploads the executable + `locale/` as an artifact.

> **Permissions:** the token is restricted to `contents: read` +  
> `artifact-metadata: write` (the latter required since 2026 to publish artifacts;  
> declaring `permissions:` sets every unlisted scope to `none`).

### License

Licensed under the [MIT License](LICENSE). Author: Nicolas DEOUX (NDXDev@gmail.com).

---

## Documentation

* [`docs/localization.md`](docs/localization.md) — architecture, `.lang` format,
  `LocaleManager` API, naming conventions, `{0}`/`{1}` and literal `%`, best
  practices, the `UpdateLocale` pattern, hot switching, persistence, debugging.
* [`docs/add-a-language.md`](docs/add-a-language.md) — step-by-step language
  tutorial.
