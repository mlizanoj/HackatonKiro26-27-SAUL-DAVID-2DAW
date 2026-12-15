namespace Donations.Web.Data;

/// <summary>Esquema con las restricciones críticas repetidas en la base de datos.</summary>
internal static class Schema
{
    public const string Sql = """
        CREATE TABLE IF NOT EXISTS EntityProfile (
          Id INTEGER PRIMARY KEY CHECK (Id = 1),
          Name TEXT NOT NULL,
          Nif TEXT NOT NULL,
          Address TEXT NOT NULL,
          Mission TEXT NOT NULL,
          ContactEmail TEXT NOT NULL,
          Purpose TEXT NOT NULL,
          Ley49Acogida INTEGER NOT NULL CHECK (Ley49Acogida IN (0, 1))
        );

        CREATE TABLE IF NOT EXISTS Donors (
          Id INTEGER PRIMARY KEY,
          Type TEXT NOT NULL CHECK (Type IN ('Individual', 'Juridico')),
          Name TEXT NOT NULL,
          LastNames TEXT NULL,
          Nif TEXT NOT NULL UNIQUE,
          FiscalAddress TEXT NOT NULL,
          PrivacyAcceptedAtUtc TEXT NOT NULL,
          PolicyVersion TEXT NOT NULL
        );

        CREATE TABLE IF NOT EXISTS Donations (
          Id INTEGER PRIMARY KEY,
          DonorId INTEGER NOT NULL REFERENCES Donors(Id),
          AmountCents INTEGER NOT NULL CHECK (AmountCents > 0 AND AmountCents <= 100000000),
          DonatedOn TEXT NOT NULL,
          PaymentMethod TEXT NOT NULL CHECK (PaymentMethod IN
            ('Transferencia', 'Domiciliacion', 'Tarjeta', 'Bizum', 'Efectivo', 'Cheque'))
        );

        CREATE INDEX IF NOT EXISTS IX_Donations_DonatedOn ON Donations (DonatedOn);

        CREATE TABLE IF NOT EXISTS Certificates (
          Id INTEGER PRIMARY KEY,
          DonationId INTEGER NOT NULL UNIQUE REFERENCES Donations(Id),
          Number INTEGER NOT NULL UNIQUE,
          IssuedAtUtc TEXT NOT NULL
        );

        CREATE TABLE IF NOT EXISTS AuditEntries (
          Id INTEGER PRIMARY KEY,
          OccurredAtUtc TEXT NOT NULL,
          UserName TEXT NOT NULL,
          Action TEXT NOT NULL,
          RecordId INTEGER NULL
        );

        CREATE TRIGGER IF NOT EXISTS DonationLockedByCertificateUpdate
        BEFORE UPDATE ON Donations
        WHEN EXISTS (SELECT 1 FROM Certificates c WHERE c.DonationId = OLD.Id)
        BEGIN
          SELECT RAISE(ABORT, 'Donación con certificado emitido: no se puede modificar');
        END;

        CREATE TRIGGER IF NOT EXISTS DonationLockedByCertificateDelete
        BEFORE DELETE ON Donations
        WHEN EXISTS (SELECT 1 FROM Certificates c WHERE c.DonationId = OLD.Id)
        BEGIN
          SELECT RAISE(ABORT, 'Donación con certificado emitido: no se puede borrar');
        END;
        """;
}
