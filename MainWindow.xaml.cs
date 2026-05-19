using System.Windows;

namespace WpfIntegrityTest;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void OnButtonClick(object sender, RoutedEventArgs e)
    {
        MessageBox.Show("Hello from WpfIntegrityTest!", "WpfIntegrityTest");
    }
}
