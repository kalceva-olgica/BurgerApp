using BurgerApp.DataAccess.Interfaces;
using BurgerApp.Domain;

namespace BurgerApp.DataAccess.Repositories
{
    public class OrderBurgerRepository : IRepository<OrderBurger>, IOrderBurgerRepository
    {
        private readonly BurgerAppDbContext _context;
        public OrderBurgerRepository(BurgerAppDbContext context)
        {
            _context = context;
        }

        public void Add(OrderBurger entity)
        {
            _context.OrderBurgers.Add(entity);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var orderBurger = GetById(id);
                if (orderBurger != null)
                {
                   _context.OrderBurgers.Remove(orderBurger);
                   _context.SaveChanges();
                }
        }

        public IEnumerable<OrderBurger> GetAll()
        {
            return _context.OrderBurgers.ToList();
        }

        public OrderBurger GetById(int id)
        {
            return _context.OrderBurgers
                .FirstOrDefault(ob => ob.OrderId == id);
        }

        public void Update(OrderBurger entity)
        {

                var existingOrderBurger = GetById(entity.OrderId);
                if (existingOrderBurger != null)
                {
                    existingOrderBurger.Quantity = entity.Quantity;
                    _context.SaveChanges();
                }
        }

        public void UpdateOrderBurgers(int orderId, List<(int BurgerId, int Quantity)> burgerQuantities)
        {
            var existingOrderBurgers = _context.OrderBurgers
                                           .Where(ob => ob.OrderId == orderId)
                                           .ToList();
            _context.OrderBurgers.RemoveRange(existingOrderBurgers);

            foreach (var (burgerId, quantity) in burgerQuantities)
            {
                _context.OrderBurgers.Add(new OrderBurger
                {
                    OrderId = orderId,
                    BurgerId = burgerId,
                    Quantity = quantity
                });
            }

            _context.SaveChanges();
        }

        
    }
}
