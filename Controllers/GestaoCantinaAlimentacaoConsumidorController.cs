using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace UnivManagement.Controllers
{
    public class GestaoCantinaAlimentacaoConsumidorController : Controller
    {
        [Authorize(Roles = "ClienteCantina")]
        public IActionResult Index()
        {
            return View();
        }
    }
}
