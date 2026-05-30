using CW8.DTOs;
using CW8.Models;
using Microsoft.EntityFrameworkCore;

namespace CW8.Services;

public class DbService(HospitalDbContext ctx) : IDbService
{
    public async Task<List<PatientResponseDto>> GetPatientsAsync(string? search, CancellationToken cancellationToken)
    {
        var query = ctx.Patients.AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var searchTerm = $"%{search}%";
            query = query.Where(p =>
                EF.Functions.Like(p.FirstName, searchTerm) ||
                EF.Functions.Like(p.LastName, searchTerm));
        }

        return await query.Select(p => new PatientResponseDto(
            p.Pesel,
            p.FirstName,
            p.LastName,
            p.Age,
            p.Sex ? "Male" : "Female",
            p.Admissions.Select(a => new AdmissionDto(
                a.Id,
                a.AdmissionDate,
                a.DischargeDate,
                new WardDto(a.Ward.Id, a.Ward.Name, a.Ward.Description)
            )).ToList(),
            p.BedAssignments.Select(ba => new BedAssignmentDto(
                ba.Id,
                ba.From,
                ba.To,
                new BedDto(
                    ba.Bed.Id,
                    new BedTypeDto(ba.Bed.BedType.Id, ba.Bed.BedType.Name, ba.Bed.BedType.Description),
                    new RoomDto(
                        ba.Bed.Room.Id,
                        ba.Bed.Room.HasTv,
                        new WardDto(ba.Bed.Room.Ward.Id, ba.Bed.Room.Ward.Name, ba.Bed.Room.Ward.Description)
                    )
                )
            )).ToList()
        )).ToListAsync(cancellationToken);
    }

    public async Task<(int AssignmentId, int BedId)?> AssignBedAsync(string id, BedAssignmentRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var patientExists = await ctx.Patients.AnyAsync(p => p.Pesel == id, cancellationToken);
        if (!patientExists)
        {
            throw new ArgumentException("PatientNotFound");
        }
        DateTime requestTo = request.To ?? DateTime.MaxValue;

        using var transaction = await ctx.Database.BeginTransactionAsync(cancellationToken);
        try
        {
            var availableBed = await ctx.Beds
                .Where(b => b.Room.Ward.Name == request.Ward && b.BedType.Name == request.BedType)
                .Where(b => b.BedAssignments.All(ba =>
                    (ba.To != null && ba.To <= request.From) || (ba.From >= requestTo)
                ))
                .FirstOrDefaultAsync(cancellationToken);

            if (availableBed == null)
            {
                return null;
            }

            var newAssignment = new BedAssignment
            {
                PatientPesel = id,
                BedId = availableBed.Id,
                From = request.From,
                To = request.To
            };

            ctx.BedAssignments.Add(newAssignment);
            await ctx.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return (newAssignment.Id, availableBed.Id);
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }

}