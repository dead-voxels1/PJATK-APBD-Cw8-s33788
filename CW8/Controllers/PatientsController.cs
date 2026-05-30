using CW8.DTOs;
using CW8.Services;
using Microsoft.AspNetCore.Mvc;

namespace CW8.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PatientsController(IDbService dbService) :  ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetPatients([FromQuery] string? search, CancellationToken cancellationToken)
    {
        var result = await dbService.GetPatientsAsync(search, cancellationToken);
        return Ok(result);
    }
    
    [HttpPost("{id}/bedassignments")]
    public async Task<IActionResult> AssignBed(string id, [FromBody] BedAssignmentRequestDto request, CancellationToken cancellationToken)
    {
        try
        {
            var result = await dbService.AssignBedAsync(id, request, cancellationToken);
            if (result == null)
            {
                return NotFound($"Nie znaleziono wolnego łóżka typu '{request.BedType}' na oddziale '{request.Ward}' we wskazanym przedziale czasowym.");
            }

            return Created(string.Empty, new
            {
                Message = $"Pomyślnie przypisano łóżko dla pacjenta (PESEL: {id}).",
                BedAssignmentId = result.Value.AssignmentId,
                BedId = result.Value.BedId
            });

        }
        catch (ArgumentException)
        {
            return NotFound($"Pacjent o numerze PESEL '{id}' nie istnieje w bazie danych.");
        }
    }
    
}