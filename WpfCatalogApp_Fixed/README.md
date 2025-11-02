# WpfCatalogApp — Massiivide Kataloog

**Funktsionaalsus**
- Kuvab massiivi/kollektsiooni elemente (loom/inimene/auto).
- Lisa, muuda, eemalda (kinnitusega).
- Sorteerimine DataGridi päiste kaudu.
- Otsing/filtreerimine veeru alusel.
- Resurss-failid (`Resources/Colors.xaml`, `Resources/Strings.xaml`), enum-id.
- DRY, arusaadav koodikommentaaridega.

**Käivitus**
1. Ava `WpfCatalogApp.sln` Visual Studios (2022+).
2. Build & Run.

**UX**
- Sobib algajale kasutajale: suured nupud, kinnitused, filtrid.

## Meeskonnatöö / GitHub
- Looge *Issue* (pealkiri: "Käivitamisel tekib viga Remove nupu all").
- Lisage ekraanipildid (UI-st ja veast).
- Määrake teisele arendajale *Assignee* (Collaborators).

## Tahtlikud väikesed vead (leiate käivitamisel)
1. `Remove_Click` kasutab `DialogService.confirm` (vale meetodi nimi, peaks olema `Confirm`). — *Runtime exception*.
2. `AddEditDialog` pealkiri ei uuene muutmisel (näitab "Add item"). — *UX-bug*.
3. Vale teade, kui eemaldamiseks pole midagi valitud ("muuta" vs "kustutada"). — *UX-bug*.

Parandage need, tehke commit ja push `master` harule.

## Failistruktuur
- `Models/` — andmestruktuurid: `BaseEntity`, `Animal`, `Person`, `Car`, `EntityType`.
- `ViewModels/` — `MainViewModel` (ObservableCollection + filter).
- `Views/` — `MainWindow`, `AddEditDialog` (lisamine/muutmine).
- `Services/` — `DialogService` (teadete ja kinnituste jaoks).
- `Resources/` — värvid, stringid.

## Valikuline laiendus (Nice to have)
- Salvestus JSON-i (File → Save/Load).
- Veerupõhised validaatorid.
- Massitoimingud (kustuta mitu rida).


---

## FIXED VARIANT
- Parandatud `DialogService.Confirm` kutse.
- Parandatud dialoogi pealkiri "Edit item".
- Õige teade eemaldamisel.
- Väike UX: fookus naaseb `NameBox` peale valideerimisviga.
