using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Portfolio.Pages;

public class SobreMimModel : PageModel
{

    private readonly DateTime _dataNascimento = new DateTime(2000, 4, 25);
    public int Idade { get; private set; }
    public void OnGet()
    {
        Idade = CalcularIdade(_dataNascimento);
    }

    private static int CalcularIdade(DateTime dataNascimento)
    {
        var hoje = DateTime.Today;
        var idade = hoje.Year - dataNascimento.Year;

        if (dataNascimento.Date > hoje.AddYears(-idade))
        {
            idade--;
        }

        return idade;
    }
}
