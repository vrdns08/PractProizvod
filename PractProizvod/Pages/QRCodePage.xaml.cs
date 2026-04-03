using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Drawing;
using System.IO;
using QRCoder;

namespace PractProizvod.Pages
{
    /// <summary>
    /// Логика взаимодействия для QRCodePage.xaml
    /// </summary>
    public partial class QRCodePage : Page
    {
        private int requestId;
        private string requestNumber;

        public QRCodePage(int requestId, string requestNumber)
        {
            InitializeComponent();
            this.requestId = requestId;
            this.requestNumber = requestNumber;
            GenerateQRCode();
        }

        private void GenerateQRCode()
        {
            string surveyUrl = "https://avatars.mds.yandex.net/i?id=986f797fc52b8be15d28ad2573311a70_l-7757532-images-thumbs&n=13";

            using (QRCodeGenerator qrGenerator = new QRCodeGenerator())
            using (QRCodeData qrCodeData = qrGenerator.CreateQrCode(surveyUrl, QRCodeGenerator.ECCLevel.Q))
            using (QRCode qrCode = new QRCode(qrCodeData))
            {
                using (var qrBitmap = qrCode.GetGraphic(20))
                {
                    using (MemoryStream ms = new MemoryStream())
                    {
                        qrBitmap.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                        ms.Position = 0;
                        BitmapImage bi = new BitmapImage();
                        bi.BeginInit();
                        bi.StreamSource = ms;
                        bi.CacheOption = BitmapCacheOption.OnLoad;
                        bi.EndInit();

                        imgQR.Source = bi;
                    }
                }
            }
        }

        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}