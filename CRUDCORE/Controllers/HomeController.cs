using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using System.Linq;
using CRUDCORE.Models;
using CRUDCORE.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace CRUDCORE.Controllers
{
    public class HomeController : Controller
    {
        private readonly EmpresaDbContext _DBContext;
        public HomeController(EmpresaDbContext context)
        {
            _DBContext = context;
        }
        public IActionResult Index()
        {
            //Trayendo todos los empleados de la tabla Empleado
            List<Empleado> listaEmpleados = _DBContext.Empleados.Include(c => c.oCargo).ToList();
            return View(listaEmpleados);
        }

        //esto devuelve un empleado vacio y la lista de cargos
        [HttpGet]
        public IActionResult EmpleadoDetalle(int idEmpleado)
        {
            EmpleadoVM oEmpleadoVM = new EmpleadoVM()
            {
                oEMpleado = new Empleado(),
                oListaCargo = _DBContext.Cargos.Select(cargo => new SelectListItem()
                {
                    Text = cargo.Descripcion,
                    Value = cargo.IdCargo.ToString()
                }).ToList()
            };

            if (idEmpleado != 0)
            {
                oEmpleadoVM.oEMpleado = _DBContext.Empleados.Find(idEmpleado);
            }

            return View(oEmpleadoVM);
        }

        //esto inserta el empleado en la base de datos
        [HttpPost]
        public IActionResult Empleado_Detalle(EmpleadoVM oEmpleadoVM)
        {
            if (oEmpleadoVM.oEMpleado.IdEmpleado == 0)
            {
                _DBContext.Empleados.Add(oEmpleadoVM.oEMpleado);
            }else
            {
                _DBContext.Empleados.Update(oEmpleadoVM.oEMpleado);
            }

            _DBContext.SaveChanges();

            return RedirectToAction("Index","Home");
        }

        //metodo para eliminar empleado
        [HttpGet]
        public IActionResult Eliminar(int idEmpleado)
        {
            Empleado oEmpleado = _DBContext.Empleados.Include(c => c.oCargo).Where(e => e.IdEmpleado == idEmpleado).FirstOrDefault();
            return View(oEmpleado);
        }

        [HttpPost]
        public IActionResult Eliminar(Empleado oEmpleado)
        {
            _DBContext.Empleados.Remove(oEmpleado);
            _DBContext.SaveChanges();
            return RedirectToAction("Index","Home");
        }
    }
}
