using WebAPI.Models;

namespace WebAPI.Services
{
    public interface IAchatService
    {
        public Article? VendreArticle(string userId, int articleId, int quantite);
    }
}
