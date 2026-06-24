using ECommerceBlazor.Models;

namespace ECommerceBlazor.Services
{
    public class OrderService
    {
        private Order? _lastOrder;
        private int _nextOrderId = 1;

        public void PlaceOrder(Order order)
        {
            order.Id = _nextOrderId++;
            order.OrderDate = DateTime.Now;
            _lastOrder = order;
        }

        public Order? GetLastOrder() => _lastOrder;
    }
}
