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
    public partial class OrdersWindow : Window
    {
        private User _currentUser;

        public OrdersWindow(User user)
        {
            InitializeComponent();
            _currentUser = user;

            if (_currentUser.Role.Name != "Администратор")
            {
                DeleteOrderBtn.Visibility = Visibility.Collapsed;
            }

            LoadOrders();
        }

        private void LoadOrders()
        {
            OrdersList.ItemsSource = ShoeSalesEntities.GetContext().Orders
                .Include("User")
                .OrderByDescending(o => o.DateOrder)
                .ToList();
        }

        private void BackBtn_Click(object sender, RoutedEventArgs e)
        {
            new MainMenuWindow(_currentUser).Show();
            this.Close();
        }

        private void ViewOrderBtn_Click(object sender, RoutedEventArgs e)
        {
            var order = (sender as Button).DataContext as Order;
            if (order != null)
            {
                OrderDetailsWindow detailsWin = new OrderDetailsWindow(order, _currentUser);
                detailsWin.ShowDialog();
                LoadOrders();
            }
        }

        private void DeleteBtn_Click(object sender, RoutedEventArgs e)
        {
            if (OrdersList.SelectedItem is Order selectedOrder)
            {
                var result = MessageBox.Show($"Вы уверены, что хотите удалить заказ №{selectedOrder.IdOrder}?\nВсе товарные позиции этого заказа также будут удалены.",
                                             "Внимание", MessageBoxButton.YesNo, MessageBoxImage.Warning);
                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        var context = ShoeSalesEntities.GetContext();

                        // 1. Сначала принудительно удаляем все товары из этого заказа
                        var itemsToDelete = context.OrderItems.Where(oi => oi.OrderId == selectedOrder.IdOrder).ToList();
                        foreach (var item in itemsToDelete)
                        {
                            context.OrderItems.Remove(item);
                        }

                        // 2. Затем удаляем сам заказ
                        var orderToDelete = context.Orders.FirstOrDefault(o => o.IdOrder == selectedOrder.IdOrder);
                        if (orderToDelete != null)
                        {
                            context.Orders.Remove(orderToDelete);
                        }

                        context.SaveChanges();
                        LoadOrders();
                    }
                    catch (System.Exception ex)
                    {
                        MessageBox.Show("Ошибка удаления: " + ex.Message);
                    }
                }
            }
            else
            {
                MessageBox.Show("Пожалуйста, выберите заказ из списка (кликните по нему один раз).", "Внимание", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
    }
}