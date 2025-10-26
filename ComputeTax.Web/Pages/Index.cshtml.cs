using System.ComponentModel.DataAnnotations;
using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ComputeTax.Web.Pages;

public class IndexModel : PageModel
{
    private static readonly CultureInfo Fr = CultureInfo.GetCultureInfo("fr-FR");

    [BindProperty]
    [Range(0, 100000, ErrorMessage = "Valeur invalide")]
    public decimal Tjm { get; set; }

    [BindProperty]
    [Range(0, 366, ErrorMessage = "Valeur invalide")]
    public int JoursTravailles { get; set; }

    [BindProperty]
    [Range(0, 10, ErrorMessage = "Valeur invalide")]
    public decimal PartsFiscales { get; set; }

    [BindProperty]
    [Range(0, 10_000_000, ErrorMessage = "Valeur invalide")]
    public decimal ChargesProfessionnellesAnnuelles { get; set; }

    public decimal GrossRevenue { get; private set; }
    public decimal NetRevenue { get; private set; }

    public string GrossRevenueDisplay => GrossRevenue.ToString("C", Fr);
    public string NetRevenueDisplay => NetRevenue.ToString("C", Fr);

    public void OnGet()
    {
        // Defaults
        Tjm = 600m;
        JoursTravailles = 215;
        PartsFiscales = 1m;
        ChargesProfessionnellesAnnuelles = 0m;

        Compute();
    }

    public void OnPost()
    {
        if (!ModelState.IsValid)
        {
            // Keep results consistent even on invalid state (recompute with current values)
            Compute();
            return;
        }

        Compute();
    }

    private void Compute()
    {
        GrossRevenue = Tjm * JoursTravailles;
        NetRevenue = Math.Max(0, GrossRevenue - ChargesProfessionnellesAnnuelles);
    }
}
