using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;
using MvcTraining.Entities;
using MvcTraining.Mappings;
using MvcTraining.Models;

namespace MvcTraining.Controllers
{
    public class EditCompanyController : BaseController
    {
        public async Task<ActionResult> Index()
        {
            return View(await DbContext.Companies
                .Select(c => new IndexCompanyModel
                {
                    Id = c.Id,
                    Name = c.Name,
                    AddressCity = c.Address.City
                }).ToListAsync());
        }

        public ActionResult Create()
        {
            return View(new CreateCompanyModel());
        }

        [HttpPost]
        public async Task<ActionResult> Create(CreateCompanyModel model)
        {
            if (ModelState.IsValid)
            {
                var company = model.ToCompany();
                DbContext.Companies.Add(company);
                await DbContext.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            return View(model);
        }

        public async Task<ActionResult> Edit(long id)
        {
            var company = await GetCompanyAsync(id);
            return View(company.ToEditCompanyModel());
        }

        private async Task<Company> GetCompanyAsync(long id)
        {
            var company = await DbContext.Companies.SingleAsync(c => c.Id == id);
            return company;
        }

        [HttpPost]
        public async Task<ActionResult> Edit(long id, EditCompanyModel model)
        {
            if (ModelState.IsValid)
            {
                var company = await GetCompanyAsync(id);
                model.ApplyTo(company);
                await DbContext.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            return View(model);
        }

        public async Task<ActionResult> Details(long id)
        {
            var company = await GetCompanyAsync(id);
            return View(company);
        }
    }
}