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
            // Attempt to load images from the output folder explicitly
            TryLoadImages();
        }

        private void TryLoadImages()
        {
            string baseDir = System.AppDomain.CurrentDomain.BaseDirectory;

            void TryLoad(Image imgControl, string fileName)
            {
                string fullPath = System.IO.Path.Combine(baseDir, "images", fileName);
                System.Diagnostics.Debug.WriteLine($"Checking: {fullPath}");
                try
                {
                    if (!System.IO.File.Exists(fullPath))
                    {
                        System.Diagnostics.Debug.WriteLine(" -> File not found");
                        return;
                    }

                    var bmp = new BitmapImage();
                    bmp.BeginInit();
                    bmp.UriSource = new System.Uri(fullPath, System.UriKind.Absolute);
                    bmp.CacheOption = BitmapCacheOption.OnLoad;
                    bmp.DecodePixelWidth = 32; // decode to small size for crisp rendering
                    bmp.EndInit();
                    bmp.Freeze();
                    imgControl.Source = bmp;
                    System.Diagnostics.Debug.WriteLine(" -> Loaded OK");
                }
                catch (System.Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($" -> Error: {ex.GetType().Name}: {ex.Message}");
                }
            }

            TryLoad(imgOpen, "open.png");
            TryLoad(imgClear, "clear.png");
            TryLoad(imgCopy, "copy.png");
            TryLoad(imgPaste, "paste.png");
        }
    }
}
