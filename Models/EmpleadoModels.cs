namespace HierarchyApp.Web.Models;

public class Empleado
{
    public int Id { get; set; }
    public string Puesto { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public int? IdJefe { get; set; }
}

public class EmpleadoNodo : Empleado
{
    public int Nivel { get; set; }
    public string Ruta { get; set; } = string.Empty;
    public List<EmpleadoNodo> Hijos { get; set; } = new();
}

public class EmpleadoFormViewModel
{
    public Empleado Empleado { get; set; } = new();
    public List<Empleado> TodosLosEmpleados { get; set; } = new();
}
