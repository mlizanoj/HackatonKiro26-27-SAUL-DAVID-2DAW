using System.Globalization;
using Donations.Web.Data;
using Donations.Web.Domain;

namespace Donations.Web.Services;

/// <summary>Alta y consulta de Donantes (Req 2.1 a 2.5, 7.3 a 7.5).</summary>
public sealed class DonorService(Database database, TimeProvider timeProvider, AuditService audit)
{
    public const string PolicyVersion = "2025-borrador-1";

    private const string SelectDonor = "SELECT Id, Type, Name, LastNames, Nif, FiscalAddress FROM Donors";

    public IReadOnlyList<Donor> List()
    {
        using var session = database.Open();
        return session.Query($"{SelectDonor} ORDER BY Name, LastNames", Map);
    }

    public Donor? Get(int donorId)
    {
        using var session = database.Open();
        return session.QuerySingleOrDefault($"{SelectDonor} WHERE Id = ?1", Map, donorId);
    }

    public Result<Donor> Create(DonorInput input)
    {
        var errors = Validate(input);
        if (errors.Count > 0)
        {
            return Result<Donor>.Fail(errors);
        }

        var type = input.Type!.Value;
        var lastNames = type == DonorType.Individual ? input.LastNames!.Trim() : null;
        var nif = NifValidator.Normalize(input.Nif);
        var acceptedAt = timeProvider.GetUtcNow().UtcDateTime.ToString("O", CultureInfo.InvariantCulture);

        try
        {
            using var session = database.Open();
            var id = session.Insert(
                """
                INSERT INTO Donors (Type, Name, LastNames, Nif, FiscalAddress, PrivacyAcceptedAtUtc, PolicyVersion)
                VALUES (?1, ?2, ?3, ?4, ?5, ?6, ?7)
                """,
                type.ToString(), input.Name!.Trim(), lastNames, nif, input.FiscalAddress!.Trim(), acceptedAt, PolicyVersion);

            audit.Record(AuditActions.DonorRegistered, checked((int)id));
            return Result<Donor>.Ok(new Donor(checked((int)id), type, input.Name.Trim(), lastNames, nif, input.FiscalAddress.Trim()));
        }
        catch (SqliteException ex) when (ex.IsConstraintViolation)
        {
            return Result<Donor>.Fail(nameof(input.Nif), "Ya existe un donante registrado con ese NIF.");
        }
    }

    private static List<FieldError> Validate(DonorInput input)
    {
        var errors = new List<FieldError>();
        if (input.Type is null)
        {
            errors.Add(new FieldError(nameof(input.Type), "Elija si el donante es una persona física o jurídica."));
        }

        if (string.IsNullOrWhiteSpace(input.Name))
        {
            errors.Add(new FieldError(nameof(input.Name), "Indique el nombre o la razón social."));
        }

        if (input.Type == DonorType.Individual && string.IsNullOrWhiteSpace(input.LastNames))
        {
            errors.Add(new FieldError(nameof(input.LastNames), "Indique los apellidos de la persona donante."));
        }

        if (string.IsNullOrWhiteSpace(input.FiscalAddress))
        {
            errors.Add(new FieldError(nameof(input.FiscalAddress), "Indique el domicilio fiscal."));
        }

        var nifError = ValidateNif(input.Type, input.Nif);
        if (nifError is not null)
        {
            errors.Add(new FieldError(nameof(input.Nif), nifError));
        }

        if (!input.AcceptPrivacy)
        {
            errors.Add(new FieldError(nameof(input.AcceptPrivacy), "Para registrar al donante debe aceptar la Política de Privacidad."));
        }

        return errors;
    }

    private static string? ValidateNif(DonorType? type, string? nif)
    {
        var kind = NifValidator.Classify(nif);
        return (kind, type) switch
        {
            (NifKind.Invalid, _) => "El NIF no es válido: revise el formato y el carácter de control.",
            (NifKind.Cif, DonorType.Individual) => "Una persona física debe identificarse con DNI o NIE.",
            (NifKind.Dni or NifKind.Nie, DonorType.Juridico) => "Una persona jurídica debe identificarse con CIF.",
            _ => null,
        };
    }

    private static Donor Map(SqliteRow row) => new(
        row.GetInt32(0),
        Enum.Parse<DonorType>(row.GetString(1)),
        row.GetString(2),
        row.GetNullableString(3),
        row.GetString(4),
        row.GetString(5));
}
