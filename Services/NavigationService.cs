using Portfolio.Models;

namespace Portfolio.Services;

public class NavigationService : INavigationService
{
    public IEnumerable<MenuSection> GetHeaderMenu()
    {
        return new List<MenuSection>
        {
            new() { Title = "Experiências", Route = "/Experiencias", Order = 1 },
            new() { Title = "Habilidades", Route = "/Habilidades", Order = 2 },
            new() { Title = "Sobre mim", Route = "/SobreMim", Order = 3 },
            new() { Title = "Contato", Route = "/Contato", Order = 4 }
        }.OrderBy(m => m.Order);
    }
}
