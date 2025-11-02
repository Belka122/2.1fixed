using System.Windows;

namespace WpfCatalogApp.Services
{
    public static class DialogService
    {
        public static bool Confirm(string message, string title = "Kinnitus")
            => MessageBox.Show(message, title, MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes;

        public static void Info(string message, string title = "Teade")
            => MessageBox.Show(message, title, MessageBoxButton.OK, MessageBoxImage.Information);

        public static void Error(string message, string title = "Viga")
            => MessageBox.Show(message, title, MessageBoxButton.OK, MessageBoxImage.Error);
    }
}
