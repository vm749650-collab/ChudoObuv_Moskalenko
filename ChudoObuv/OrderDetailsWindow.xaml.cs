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
    public partial class OrderDetailsWindow : Window
    {
        private Order _currentOrder;
        private User _currentUser;
        private List<OrderItem> _items;

        public OrderDetailsWindow(Order order, User user)
        {
            InitializeComponent();
            _currentOrder = order;
            _currentUser = user;

            HeaderTb.Text = $"Состав заказа №{_currentOrder.IdOrder}";

            if (_currentUser.Role.Name != "Администратор")
            {
                DeleteItemBtn.Visibility = Visibility.Collapsed;
            }
            else
            {
                DateEditPanel.Visibility = Visibility.Visible;
                OrderDatePicker.SelectedDate = _currentOrder.DateOrder;
            }

            LoadItems();
        }

        private void LoadItems()
        {
            var context = ShoeSalesEntities.GetContext();
            _items = context.OrderItems
                .Include("Product.Production")
                .Include("Size")
                .Where(oi => oi.OrderId == _currentOrder.IdOrder)
                .ToList();

            ItemsList.ItemsSource = _items;

            decimal total = _items.Sum(oi => oi.Price * oi.Quantity);
            TotalAmountTb.Text = $"{total:N0} руб.";
        }

        private void DeleteItemBtn_Click(object sender, RoutedEventArgs e)
        {
            if (ItemsList.SelectedItem is OrderItem selectedItem)
            {
                var result = MessageBox.Show("Вы уверены, что хотите удалить эту позицию из заказа?",
                                             "Внимание", MessageBoxButton.YesNo, MessageBoxImage.Warning);
                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        var context = ShoeSalesEntities.GetContext();
                        var itemToDelete = context.OrderItems.FirstOrDefault(oi => oi.IdOrderItem == selectedItem.IdOrderItem);

                        if (itemToDelete != null)
                        {
                            context.OrderItems.Remove(itemToDelete);
                            context.SaveChanges();
                        }
                        LoadItems();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка удаления: " + ex.Message);
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите позицию для удаления.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
        private void SaveDateBtn_Click(object sender, RoutedEventArgs e)
        {
            if (OrderDatePicker.SelectedDate == null)
            {
                MessageBox.Show("Выберите корректную дату.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var context = ShoeSalesEntities.GetContext();
                var orderToUpdate = context.Orders.FirstOrDefault(o => o.IdOrder == _currentOrder.IdOrder);

                if (orderToUpdate != null)
                {
                    orderToUpdate.DateOrder = OrderDatePicker.SelectedDate.Value;
                    context.SaveChanges();
                    _currentOrder.DateOrder = orderToUpdate.DateOrder;
                    MessageBox.Show("Дата заказа успешно изменена!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (System.Exception ex)
            {
                MessageBox.Show("Ошибка при обновлении даты: " + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}