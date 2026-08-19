using AppLoginCore.Repository;
using Microsoft.AspNetCore.Mvc;

namespace AppLoginCore.Controllers
{
    [Area("Colaborador")]
    public class ClienteController : Controller
    {
        _clienteRepository = ClienteRepository;
    }
       public IActionResult Index()
        {
            return View(_clienteRepository.ObterTodosClientes());
        }
    }
}