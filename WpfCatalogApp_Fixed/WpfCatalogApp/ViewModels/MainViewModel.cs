using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows.Data;
using WpfCatalogApp.Models;

namespace WpfCatalogApp.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<BaseEntity> Items { get; } = new();
        public ICollectionView View { get; }

        private string _filterText = string.Empty;
        public string FilterText
        {
            get => _filterText;
            set { _filterText = value; View.Refresh(); OnPropertyChanged(nameof(FilterText)); }
        }

        private string _filterColumn = "Name";
        public string FilterColumn
        {
            get => _filterColumn;
            set { _filterColumn = value; View.Refresh(); OnPropertyChanged(nameof(FilterColumn)); }
        }

        public MainViewModel()
        {
            // seed
            Items.Add(new Animal { Name = "Koer", Field1 = "Loom", Field2 = "Sõbralik", Year = 2018 });
            Items.Add(new Person { Name = "Mari Maasikas", Field1 = "Tallinn", Field2 = "Õpilane", Year = 2005 });
            Items.Add(new Car { Name = "Toyota Corolla", Field1 = "Bensiin", Field2 = "Hall", Year = 2012 });

            View = CollectionViewSource.GetDefaultView(Items);
            View.Filter = FilterLogic;
        }

        private bool FilterLogic(object obj)
        {
            if (string.IsNullOrWhiteSpace(FilterText)) return true;
            if (obj is not BaseEntity e) return false;
            var query = FilterText.Trim();
            return FilterColumn switch
            {
                "Type" => e.Type.ToString().Contains(query, StringComparison.InvariantCultureIgnoreCase),
                "Name" => (e.Name ?? string.Empty).Contains(query, StringComparison.InvariantCultureIgnoreCase),
                "Field1" => (e.Field1 ?? string.Empty).Contains(query, StringComparison.InvariantCultureIgnoreCase),
                "Field2" => (e.Field2 ?? string.Empty).Contains(query, StringComparison.InvariantCultureIgnoreCase),
                "Year" => (e.Year?.ToString() ?? "").Contains(query, StringComparison.InvariantCultureIgnoreCase),
                _ => true
            };
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged(string name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
