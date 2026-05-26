using Microsoft.AspNetCore.Mvc;
using MvcCoreAWSDynamoDb.Models;
using MvcCoreAWSDynamoDb.Services;

namespace MvcCoreAWSDynamoDb.Controllers
{
    public class CochesController : Controller
    {
        private ServiceDynamoDb service;
        public CochesController(ServiceDynamoDb service)
        {
            this.service = service;
        }

        public async Task<IActionResult> Index()
        {
            List<Coche> coches = await this.service.GetCochesAsync();
            return View(coches);
        }

        public async Task<IActionResult> Details(int idcoche)
        {
            Coche coche = await this.service.FindCocheAsync(idcoche);
            return View(coche);
        }

        public async Task<IActionResult> Delete(int idcoche)
        {
            await this.service.DeleteCocheAsync(idcoche);
            return RedirectToAction("Index");
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Coche car, string motor, string tipo, int caballos,
            int potencia)
        {
            if (motor != null)
            {
                car.Motor = new Motor
                {
                    Tipo = tipo,
                    Caballos = caballos,
                    Potencia = potencia
                };
            }
            await this.service.CreateCocheAsync(car);
            return RedirectToAction("Index");
        }

        public IActionResult Buscador()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Buscador(string marca)
        {
            List<Coche> coches = await this.service.GetCochesMarcaAsync(marca);
            return View(coches);
        }
    }
}
