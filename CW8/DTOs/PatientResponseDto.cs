namespace CW8.DTOs;

public record PatientResponseDto(
    string Pesel,
    string FirstName,
    string LastName,
    int Age,
    string Sex,
    List<AdmissionDto> Admissions,
    List<BedAssignmentDto> BedAssignments
);

public record AdmissionDto(
    int Id,
    DateTime AdmissionDate,
    DateTime? DischargeDate,
    WardDto Ward
);

public record BedAssignmentDto(
    int Id,
    DateTime From,
    DateTime? To,
    BedDto Bed
);

public record BedDto(
    int Id,
    BedTypeDto BedType,
    RoomDto Room
);

public record RoomDto(
    string Id,
    bool HasTv,
    WardDto Ward
);

public record WardDto(
    int Id,
    string Name,
    string Description
);

public record BedTypeDto(
    int Id,
    string Name,
    string Description
);