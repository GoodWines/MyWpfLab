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

namespace MyWpfLab
{
   public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            // Приклад обробки подій кнопок
            imgOpen.MouseUp += (s, e) => MessageBox.Show("Open clicked");
            imgClear.MouseUp += (s, e) => txtEditor.Clear();
            imgCopy.MouseUp += (s, e) => Clipboard.SetText(txtEditor.Text);
            imgPaste.MouseUp += (s, e) => txtEditor.Text += Clipboard.GetText();
        }
    }
}