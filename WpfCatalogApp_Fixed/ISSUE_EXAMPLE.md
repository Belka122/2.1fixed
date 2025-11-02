# Bug: Remove ei tööta — käivitamisel exception

**Sammud:**
1. Käivita rakendus
2. Vali mis tahes rida
3. Vajuta **Eemalda rida**

**Oodatud:**
Kinnituse hüpikaken "Kas olete kindel...".

**Tegelik:**
Rakendus viskab erindi `DialogService.confirm` puudub.

**Lisa:**
- Pane siia screenshot erindist
- Pane siia UI screenshot

**Lahendus:**
`DialogService.confirm` → `DialogService.Confirm` nime parandus `MainWindow.xaml.cs` failis.
