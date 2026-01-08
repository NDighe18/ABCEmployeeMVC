using ABCEmployeeMVC.Models;
using DAL.Interface;
using DAL.Models;
using Microsoft.AspNetCore.Mvc;

namespace ABCEmployeeMVC.Controllers
{
    public class UserController : Controller
    {
        public readonly IRepository _rep;
        public UserController(IRepository rep)
        {
            _rep = rep;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var users = await _rep.GetUsersList(); // returns List<UserDetails>
            return View(users);                   
        }


        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]

        public async Task<IActionResult> Create(User user)
        {
            if (!ModelState.IsValid)
            {
                return View(user);
            }

            //  Map UI model → DAL model
            DAL.Models.UserDetails u = new DAL.Models.UserDetails
            {
                FirstName = user.FirstName,
                LastName = user.LastName,
                EmailId = user.EmailId,
                Password = user.Password,
                IsActive = true
            };

            var res = await _rep.AddUser(u);
            if (res)
            {
                return RedirectToAction("Index");
            }
            TempData["mesage"] = "unable to add the user";
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> EditUser(int id)
        {
            UserDetails user = await _rep.GetUser(id);
            return View(user);
        }

        [HttpPost]
        public async Task<IActionResult> EditUser(User user)
        {
            if (!ModelState.IsValid)
            {
                return View(user);
            }

            //  Map UI model → DAL model
            DAL.Models.UserDetails u = new DAL.Models.UserDetails
            {
                FirstName = user.FirstName,
                LastName = user.LastName,
                EmailId = user.EmailId,
                Password = user.Password,
                IsActive = true
            };

            var res = await _rep.EditUser(u);
            if (res)
            {
                return RedirectToAction("Index");
            }
            TempData["mesage"] = "unable to update the user";
            return View();
        }

    }
}
