using System.Runtime.InteropServices;

namespace Donations.Web.Data;

/// <summary>
/// Conexión SQLite de corta duración. Todos los valores se pasan como parámetros enlazados:
/// nunca se concatena SQL con datos del usuario.
/// </summary>
public sealed class SqliteSession : IDisposable
{
    private IntPtr _db;

    private SqliteSession(IntPtr db) => _db = db;

    public static SqliteSession Open(string path)
    {
        const int flags = SqliteNative.OpenReadWrite | SqliteNative.OpenCreate | SqliteNative.OpenFullMutex;
        var rc = SqliteNative.sqlite3_open_v2(path, out var db, flags, IntPtr.Zero);
        var session = new SqliteSession(db);
        if (rc != SqliteNative.Ok)
        {
            var error = session.CreateException(rc);
            session.Dispose();
            throw error;
        }

        SqliteNative.sqlite3_busy_timeout(db, 5000);
        session.ExecuteScript("PRAGMA foreign_keys = ON;");
        return session;
    }

    public void ExecuteScript(string sql)
    {
        var rc = SqliteNative.sqlite3_exec(_db, sql, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero);
        if (rc != SqliteNative.Ok)
        {
            throw CreateException(rc);
        }
    }

    /// <summary>Ejecuta la sentencia y devuelve el número de filas afectadas.</summary>
    public int Execute(string sql, params object?[] parameters)
    {
        Run(sql, parameters, _ => { });
        return SqliteNative.sqlite3_changes(_db);
    }

    public long Insert(string sql, params object?[] parameters)
    {
        Execute(sql, parameters);
        return SqliteNative.sqlite3_last_insert_rowid(_db);
    }

    public IReadOnlyList<T> Query<T>(string sql, Func<SqliteRow, T> map, params object?[] parameters)
    {
        var rows = new List<T>();
        Run(sql, parameters, row => rows.Add(map(row)));
        return rows;
    }

    public T? QuerySingleOrDefault<T>(string sql, Func<SqliteRow, T> map, params object?[] parameters)
        where T : class =>
        Query(sql, map, parameters).SingleOrDefault();

    public void InTransaction(Action action)
    {
        ExecuteScript("BEGIN IMMEDIATE;");
        try
        {
            action();
            ExecuteScript("COMMIT;");
        }
        catch
        {
            ExecuteScript("ROLLBACK;");
            throw;
        }
    }

    public void Dispose()
    {
        if (_db != IntPtr.Zero)
        {
            SqliteNative.sqlite3_close_v2(_db);
            _db = IntPtr.Zero;
        }
    }

    private void Run(string sql, object?[] parameters, Action<SqliteRow> onRow)
    {
        var rc = SqliteNative.sqlite3_prepare16_v2(_db, sql, -1, out var statement, IntPtr.Zero);
        if (rc != SqliteNative.Ok)
        {
            throw CreateException(rc);
        }

        try
        {
            Bind(statement, parameters);
            while ((rc = SqliteNative.sqlite3_step(statement)) == SqliteNative.Row)
            {
                onRow(new SqliteRow(statement));
            }

            if (rc != SqliteNative.Done)
            {
                throw CreateException(rc);
            }
        }
        finally
        {
            SqliteNative.sqlite3_finalize(statement);
        }
    }

    private void Bind(IntPtr statement, object?[] parameters)
    {
        for (var i = 0; i < parameters.Length; i++)
        {
            var index = i + 1;
            var rc = parameters[i] switch
            {
                null => SqliteNative.sqlite3_bind_null(statement, index),
                string text => SqliteNative.sqlite3_bind_text16(statement, index, text, text.Length * sizeof(char), SqliteNative.Transient),
                long number => SqliteNative.sqlite3_bind_int64(statement, index, number),
                int number => SqliteNative.sqlite3_bind_int64(statement, index, number),
                bool flag => SqliteNative.sqlite3_bind_int64(statement, index, flag ? 1 : 0),
                var other => throw new ArgumentException($"Tipo de parámetro no admitido: {other.GetType().Name}", nameof(parameters)),
            };

            if (rc != SqliteNative.Ok)
            {
                throw CreateException(rc);
            }
        }
    }

    private SqliteException CreateException(int resultCode) =>
        new(resultCode, Marshal.PtrToStringUni(SqliteNative.sqlite3_errmsg16(_db)) ?? "Error de SQLite");
}
