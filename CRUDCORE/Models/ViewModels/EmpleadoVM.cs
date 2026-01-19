using Microsoft.AspNetCore.Mvc.Rendering;

namespace CRUDCORE.Models.ViewModels
{
    public class EmpleadoVM
    {
        public Empleado oEMpleado { get; set; }

        public List<SelectListItem> oListaCargo { get; set; }
    }
}
