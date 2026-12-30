using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace UnivManagement.Controllers
{
    // Home page of the Accommodation module (Group 5).
    // The view only shows the tables the logged-in user's role is allowed to see.
    public class AccommodationController : Controller
    {
        [Authorize]
        public IActionResult Index()
        {
            return View();
        }
    }
}