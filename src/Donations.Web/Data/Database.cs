namespace Donations.Web.Data;

/// <summary>Punto de acceso a la base de datos SQLite local (Req 10.1).</summary>
public sealed class Database(string path)
{
    public SqliteSession Open() => SqliteSession.Open(path);

    public void Initialize()
    {
        var directory = Path.GetDirectoryName(path);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        using var session = Open();
        session.ExecuteScript(Schema.Sql);
    }
}
