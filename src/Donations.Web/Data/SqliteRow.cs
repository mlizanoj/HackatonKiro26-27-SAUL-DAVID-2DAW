using System.Runtime.InteropServices;

namespace Donations.Web.Data;

/// <summary>Fila actual de una consulta. Solo es válida dentro de la función de mapeo.</summary>
public readonly struct SqliteRow
{
    private readonly IntPtr _statement;

    internal SqliteRow(IntPtr statement) => _statement = statement;

    public bool IsNull(int column) => SqliteNative.sqlite3_column_type(_statement, column) == SqliteNative.ColumnNull;

    public long GetInt64(int column) => SqliteNative.sqlite3_column_int64(_statement, column);

    public int GetInt32(int column) => checked((int)GetInt64(column));

    public bool GetBoolean(int column) => GetInt64(column) != 0;

    public string GetString(int column) =>
        Marshal.PtrToStringUni(SqliteNative.sqlite3_column_text16(_statement, column)) ?? string.Empty;

    public string? GetNullableString(int column) => IsNull(column) ? null : GetString(column);

    public long? GetNullableInt64(int column) => IsNull(column) ? null : GetInt64(column);
}
