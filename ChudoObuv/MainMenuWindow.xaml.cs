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
using System.Windows.Shapes;

namespace ChudoObuv
{
    public partial class MainMenuWindow : Window
    {
        private User _currentUser;
        private List<Product> _allProducts;

        public MainMenuWindow(User user)
        {
            InitializeComponent();
            _currentUser = user;
            if (_currentUser == null)
            {
                UserNameTb.Text = "Гость";
                UserRoleTb.Text = "";
                FilterPanel.Visibility = Visibility.Collapsed;
            }
            else
            {
                UserNameTb.Text = $"{_currentUser.Surname} {_currentUser.Name} {_currentUser.Patronymic}";
                UserRoleTb.Text = _currentUser.Role.Name;
                if (_currentUser != null && (_currentUser.Role.Name == "Менеджер" || _currentUser.Role.Name == "Администратор"))
                {
                    OrdersBtn.Visibility = Visibility.Visible;
                }
                FilterPanel.Visibility = Visibility.Visible;
            }
            _allProducts = ShoeSalesEntities.GetContext().Products.ToList();
            var categories = ShoeSalesEntities.GetContext().Categories.ToList();
            categories.Insert(0, new Category { IdCategory = -1, Name = "Все категории" });
            CategoryCmb.ItemsSource = categories;
            CategoryCmb.SelectedIndex = 0;
            Filtr();
        }
        private void Filtr()
        {
            if (_allProducts == null || ListTovar == null)
                return;

            var searchList = _allProducts.AsEnumerable();
            if (CategoryCmb.SelectedItem is Category selectedCategory && selectedCategory.IdCategory > 0)
            {
                int categoryId = selectedCategory.IdCategory;
                searchList = searchList.Where(x => x.CategoryId == categoryId);
            }
            if (!string.IsNullOrWhiteSpace(SearchTb.Text))
            {
                string query = SearchTb.Text.ToLower();
                searchList = searchList.Where(x =>(x.Name != null && x.Name.ToLower().Contains(query)) || (x.Description != null && x.Description.ToLower().Contains(query)));
            }
            if (SortCmb.SelectedIndex == 1)
            {
                searchList = searchList.OrderBy(x => x.FinalPrice);
            }
            else if (SortCmb.SelectedIndex == 2)
            {
                searchList = searchList.OrderByDescending(x => x.FinalPrice);
            }
            ListTovar.ItemsSource = searchList.ToList();
        }
        private void SearchTb_TextChanged(object sender, TextChangedEventArgs e)
        {
            Filtr();
        }

        private void CategoryCmb_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Filtr();
        }

        private void SortCmb_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Filtr();
        }

        private void LogoutBtn_Click(object sender, RoutedEventArgs e)
        {
            new AuthorizationWindow().Show();
            Close();
        }
        private void ListViewItem_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            var item = (sender as ListViewItem)?.DataContext as Product;
            if (item != null)
            {
                ProductViewWindow viewWindow = new ProductViewWindow(item, _currentUser);
                viewWindow.ShowDialog();
                _allProducts = ShoeSalesEntities.GetContext().Products.ToList();
                Filtr();
            }
        }

        private void OrdersBtn_Click(object sender, RoutedEventArgs e)
        {
            OrdersWindow ordersWin = new OrdersWindow(_currentUser);
            ordersWin.Show();
            this.Close();
        }
    }
}
