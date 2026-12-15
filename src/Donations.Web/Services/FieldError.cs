namespace Donations.Web.Services;

/// <summary>Error unido al campo que lo causa, para mostrarlo junto a él (Req 8.7). Un campo vacío indica un error de página.</summary>
public sealed record FieldError(string Field, string Message);
