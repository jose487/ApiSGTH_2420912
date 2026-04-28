using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/[controller]")]
public class PacientesController : ControllerBase
{
    private readonly AppDbContext _context;

    // lista de médicos válidos
    private readonly string[] medicosValidos =
    { "MED-1010", "MED-2020", "MED-3030", "MED-4040", "MED-5050" };

    public PacientesController(AppDbContext context)
    {
        _context = context;
    }

    // 🔥 POST
    [HttpPost]
    public async Task<IActionResult> Post(Paciente paciente)
    {
        // ❌ validar médico
        if (!medicosValidos.Contains(paciente.MedicoResponsable))
            return Unauthorized("Médico no autorizado");

        // ❌ validar gravedad 5
        if (paciente.NivelGravedad == 5 && paciente.Estado == "En espera")
        {
            int count = await _context.Pacientes
                .CountAsync(p => p.NivelGravedad == 5 && p.Estado == "En espera");

            if (count >= 5)
                return BadRequest("Capacidad máxima alcanzada. Redirección inmediata a otro hospital sugerida");
        }

        // 🔥 generar ID PAC-2026-XXX
        int correlativo = _context.Pacientes.Count() + 1;
        paciente.IdPaciente = $"PAC-2026-{correlativo:D3}";

        paciente.FechaIngreso = DateTime.Now;

        _context.Pacientes.Add(paciente);
        await _context.SaveChangesAsync();

        return Ok(paciente);
    }

    // 🔥 GET (con algoritmo manual)
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Paciente>>> Get()
    {
        var lista = await _context.Pacientes.ToListAsync();

        // 🔥 burbuja (sin OrderBy)
        for (int i = 0; i < lista.Count - 1; i++)
        {
            for (int j = 0; j < lista.Count - i - 1; j++)
            {
                bool cambiar = false;

                if (lista[j].NivelGravedad < lista[j + 1].NivelGravedad)
                    cambiar = true;

                else if (lista[j].NivelGravedad == lista[j + 1].NivelGravedad &&
                         lista[j].FechaIngreso > lista[j + 1].FechaIngreso)
                    cambiar = true;

                if (cambiar)
                {
                    var temp = lista[j];
                    lista[j] = lista[j + 1];
                    lista[j + 1] = temp;
                }
            }
        }

        return lista;
    }
}