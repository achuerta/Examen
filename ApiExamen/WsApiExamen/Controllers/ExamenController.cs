using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Shared.Entities;
using Shared.Responses;
using WsApiExamen.Data;

namespace WsApiExamen.Controllers;

[ApiController]
[Route("[controller]")]
public class ExamenController(DataContext context) : ControllerBase
{
    private readonly DataContext _context = context;

    [HttpGet]
    public async Task<ActionResult<ActionResponse<List<Examen>>>> GetAsync()
    {
        try
        {
            var result = await _context.tblExamen.ToListAsync();
            if (result.Count <= 0)
            {
                return NotFound(new ActionResponse<List<Examen>> { WasSuccess = true, Message = "No se encontraron examenes", Result = result.ToList() });
            }
            return Ok(new ActionResponse<List<Examen>> { WasSuccess = true, Result = result.ToList() });
        }
        catch (Exception ex)
        {
            return BadRequest(new ActionResponse<Examen> { WasSuccess = false, Message = $"Error {ex.Message}", Result = null });
        }
    }


    [HttpGet("{id}")]
    public async Task<ActionResult<ActionResponse<Examen>>> GetByIdAsync(int id)
    {
        try
        {
            var examen = await _context.tblExamen.FindAsync(id);
            if (examen is null)
            {
                return NotFound(new ActionResponse<Examen> { WasSuccess = true, Message = "No se encontro el examen solicitado", Result = examen });
            }
            return Ok(new ActionResponse<Examen> { WasSuccess = true, Result = examen });
        }
        catch (Exception ex)
        {
            return BadRequest(new ActionResponse<Examen> { WasSuccess = false, Message = $"Error {ex.Message}", Result = null });
        }  
    }


    [HttpPost]
    public async Task<ActionResult<ActionResponse<string>>> AddAsync([FromBody] Examen examen)
    {
        try
        {
            await _context.AddAsync(examen);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            if (ex.InnerException is SqlException sqlEx)
            {
                switch (sqlEx.Number)
                {
                    case 2627:
                    case 2601:
                        return BadRequest(new ActionResponse<Examen> { WasSuccess = false, Message = $"Error: El registro ya existe", Result = null });
                    case 547:
                        return BadRequest(new ActionResponse<Examen> { WasSuccess = false, Message = $"Error: El dato relacionado no existe.", Result = null });
                    default:
                        return BadRequest(new ActionResponse<Examen> { WasSuccess = false, Message = $"Error de SQL: {sqlEx.Message}", Result = null });
                }
            }
            return BadRequest(new ActionResponse<Examen> { WasSuccess = false, Message = $"Error al guardar los cambios en la base de datos.", Result = null });
        }
        catch (Exception ex)
        {
            return BadRequest(new ActionResponse<Examen> { WasSuccess = false, Message = $"Error {ex.Message}", Result = null });
        }
        return Ok(new ActionResponse<string> { WasSuccess = true, Result = "Datos guardados correctamente" });
    }
    [HttpPut]
    public async Task<ActionResult<ActionResponse<string>>> PutAsync([FromBody] Examen examen)
    {
        var examendb = await _context.tblExamen.FindAsync(examen.IdExamen);
        if (examendb is null)
        {
            return NotFound(new ActionResponse<Examen> { WasSuccess = true, Message = "No se encontro el examen solicitado", Result = examendb });
        }

        _context.Entry(examendb).CurrentValues.SetValues(examen);

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            return BadRequest(new ActionResponse<Examen> { WasSuccess = false, Message = $"Error {ex.Message}", Result = null });
        }

        return Ok(new ActionResponse<string> { WasSuccess = true, Result = "Registro Actualizado Correctamente" });
    }
    [HttpDelete("{id}")]
    public async Task<ActionResult<ActionResponse<string>>> DeteleteAsync(int id)
    {
        var examen = await _context.tblExamen.FindAsync(id);
        if (examen is null)
        {
            return NotFound(new ActionResponse<Examen> { WasSuccess = true, Message = "No se encontro el examen solicitado", Result = examen });
        }
        _context.tblExamen.Remove(examen);

        try
        {
            await _context.SaveChangesAsync();
            return Ok(new ActionResponse<string> { WasSuccess = true, Result = "Registro Eliminado Correctamente" });
        }
        catch (DbUpdateException ex)
        {
            return BadRequest($"No se puede eliminar: {ex.InnerException?.Message}");
        }
    }

}
