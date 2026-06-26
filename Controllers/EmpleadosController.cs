using HierarchyApp.Web.Models;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;
using System.Text.Json;

namespace HierarchyApp.Web.Controllers;

public class EmpleadosController : Controller
{
    private readonly IHttpClientFactory _clientFactory;
    private readonly JsonSerializerOptions _jsonOptions = new() { PropertyNameCaseInsensitive = true };

    public EmpleadosController(IHttpClientFactory clientFactory)
        => _clientFactory = clientFactory;

    private HttpClient GetClient() => _clientFactory.CreateClient("HierarchyAPI");

    // ── INDEX: muestra el árbol ──────────────────────────────────────────────
    public async Task<IActionResult> Index()
    {
        var client = GetClient();
        var flatList = await client.GetFromJsonAsync<List<EmpleadoNodo>>("api/empleados/hierarchy", _jsonOptions)
                       ?? new List<EmpleadoNodo>();

        // Construir árbol en memoria a partir de la lista plana ordenada por Ruta
        var lookup = flatList.ToDictionary(e => e.Id);
        var roots  = new List<EmpleadoNodo>();

        foreach (var node in flatList)
        {
            if (node.IdJefe is null || !lookup.ContainsKey(node.IdJefe.Value))
                roots.Add(node);
            else
                lookup[node.IdJefe.Value].Hijos.Add(node);
        }

        return View(roots);
    }

    // ── CREATE GET ───────────────────────────────────────────────────────────
    public async Task<IActionResult> Create()
    {
        var vm = new EmpleadoFormViewModel
        {
            TodosLosEmpleados = await GetAllEmpleadosAsync()
        };
        return View(vm);
    }

    // ── CREATE POST ──────────────────────────────────────────────────────────
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(EmpleadoFormViewModel vm)
    {
        var client = GetClient();
        var payload = new { vm.Empleado.Puesto, vm.Empleado.Nombre, vm.Empleado.IdJefe };
        var response = await client.PostAsJsonAsync("api/empleados", payload);

        if (response.IsSuccessStatusCode)
            return RedirectToAction(nameof(Index));

        vm.TodosLosEmpleados = await GetAllEmpleadosAsync();
        ModelState.AddModelError("", "Error al crear el empleado.");
        return View(vm);
    }

    // ── EDIT GET ─────────────────────────────────────────────────────────────
    public async Task<IActionResult> Edit(int id)
    {
        var client   = GetClient();
        var empleado = await client.GetFromJsonAsync<Empleado>($"api/empleados/{id}", _jsonOptions);
        if (empleado is null) return NotFound();

        var vm = new EmpleadoFormViewModel
        {
            Empleado          = empleado,
            TodosLosEmpleados = (await GetAllEmpleadosAsync()).Where(e => e.Id != id).ToList()
        };
        return View(vm);
    }

    // ── EDIT POST ────────────────────────────────────────────────────────────
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, EmpleadoFormViewModel vm)
    {
        var client  = GetClient();
        var payload = new { vm.Empleado.Puesto, vm.Empleado.Nombre, vm.Empleado.IdJefe };
        var response = await client.PutAsJsonAsync($"api/empleados/{id}", payload);

        if (response.IsSuccessStatusCode)
            return RedirectToAction(nameof(Index));

        vm.TodosLosEmpleados = (await GetAllEmpleadosAsync()).Where(e => e.Id != id).ToList();
        ModelState.AddModelError("", "Error al actualizar el empleado.");
        return View(vm);
    }

    // ── DELETE GET ───────────────────────────────────────────────────────────
    public async Task<IActionResult> Delete(int id)
    {
        var client   = GetClient();
        var empleado = await client.GetFromJsonAsync<Empleado>($"api/empleados/{id}", _jsonOptions);
        if (empleado is null) return NotFound();
        return View(empleado);
    }

    // ── DELETE POST ──────────────────────────────────────────────────────────
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var client = GetClient();
        await client.DeleteAsync($"api/empleados/{id}");
        return RedirectToAction(nameof(Index));
    }

    // ── HELPER ───────────────────────────────────────────────────────────────
    private async Task<List<Empleado>> GetAllEmpleadosAsync()
    {
        var client = GetClient();
        return await client.GetFromJsonAsync<List<Empleado>>("api/empleados", _jsonOptions)
               ?? new List<Empleado>();
    }
}
