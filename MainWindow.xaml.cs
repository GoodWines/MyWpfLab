using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.IO;
using System.Windows;
using System.Windows.Input;
using Microsoft.Win32;

namespace MyWpfLab
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            // Реєстрація команд

            CommandBindings.Add(new CommandBinding(
                ApplicationCommands.Save,
                execute_Save,
                canExecute_Save));

            CommandBindings.Add(new CommandBinding(
                ApplicationCommands.Open,
                execute_Open,
                canExecute_Open));

            CommandBindings.Add(new CommandBinding(
                ApplicationCommands.New,
                execute_New,
                canExecute_New));
        }

        // ================= SAVE =================

        private void canExecute_Save(object sender, CanExecuteRoutedEventArgs e)
        {
            e.CanExecute = !string.IsNullOrWhiteSpace(txtEditor.Text);
        }

        private void execute_Save(object sender, ExecutedRoutedEventArgs e)
        {
            SaveFileDialog dialog = new SaveFileDialog();
            dialog.Filter = "Text files (*.txt)|*.txt";

            if (dialog.ShowDialog() == true)
            {
                File.WriteAllText(dialog.FileName, txtEditor.Text);
                MessageBox.Show("Файл збережено!");
            }
        }

        // ================= OPEN =================

        private void canExecute_Open(object sender, CanExecuteRoutedEventArgs e)
        {
            e.CanExecute = true;
        }

        private void execute_Open(object sender, ExecutedRoutedEventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "Text files (*.txt)|*.txt";

            if (dialog.ShowDialog() == true)
            {
                txtEditor.Text = File.ReadAllText(dialog.FileName);
            }
        }

        // ================= NEW (CLEAR) =================

        private void canExecute_New(object sender, CanExecuteRoutedEventArgs e)
        {
            e.CanExecute = txtEditor.Text.Length > 0;
        }

        private void execute_New(object sender, ExecutedRoutedEventArgs e)
        {
            txtEditor.Clear();
        }
    }
}