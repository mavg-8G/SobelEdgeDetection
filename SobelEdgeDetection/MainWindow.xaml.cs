using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using System.IO;
using System.Windows;
using System.Windows.Media.Imaging;


namespace SobelEdgeDetection
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        string RutaImagen;
        public MainWindow()
        {
            InitializeComponent();
        }

        private void ProcesarImagen_Click(object sender, RoutedEventArgs e)
        {
            var openFileDialog = new Microsoft.Win32.OpenFileDialog
            {
                Filter = "Image files (*.jpg, *.jpeg, *.png) | *.jpg; *.jpeg; *.png"
            };
            if (openFileDialog.ShowDialog() == true)
            {
                string imagePath = openFileDialog.FileName;
                if (string.IsNullOrEmpty(imagePath))
                {
                    MessageBox.Show("No se seleccionó ninguna imagen.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                ImagenResultado.Source = null;
                RutaImagen = imagePath;

                using Image<Rgba32> imagen = Image.Load<Rgba32>(RutaImagen);

                byte[,] grises = new byte[imagen.Height, imagen.Width];

                for (int y = 0; y < imagen.Height; y++)
                {
                    for (int x = 0; x < imagen.Width; x++)
                    {
                        Rgba32 pixel = imagen[x, y];

                        grises[y, x] = ConvertirAGrises(pixel);
                    }
                }

                byte[,] bordes = new byte[imagen.Height, imagen.Width];

                for (int y = 1; y < imagen.Height - 1; y++)
                {
                    for (int x = 1; x < imagen.Width - 1; x++)
                    {
                        bordes[y, x] = AplicarSobelEnPixel(grises, x, y);
                    }
                }

                using Image<Rgba32> resultado = new Image<Rgba32>(imagen.Width, imagen.Height);

                for (int y = 0; y < imagen.Height; y++)
                {
                    for (int x = 0; x < imagen.Width; x++)
                    {
                        byte valor = bordes[y, x];

                        resultado[x, y] = new Rgba32(valor, valor, valor);
                    }
                }

                resultado.Save("bordes.png");

                using var stream = new MemoryStream();
                resultado.SaveAsPng(stream);
                stream.Position = 0;

                var imagenResultado = new BitmapImage();
                imagenResultado.BeginInit();
                imagenResultado.CacheOption = BitmapCacheOption.OnLoad;
                imagenResultado.StreamSource = stream;
                imagenResultado.EndInit();
                imagenResultado.Freeze();

                ImagenResultado.Source = imagenResultado;
            }
        }

        static byte ConvertirAGrises(Rgba32 pixel)
        {
            double intensidad =
                0.299 * pixel.R +
                0.587 * pixel.G +
                0.114 * pixel.B;

            return (byte)intensidad;
        }

        static byte AplicarSobelEnPixel(byte[,] imagen, int x, int y)
        {
            int a = imagen[y - 1, x - 1];
            int b = imagen[y - 1, x];
            int c = imagen[y - 1, x + 1];

            int d = imagen[y, x - 1];
            int f = imagen[y, x + 1];

            int g = imagen[y + 1, x - 1];
            int h = imagen[y + 1, x];
            int i = imagen[y + 1, x + 1];

            int gx =
                (c + 2 * f + i)
                -
                (a + 2 * d + g);

            int gy =
                (g + 2 * h + i)
                -
                (a + 2 * b + c);

            double magnitud = Math.Sqrt(
                gx * gx +
                gy * gy
            );

            return (byte)Math.Min(255, magnitud);
        }
    }
}