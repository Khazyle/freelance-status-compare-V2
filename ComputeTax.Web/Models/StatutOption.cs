namespace ComputeTax.Web.Models;

using System.ComponentModel.DataAnnotations;

public class StatutOption
{
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;

    public bool Acre { get; set; } = false;

    // PFU applicable si dividendes (IS)
    public bool Pfu { get; set; } = false;
    public bool SupportsPfu { get; set; } = false;

    // Prélèvement libératoire (micro‑entreprise)
    public bool PrelevementLiberatoire { get; set; } = false;
    public bool SupportsPrelevementLiberatoire { get; set; } = false;

    // Abattement micro (micro‑entreprise)
    public bool SupportsAbattement { get; set; } = false;
    public AbattementType AbattementMicro { get; set; } = AbattementType.None;

    // Dividendes (IS)
    public bool SupportsDividendes { get; set; } = false;

    [Range(0, 100, ErrorMessage = "Entre 0 et 100")]
    public decimal PourcentageDividendes { get; set; }

    public string? Hint { get; set; }
}

public enum AbattementType
{
    None,
    BNC34,
    BIC50,
    BIC71
}

public static class StatutDefaults
{
    public static List<StatutOption> DefaultOptions() => new()
    {
        new StatutOption
        {
            Name = "Micro‑entreprise",
            Slug = "micro",
            SupportsAbattement = true,
            AbattementMicro = AbattementType.BNC34,
            SupportsPrelevementLiberatoire = true,
            Hint = "Abattement forfaitaire (BNC/BIC)."
        },
        new StatutOption
        {
            Name = "EI (réel BNC)",
            Slug = "ei",
            Hint = "Charges réelles, pas de dividendes.",
        },
        new StatutOption
        {
            Name = "EURL (IS)",
            Slug = "eurl",
            SupportsPfu = true,
            SupportsDividendes = true,
            PourcentageDividendes = 0,
            Hint = "TNS, dividendes possibles (PFU optionnel)."
        },
        new StatutOption
        {
            Name = "SASU (IS)",
            Slug = "sasu",
            SupportsPfu = true,
            SupportsDividendes = true,
            PourcentageDividendes = 0,
            Hint = "Assimilé salarié, dividendes possibles (PFU optionnel)."
        },
        new StatutOption
        {
            Name = "Portage salarial",
            Slug = "portage",
            Hint = "Traitement via société de portage (frais de gestion)."
        }
    };
}
