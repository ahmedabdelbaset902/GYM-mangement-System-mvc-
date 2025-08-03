using Admin_Panal.BL;
using Admin_Panal.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace Admin_Panal.Controllers
{
   
    public class HomeController : Controller
    {
        ConfigContext _configContext;
        private readonly ClsCustomer _clsCustomer;
        private readonly ClsEmployees _clsEmployees;

       
        public HomeController( ConfigContext configContext, ClsCustomer clsCustomer, ClsEmployees clsEmployees    )
        {
            _clsCustomer = clsCustomer;
            _clsEmployees = clsEmployees;
            _configContext = configContext;
       
        }

        public IActionResult Index()
        {
            return View();
        }


        public IActionResult Customers()
        {
            var customers = _configContext.TbCustomers
                .OrderByDescending(c => c.StartDate) // ← لو Id بيزيد تلقائيًا
                .ToList();

            return View(customers);
        }

            [HttpGet]
        public async Task<IActionResult> AddCustomers(int? id)
        {
            if (id == null || id == 0)
            {
                // إضافة جديدة
                return View(new Customers());
            }

            // تعديل: جلب العميل القديم
            var customer = await _configContext.TbCustomers.FindAsync(id);
            if (customer == null)
            {
                return NotFound();
            }

            return View(customer); // عرض بيانات العميل للتعديل
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddCustomers(Customers model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            if (model.CustomerId == 0)
            {
                // إضافة عميل جديد
                _configContext.TbCustomers.Add(model);
            }
            else
            {
                // تعديل عميل موجود
                var customer = await _configContext.TbCustomers.FindAsync(model.CustomerId);
                if (customer == null)
                {
                    return NotFound();
                }

                // تحديث البيانات
                customer.Name = model.Name;
                customer.StartDate = model.StartDate;
                customer.EndDate = model.EndDate;
                customer.Price = model.Price;
                customer.PhoneNumber = model.PhoneNumber;
            }

            await _configContext.SaveChangesAsync();
            return RedirectToAction("Customers");
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteItem(int id)
        {
            
            var customer = await _configContext.TbCustomers.FirstOrDefaultAsync(m => m.CustomerId == id);

            if (customer == null)
            {
                return NotFound(); // إذا لم يتم العثور على العنصر
            }

            
            _configContext.TbCustomers.Remove(customer);
            await _configContext.SaveChangesAsync();

           
            return RedirectToAction("Customers");
        }







    }
}
