using CW8.DTOs;

namespace CW8.Services;

public interface IDbService
{
    Task<List<PatientResponseDto>> GetPatientsAsync(string? search, CancellationToken cancellationToken);
    
    Task<(int AssignmentId, int BedId)?> AssignBedAsync(string id, BedAssignmentRequestDto request, CancellationToken cancellationToken = default);
}