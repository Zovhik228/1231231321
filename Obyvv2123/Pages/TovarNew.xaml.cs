using System;
using System.Collections.Generic;
using System.IO;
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
using Obyvv2123.Classes;

namespace Obyvv2123.Pages
{
    /// <summary>
    /// Логика взаимодействия для TovarNew.xaml
    /// </summary>
    public partial class TovarNew : UserControl
    {
        Model.Tovar tovar;
        AppDbContext context = new AppDbContext();
        Model.Category category;
        Model.Provider provider;
        Main main;
        public TovarNew(Main main,Model.Tovar tovar)
        {
            InitializeComponent();
            this.tovar = tovar;
            this.main = main;
            tbName.Text = tovar.Name;
            tbEt.Text = tovar.Ed;
            tbPrice.Text = tovar.Price.ToString();
            tbProvider.Text = context.Providers.First().Name;
            tbCategory.Text = context.Categories.First().Name;
            tbOpisanie.Text = tovar.Opisanie;
            tbAmount.Text = tovar.Amout.ToString();
            if(String.IsNullOrEmpty(tovar.Photo))
            {
                Image.Source = new BitmapImage(new Uri($"{Directory.GetCurrentDirectory()}/Images/picture.png"));
            }
            else
            {
                Image.Source = new BitmapImage(new Uri($"{Directory.GetCurrentDirectory()}/Images/{tovar.Photo}"));
            }
            if(tovar.Discount <= 0)
            {
                Description.Background = Brushes.LightBlue;
                Description.Text = Calcuclate(tovar.Price, tovar.Discount).ToString();
            }
            else
            {
                Description.Background = (Brush)new BrushConverter().ConvertFromString("#2E8B57");
                Description.Text = Calcuclate(tovar.Price, tovar.Discount).ToString();
            }
        }
        public double Calcuclate(double a,double b)
        {
            double c = a - (a / 100 * b);
            return c;
        }
    }
}
