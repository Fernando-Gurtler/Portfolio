using Portfolio.Models;

namespace Portfolio.Services;

public class NavigationService : INavigationService
{
    public IEnumerable<MenuSection> GetHeaderMenu()
    {
        return new List<MenuSection>
        {
            new() { Title = "Home", Route = "/", Order = 1 },
            new() { Title = "Experiências", Route = "/Experiencias", Order = 2 },
            new() { Title = "Habilidades", Route = "/Habilidades", Order = 3 },
            new() { Title = "Sobre mim", Route = "/SobreMim", Order = 4 },
            new() { Title = "Contato", Route = "/Contato", Order = 5 }
        }.OrderBy(m => m.Order);
    }
}
