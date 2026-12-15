namespace Donations.Web.Domain;

/// <summary>Ficha única de la Entidad (Req 1.1). <see cref="Purpose"/> es el destino de las donaciones (Req 5.7).</summary>
public sealed record EntityProfile(
    string Name,
    string Nif,
    string Address,
    string Mission,
    string ContactEmail,
    string Purpose,
    bool Ley49Acogida);
