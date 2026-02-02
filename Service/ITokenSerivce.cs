using StockApp.Models;

namespace StockApp.Service
{
    public interface ITokenSerivce
    {
        string CreateToken(AppUser appUser);
    }
}