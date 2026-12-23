using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace UnivManagement.Controllers
{
    [Authorize(Roles = "AdminCantina,GestorCantina")]
    public class GestaoCantinaAlimentacaoAdminController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Funcionario()
        {
            return View();
        }
        public IActionResult ServicoFuncionario()
        {
            return View();
        }
    }
}
