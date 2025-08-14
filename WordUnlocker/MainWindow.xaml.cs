using Microsoft.Win32;
using System.Windows;
using WordUnlockerImpl;

namespace WordUnlocker;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void BrowseButton_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFileDialog();
        dialog.Filter = "Word document|*.docx";

        var result = dialog.ShowDialog();
        var fileName = dialog.FileName;
        FileNameTextBox.Text = fileName;
        DoneLabel.Visibility = Visibility.Hidden;
    }

    private void UnlockButton_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrEmpty(FileNameTextBox.Text))
        {
            return;
        }

        var service = new WordUnlockerService();
        service.Unlock(FileNameTextBox.Text);
        DoneLabel.Visibility = Visibility.Visible;
    }
}