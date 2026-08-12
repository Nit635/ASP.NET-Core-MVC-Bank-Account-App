using Microsoft.AspNetCore.Mvc;
using NewBankMvc.Repository;
using NewBankMvc.Models;
namespace NewBankMvc.Controllers
{
    public class AccountController : Controller
    {
        private readonly AccountRepository repo;

        public AccountController(AccountRepository repository)
        {
            repo = repository;
        }

        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(Account account)
        {
            if (ModelState.IsValid)
            {
                repo.Save(account);
                return RedirectToAction("Success");
            }
            return View(account);
        }
            
       public IActionResult Success()
        {
            return View();
        }
    }
}
