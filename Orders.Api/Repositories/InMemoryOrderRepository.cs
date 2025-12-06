using Orders.Api.Models;

namespace Orders.Api.Repositories
{
    public class InMemoryOrderRepository : IOrderRepository
    {
        private readonly List<Order> _orders = new();
        private int _nextId = 1;

        public IEnumerable<Order> GetAll()
        {
            return _orders;
        }

        public Order? GetById(int id)
        {
            return _orders.FirstOrDefault(o => o.Id == id);
        }

        public Order Add(Order order)
        {
            order.Id = _nextId++;
            _orders.Add(order);
            return order;
        }

        public void Update(Order order)
        {
            var existing = GetById(order.Id);
            if (existing == null) return;

            existing.Status = order.Status;
            existing.Items = order.Items;
        }
    }
}
