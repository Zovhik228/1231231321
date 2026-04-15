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
using Obyvv2123.Classes;

namespace Obyvv2123.Pages
{
    /// <summary>
    /// Логика взаимодействия для Main.xaml
    /// </summary>
    public partial class Main : Page
    {
        public AppDbContext allTovar = new AppDbContext();
        public Main()
        {
            InitializeComponent();
            foreach (var item in allTovar.Tovars.ToList())
            {
                parent.Children.Add(new Pages.TovarNew(this,item));
            }

        }

    }
}
