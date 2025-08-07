using BurgerApp.DataAccess.Interfaces;
using BurgerApp.Domain;

namespace BurgerApp.DataAccess.Repositories
{
    public class LocationRepository : IRepository<Location>
    {
        private readonly BurgerAppDbContext _context;

        public LocationRepository(BurgerAppDbContext context)
        {
            _context = context;
        }
        public LocationRepository() { }
        public IEnumerable<Location> GetAll()
        {
            return _context.Location.ToList();
        }

        public Location GetById(int id)
        {
            return _context.Location.FirstOrDefault(x => x.Id == id);
        }

        public void Add(Location entity)
        {
            _context.Location.Add(entity);
            _context.SaveChanges();
        }
        public void Update(Location entity)
        {
            _context.Location.Update(entity);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var locationDb = GetById(id);
            if (locationDb != null)
            {
                _context.Location.Remove(locationDb);
                _context.SaveChanges();
            }
        }




    }
}
