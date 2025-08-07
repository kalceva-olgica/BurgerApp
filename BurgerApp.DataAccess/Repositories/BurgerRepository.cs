using BurgerApp.DataAccess.Interfaces;
using BurgerApp.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BurgerApp.DataAccess.Repositories
{
    public class BurgerRepository : IRepository<Burger>
    {
        private readonly BurgerAppDbContext _context;

        public BurgerRepository(BurgerAppDbContext context)
        {
            _context = context;
        }

        public BurgerRepository() { }

        public IEnumerable<Burger> GetAll()
        {
            return _context.Burger.ToList();
        }

        public Burger GetById(int id)
        {
            return _context.Burger.FirstOrDefault(b => b.Id == id);
        }

        public void Add(Burger entity)
        {
            _context.Burger.Add(entity);
            _context.SaveChanges();
        }

        public void Update(Burger entity)
        {
            _context.Burger.Update(entity);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var burgerDb = GetById(id);
            if (burgerDb != null)
            {
                _context.Burger.Remove(burgerDb);
                _context.SaveChanges();
            }
        }
    }
}
