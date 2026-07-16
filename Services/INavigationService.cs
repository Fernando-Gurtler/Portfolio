using Portfolio.Models;

namespace Portfolio.Services;

public interface INavigationService
{
    IEnumerable<MenuSection> GetHeaderMenu();
}