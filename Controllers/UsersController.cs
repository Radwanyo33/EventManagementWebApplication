using Microsoft.AspNetCore.Mvc;
using EventPlannerWebApplication.Models;
using EventPlannerWebApplication.Data;

namespace EventPlannerWebApplication.Controllers
{
    public class UsersController : Controller
    {
        private readonly SampleData _data;

        public UsersController()
        {
            _data = new SampleData();
        }

        public IActionResult Index()
        {
            return View(_data.Users);
        }
    }
}