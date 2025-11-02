using System.Linq;
using System.Windows;
using WpfCatalogApp.Models;
using WpfCatalogApp.Services;
using WpfCatalogApp.ViewModels;
using WpfCatalogApp.Views;

namespace WpfCatalogApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private MainViewModel VM => (MainViewModel)DataContext;

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new AddEditDialog();
            dlg.Owner = this;
            if (dlg.ShowDialog() == true && dlg.Result != null)
            {
                VM.Items.Add(dlg.Result);
            }
        }

        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            if (Grid.SelectedItem is not BaseEntity selected)
            {
                DialogService.Info("Valige rida, mida kustutada.");
                return;
            }
            // clone-ish
            var temp = selected.Type switch
            {
                EntityType.Animal => new Animal { Id = selected.Id },
                EntityType.Person => new Person { Id = selected.Id },
                _ => new Car { Id = selected.Id }
            };
            temp.Name = selected.Name;
            temp.Field1 = selected.Field1;
            temp.Field2 = selected.Field2;
            temp.Year = selected.Year;

            var dlg = new AddEditDialog(temp) { Owner = this };
            if (dlg.ShowDialog() == true && dlg.Result != null)
            {
                // replace item
                var idx = VM.Items.IndexOf(selected);
                if (idx >= 0) VM.Items[idx] = dlg.Result;
            }
        }

        private void Remove_Click(object sender, RoutedEventArgs e)
        {
            if (Grid.SelectedItem is not BaseEntity selected)
            {
                // BUG: message says 'muuta' instead of 'kustutada' (minor UX bug)
                DialogService.Info("Valige rida, mida kustutada.");
                return;
            }
            if (DialogService.Confirm("Kas olete kindel, et soovite rea eemaldada?")) // BUG: wrong case 'confirm' will cause runtime error
            {
                VM.Items.Remove(selected);
            }
        }
    }
}
