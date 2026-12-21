using System.Windows;
using System.Windows.Controls;

namespace DairyHerdManager.Windows
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Navigation_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not Button button)
                return;

            string page = button.Tag?.ToString() ?? "dashboard";

            string title = page switch
            {
                "dashboard" => "لوحة التحكم",
                "herd" => "إدارة القطيع",
                "milk" => "الحلب والإنتاج",
                "breeding" => "التناسل والتلقيح",
                "pregnancy" => "فحوص الحمل",
                "calving" => "الولادات والعجول",
                "health" => "الصحة والعلاجات",
                "feeding" => "التغذية",
                "reports" => "التقارير",
                "backup" => "النسخ الاحتياطي",
                "settings" => "الإعدادات",
                _ => "مدير قطيع الألبان"
            };

            PageTitle.Text = title;

            if (page != "dashboard")
            {
                MessageBox.Show(
                    "سيتم تجهيز هذه الوحدة وربطها بقاعدة البيانات في الخطوات القادمة.",
                    title,
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
        }
    }
}
