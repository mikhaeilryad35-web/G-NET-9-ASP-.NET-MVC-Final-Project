using GymManagement.DAL.Models;
using GymManagement.DAL.UnitOfWork;
using Microsoft.AspNetCore.Mvc;

namespace G_NET_9_ASP_.NET_MVC_Final_Project.Controllers
{
    public class MemberController : Controller
    {
        private readonly IUnitOfWork _unit;

        public MemberController(IUnitOfWork unit)
        {
            _unit = unit;
        }

        public IActionResult Index()
        {
            return View(_unit.Members.GetAll());
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Member member)
        {
            if (ModelState.IsValid)
            {
                _unit.Members.Add(member);
                _unit.Complete();

                return RedirectToAction(nameof(Index));
            }

            return View(member);
        }
    }
}
