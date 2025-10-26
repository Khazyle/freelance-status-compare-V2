using System.ComponentModel.DataAnnotations;
using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ComputeTax.Web.Models;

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

    [BindProperty]
    public List<StatutOption> Options { get; set; } = new();

    public decimal GrossRevenue { get; private set; }
    public decimal NetRevenue { get; private set; }

    public string GrossRevenueDisplay => GrossRevenue.ToString("C", Fr);
    public string NetRevenueDisplay => NetRevenue.ToString("C", Fr);

    public void OnGet()
    {
        // Defaults
        Tjm = 600m;
        JoursTravailles = 215;
        PartsFiscales = 2m;
        ChargesProfessionnellesAnnuelles = 10000m;
        Options = StatutDefaults.DefaultOptions();

        Compute();
    }

    public void OnPost()
    {
        if (!ModelState.IsValid)
        {
            if (Options == null || Options.Count == 0) Options = StatutDefaults.DefaultOptions();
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
