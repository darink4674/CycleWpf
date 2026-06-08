using CycleWpf.DBCon;
using CycleWpf.Windows;
using System;
using System.Collections.Generic;
using System.Configuration;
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

namespace CycleWpf.Pages
{
    /// <summary>
    /// Логика взаимодействия для AdminProductListPages.xaml
    /// </summary>
    public partial class AdminProductListPages : Page
    {public static List<Product> products {  get; set; }
        public static List<Suplier> suppliers { get; set; }
        public static Suplier currentSupplier=null;
        public static string currentSort = "Все поставщики";
        public static string searchText = "";
        public AdminProductListPages(Users user)
        {
            InitializeComponent();
            products = new List<Product>(Connection.cycle.Product.ToList());
            suppliers=new List<Suplier>(Connection.cycle.Suplier.ToList());
            suppliers.Insert(0, new Suplier { ID = -1, Name = "Все поставщики" });
            FIOTb.Text = $"Администратор:{user.FIO}";
            this.DataContext = this;
        }

        private void BackBtn_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private void SortCmb_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selecteItem = SortCmb.SelectedItem as ComboBoxItem;
            if (selecteItem!=null)
            {
                currentSort=selecteItem.Content.ToString();
                ApplyFilter();
            }
           
        }

        private void SupplierCmb_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            currentSupplier = SupplierCmb.SelectedItem as Suplier;
            ApplyFilter();
        }

        private void SearchTb_TextChanged(object sender, TextChangedEventArgs e)
        {
            searchText = SearchTb.Text;
            ApplyFilter();
            
        }

        private void ApplyFilter()
        {
            List<Product> filterprod = products;
            if (currentSupplier != null && currentSupplier.ID != -1)
            {
                filterprod=filterprod.Where(x=>x.ID_suplier == currentSupplier.ID).ToList();
            }
            else filterprod = products;

            if (currentSort == "По возрастанию")
            {
                filterprod = filterprod.OrderBy(x => x.WorkshopCount).ToList();
            }
            else if (currentSort == "По убыванию")
            {
                filterprod = filterprod.OrderByDescending(x => x.WorkshopCount).ToList();
            }
            else filterprod = filterprod;
            

            filterprod = filterprod.Where(x => x.Name_product.ToLower().Contains(SearchTb.Text.ToLower()) ||
                x.Manufacture.Name.ToLower().Contains(SearchTb.Text.ToLower()) ||
                x.Suplier.Name.ToLower().Contains(SearchTb.Text.ToLower()) ||
                x.ProductCategory.Name.ToLower().Contains(SearchTb.Text.ToLower()) ||
                x.Text.ToLower().Contains(SearchTb.Text.ToLower())).ToList();


                productLv.ItemsSource= filterprod;




        }

        private void AddBtn_Click(object sender, RoutedEventArgs e)
        {
            AddProductWindow addProductWindow = new AddProductWindow();
            bool? result = addProductWindow.ShowDialog();
            if (result == true)
            {
                RefreshProductList();
            }
        }
            private void RefreshProductList()
        {
            // Загружаем свежие данные из БД
            products = Connection.cycle.Product.ToList();
            // Обновляем ListView
            productLv.ItemsSource = null;
            productLv.ItemsSource = products;
            // Применяем фильтры заново
            ApplyFilter();
        }
    }
    
}
