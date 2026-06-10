# Adding a language — step by step

This tutorial adds **Portuguese (`pt`)** to the template. Substitute any code you
like (ISO 639-1, two letters: `pt`, `nl`, `de`, …). No code changes and no
recompilation of the localization engine are needed — `.lang` files are read at
runtime.

---

## 1. Copy the reference file

English (`en.lang`) is the reference: it always contains every key. Copy it to the
new code:

```bat
copy locale\en.lang locale\pt.lang
```

> Keep the file name equal to the language code: `pt.lang`, `nl.lang`, `ja.lang`…

## 2. Edit the `[Language]` header

Open `locale\pt.lang` and update **only** the header values (leave the keys):

```ini
[Language]
Name=Portuguese - Português
Code=pt
Author=Your Name
```

* `Name` is what users see in the **Options ▸ Language** menu and the Options
  drop-down. The convention is **`English name - Endonym`** — e.g.
  `Portuguese - Português`, `German - Deutsch`, `Japanese - 日本語`. (The reference
  file `en.lang` is the exception: it simply uses `English`.)
* `Code` must match the file name (`pt`).

## 3. Translate the values

Go through every section and translate the **values**, while keeping:

* the **keys** unchanged (they stay in English);
* the **`&`** accelerators (pick a sensible letter for the language);
* the **format placeholders** `{0}` `{1}` … and **their order**, plus any literal
  `%`.

```ini
[Menu]
File=&Ficheiro
FileOpen=&Abrir ficheiro...
FileExit=&Sair

[Dialog]
Welcome=Bem-vindo, {0}!

[Message]
ProgressFormat=Progresso: {0} %
```

Save the file as **UTF-8** so accented characters render correctly.

## 4. Check the keys are in sync

```powershell
pwsh scripts/check-keys.ps1
```

Every file must expose the same keys as `en.lang`; your new file appears in the
list (one line per language):

```
Reference: en.lang (63 keys)

OK   fr.lang - keys match en.lang
OK   pt.lang - keys match en.lang

All language files are in sync.
```

If it reports **Missing** keys, copy them from `en.lang` and translate them; if it
reports **Extra** keys, remove them.

## 5. Test it

The new language is picked up automatically — there is nothing to register in code.

* **From the UI:** run the app (`dotnet run`), open **Options ▸ Language** (or the
  Options dialog), and choose *Portuguese - Português*. The whole interface updates
  instantly.
* **Via auto-detection:** the app opens in Portuguese when the **Windows display
  language** is Portuguese (Settings ▸ Time & Language ▸ Language). Detection uses
  `CultureInfo.CurrentUICulture.TwoLetterISOLanguageName`.

  To test detection without changing your whole Windows display language, you can
  force the UI culture for a single run from code — e.g. temporarily add this at the
  very top of `Program.Main`:

  ```vb
  System.Threading.Thread.CurrentThread.CurrentUICulture = New Globalization.CultureInfo("pt")
  ```

  (Remove it afterwards — it is only a detection test, not part of the template.)

> Auto-detection only applies when **no language has been saved yet**. If you have  
> already picked a language in **Options**, that saved choice wins. Clear it by  
> deleting the config file  
> (`%APPDATA%\VbNetI18nTemplate\config.ini`) — see  
> [`localization.md`](localization.md#remembering-the-choice-appconfig).

> The build copies `locale\*.lang` next to the executable automatically  
> (`CopyToOutputDirectory`), so `pt.lang` is available as soon as you rebuild.

---

## Checklist

- [ ] `locale\<code>.lang` created from `en.lang`
- [ ] `[Language]` header updated (`Name`, `Code`, `Author`)
- [ ] every value translated; keys, `&` and `{0}`/`{1}` placeholders preserved
- [ ] file saved as UTF-8
- [ ] `pwsh scripts/check-keys.ps1` reports the file in sync
- [ ] language appears in **Options ▸ Language** and switches live
