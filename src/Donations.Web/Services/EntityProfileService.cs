using System.Net.Mail;
using Donations.Web.Data;
using Donations.Web.Domain;

namespace Donations.Web.Services;

/// <summary>Ficha de la Entidad (Req 1.1 a 1.4).</summary>
public sealed class EntityProfileService(Database database, AuditService audit)
{
    public EntityProfile? Get()
    {
        using var session = database.Open();
        return session.QuerySingleOrDefault(
            "SELECT Name, Nif, Address, Mission, ContactEmail, Purpose, Ley49Acogida FROM EntityProfile WHERE Id = 1",
            row => new EntityProfile(
                row.GetString(0),
                row.GetString(1),
                row.GetString(2),
                row.GetString(3),
                row.GetString(4),
                row.GetString(5),
                row.GetBoolean(6)));
    }

    public Result<EntityProfile> Save(EntityProfileInput input)
    {
        var errors = Validate(input);
        if (errors.Count > 0)
        {
            return Result<EntityProfile>.Fail(errors);
        }

        var profile = new EntityProfile(
            input.Name!.Trim(),
            NifValidator.Normalize(input.Nif),
            input.Address!.Trim(),
            input.Mission!.Trim(),
            input.ContactEmail!.Trim(),
            input.Purpose!.Trim(),
            input.Ley49Acogida);

        using var session = database.Open();
        session.Execute(
            """
            INSERT INTO EntityProfile (Id, Name, Nif, Address, Mission, ContactEmail, Purpose, Ley49Acogida)
            VALUES (1, ?1, ?2, ?3, ?4, ?5, ?6, ?7)
            ON CONFLICT (Id) DO UPDATE SET
              Name = excluded.Name, Nif = excluded.Nif, Address = excluded.Address, Mission = excluded.Mission,
              ContactEmail = excluded.ContactEmail, Purpose = excluded.Purpose, Ley49Acogida = excluded.Ley49Acogida
            """,
            profile.Name, profile.Nif, profile.Address, profile.Mission, profile.ContactEmail, profile.Purpose, profile.Ley49Acogida);

        audit.Record(AuditActions.ProfileSaved, 1);
        return Result<EntityProfile>.Ok(profile);
    }

    private static List<FieldError> Validate(EntityProfileInput input)
    {
        var errors = new List<FieldError>();
        Require(errors, nameof(input.Name), input.Name, "Indique la denominación de la entidad.");
        Require(errors, nameof(input.Address), input.Address, "Indique el domicilio de la entidad.");
        Require(errors, nameof(input.Mission), input.Mission, "Indique la misión de la entidad.");
        Require(errors, nameof(input.Purpose), input.Purpose, "Indique el destino que se da a las donaciones.");

        if (!NifValidator.IsValid(input.Nif))
        {
            errors.Add(new FieldError(nameof(input.Nif), "El NIF no es válido: revise el formato y el carácter de control."));
        }

        if (!MailAddress.TryCreate(input.ContactEmail?.Trim(), out _))
        {
            errors.Add(new FieldError(nameof(input.ContactEmail), "Indique un correo de contacto con formato válido."));
        }

        return errors;
    }

    private static void Require(List<FieldError> errors, string field, string? value, string message)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            errors.Add(new FieldError(field, message));
        }
    }
}
