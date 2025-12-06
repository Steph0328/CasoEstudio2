using Orders.Api.Models;

namespace Orders.Api.Repositories
{
    public interface IOrderRepository
    {
        IEnumerable<Order> GetAll();
        Order? GetById(int id);
        Order Add(Order order);
        void Update(Order order);
    }
}
