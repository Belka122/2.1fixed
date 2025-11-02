using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using WpfCatalogApp.Models;

namespace WpfCatalogApp.Views
{
    public partial class AddEditDialog : Window
    {
        public BaseEntity? Result { get; private set; }
        private BaseEntity? _editing;

        public AddEditDialog(BaseEntity? existing = null)
        {
            InitializeComponent();
            _editing = existing;
            if (existing != null)
            {
                Title = "Edit item";
                TypeBox.SelectedIndex = existing.Type switch
                {
                    EntityType.Animal => 0,
                    EntityType.Person => 1,
                    _ => 2
                };
                NameBox.Text = existing.Name;
                Field1Box.Text = existing.Field1;
                Field2Box.Text = existing.Field2;
                YearBox.Text = existing.Year?.ToString();
            }
            else
            {
                TypeBox.SelectedIndex = 0;
            }
        }

        private void Ok_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NameBox.Text))
            {
                MessageBox.Show("Nimi on kohustuslik", "Viga", MessageBoxButton.OK, MessageBoxImage.Warning);
                NameBox.Focus();
                return;
            }

            int? year = null;
            if (!string.IsNullOrWhiteSpace(YearBox.Text))
            {
                if (int.TryParse(YearBox.Text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var y))
                {
                    if (y < 1900) // Intentional questionable validation
                    {
                        MessageBox.Show("Aasta peab olema >= 1900", "Viga");
                        return;
                    }
                    year = y;
                }
                else
                {
                    MessageBox.Show("Aasta peab olema number", "Viga");
                    return;
                }
            }

            var typeText = ((ComboBoxItem)TypeBox.SelectedItem!).Content!.ToString();
            EntityType t = Enum.Parse<EntityType>(typeText!);

            BaseEntity entity = _editing ?? t switch
            {
                EntityType.Animal => new Animal(),
                EntityType.Person => new Person(),
                _ => new Car(),
            };

            entity.Name = NameBox.Text.Trim();
            entity.Field1 = string.IsNullOrWhiteSpace(Field1Box.Text) ? null : Field1Box.Text.Trim();
            entity.Field2 = string.IsNullOrWhiteSpace(Field2Box.Text) ? null : Field2Box.Text.Trim();
            entity.Year = year;

            Result = entity;
            DialogResult = true;
            Close();
        }
    }
}
