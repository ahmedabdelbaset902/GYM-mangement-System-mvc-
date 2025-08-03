using Microsoft.EntityFrameworkCore;
using Admin_Panal.Model;

namespace Admin_Panal.BL
{
    public class ClsCustomer
    {
        private readonly ConfigContext _context;

        public ClsCustomer(ConfigContext context)
        {
            _context = context;
        }

        public List<Customers> GetData()
        {
            try
            {
                return _context.TbCustomers.ToList();
            }
            catch
            {
                return new List<Customers>();
            }
        }

        public Customers GetById(int id)
        {
            try
            {
                return _context.TbCustomers.FirstOrDefault(a => a.CustomerId == id);
            }
            catch
            {
                return null; 
            }
        }

        public bool Delete(int id)
        {
            try
            {
                var category = GetById(id);
                if (category != null)
                {
                    _context.TbCustomers.Remove(category);
                    _context.SaveChanges();
                    return true;
                }
                return false; 
            }
            catch
            {
                return false;
            }
        }




    }
}
