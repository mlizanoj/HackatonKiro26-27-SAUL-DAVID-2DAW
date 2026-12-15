using System.Runtime.InteropServices;

namespace Donations.Web.Data;

/// <summary>Enlace mínimo con el SQLite incluido en Windows (winsqlite3.dll), sin paquetes externos.</summary>
internal static class SqliteNative
{
    private const string Library = "winsqlite3";

    public const int Ok = 0;
    public const int Constraint = 19;
    public const int Row = 100;
    public const int Done = 101;
    public const int ColumnNull = 5;
    public const int OpenReadWrite = 0x2;
    public const int OpenCreate = 0x4;
    public const int OpenFullMutex = 0x10000;

    /// <summary>SQLITE_TRANSIENT: SQLite copia el texto antes de que el llamador lo libere.</summary>
    public static readonly IntPtr Transient = new(-1);

    [DllImport(Library, CallingConvention = CallingConvention.StdCall)]
    public static extern int sqlite3_open_v2([MarshalAs(UnmanagedType.LPUTF8Str)] string filename, out IntPtr db, int flags, IntPtr vfs);

    [DllImport(Library, CallingConvention = CallingConvention.StdCall)]
    public static extern int sqlite3_close_v2(IntPtr db);

    [DllImport(Library, CallingConvention = CallingConvention.StdCall)]
    public static extern int sqlite3_busy_timeout(IntPtr db, int milliseconds);

    [DllImport(Library, CallingConvention = CallingConvention.StdCall)]
    public static extern int sqlite3_exec(IntPtr db, [MarshalAs(UnmanagedType.LPUTF8Str)] string sql, IntPtr callback, IntPtr argument, IntPtr errorMessage);

    [DllImport(Library, CallingConvention = CallingConvention.StdCall)]
    public static extern int sqlite3_prepare16_v2(IntPtr db, [MarshalAs(UnmanagedType.LPWStr)] string sql, int byteCount, out IntPtr statement, IntPtr tail);

    [DllImport(Library, CallingConvention = CallingConvention.StdCall)]
    public static extern int sqlite3_bind_int64(IntPtr statement, int index, long value);

    [DllImport(Library, CallingConvention = CallingConvention.StdCall)]
    public static extern int sqlite3_bind_text16(IntPtr statement, int index, [MarshalAs(UnmanagedType.LPWStr)] string value, int byteCount, IntPtr destructor);

    [DllImport(Library, CallingConvention = CallingConvention.StdCall)]
    public static extern int sqlite3_bind_null(IntPtr statement, int index);

    [DllImport(Library, CallingConvention = CallingConvention.StdCall)]
    public static extern int sqlite3_step(IntPtr statement);

    [DllImport(Library, CallingConvention = CallingConvention.StdCall)]
    public static extern int sqlite3_finalize(IntPtr statement);

    [DllImport(Library, CallingConvention = CallingConvention.StdCall)]
    public static extern int sqlite3_column_type(IntPtr statement, int column);

    [DllImport(Library, CallingConvention = CallingConvention.StdCall)]
    public static extern long sqlite3_column_int64(IntPtr statement, int column);

    [DllImport(Library, CallingConvention = CallingConvention.StdCall)]
    public static extern IntPtr sqlite3_column_text16(IntPtr statement, int column);

    [DllImport(Library, CallingConvention = CallingConvention.StdCall)]
    public static extern long sqlite3_last_insert_rowid(IntPtr db);

    [DllImport(Library, CallingConvention = CallingConvention.StdCall)]
    public static extern int sqlite3_changes(IntPtr db);

    [DllImport(Library, CallingConvention = CallingConvention.StdCall)]
    public static extern IntPtr sqlite3_errmsg16(IntPtr db);
}
