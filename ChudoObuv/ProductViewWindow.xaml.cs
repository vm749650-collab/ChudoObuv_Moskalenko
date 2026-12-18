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
    public partial class ProductViewWindow : Window
    {
        private Product _currentProduct;
        private User _currentUser;

        public ProductViewWindow(Product product, User user)
        {
            InitializeComponent();
            _currentProduct = product;
            _currentUser = user;

            DataContext = _currentProduct;
            var availableSizes = ShoeSalesEntities.GetContext().StockProductItems
                .Where(s => s.ProductId == _currentProduct.IdProduct && s.Quantity > 0)
                .ToList();

            SizeCmb.ItemsSource = availableSizes;
            if (availableSizes.Count == 0)
            {
                OrderBtn.IsEnabled = false;
                OrderBtn.Content = "Нет в наличии";
                OrderBtn.Background = System.Windows.Media.Brushes.Gray;
            }
            else if (_currentUser == null)
            {
                OrderBtn.IsEnabled = false;
                OrderBtn.Content = "Войдите для заказа";
                OrderBtn.Background = System.Windows.Media.Brushes.Gray;
            }
        }

        private void OrderBtn_Click(object sender, RoutedEventArgs e)
        {
            if (SizeCmb.SelectedItem == null)
            {
                MessageBox.Show("Пожалуйста, выберите размер.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var selectedStock = SizeCmb.SelectedItem as StockProductItem;
            if (!int.TryParse(QuantityTb.Text, out int quantity) || quantity <= 0)
            {
                MessageBox.Show("Введите корректное положительное количество.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (quantity > selectedStock.Quantity)
            {
                MessageBox.Show($"На складе доступно только {selectedStock.Quantity} пар этого размера.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var context = ShoeSalesEntities.GetContext();
                var newOrder = new Order
                {
                    DateOrder = DateTime.Today,
                    UserId = _currentUser.IdUser
                };
                context.Orders.Add(newOrder);
                context.SaveChanges();
                var orderItem = new OrderItem
                {
                    OrderId = newOrder.IdOrder,
                    ProductId = _currentProduct.IdProduct,
                    SizeId = selectedStock.SizeId,
                    Quantity = quantity,
                    Price = _currentProduct.FinalPrice
                };
                context.OrderItems.Add(orderItem);
                selectedStock.Quantity -= quantity;

                context.SaveChanges();

                MessageBox.Show("Заказ успешно оформлен!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при оформлении заказа: " + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void SizeCmb_SelectionChanged (object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if(SizeCmb.SelectedItem is StockProductItem selectedStock)
            {
                StockInfoTb.Text = $"В наличии: {selectedStock.Quantity} пар";
            }
            else
            {
                StockInfoTb.Text = " ";
            }
        }
    }
}
