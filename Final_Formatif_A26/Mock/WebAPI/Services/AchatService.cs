using WebAPI.Data;
using WebAPI.Exceptions;
using WebAPI.Models;

namespace WebAPI.Services
{
	public class AchatService : IAchatService
    {
        private readonly WebAPIContext _context;

        public AchatService()
        {

        }

        public AchatService(WebAPIContext context)
        {
            _context = context;
        }

        public virtual Article? VendreArticle(string userId, int articleId, int quantite)
        {
            var user = _context.Users.Single(u => u.Id == userId);
            var article = _context.Articles.SingleOrDefault(s => s.Id == articleId);
            if(article == null)
            {
                return null;
            }

            if (quantite > article.Quantite)
                throw new NotEnoughArticlesException();

            user.Budget += article.Prix * quantite;
            article.Quantite -= quantite;

            _context.SaveChanges();

            return article;
        }
    }
}

