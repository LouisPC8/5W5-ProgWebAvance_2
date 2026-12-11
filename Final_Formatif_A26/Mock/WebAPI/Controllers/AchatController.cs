using System.Security.Claims;
using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using WebAPI.Exceptions;
using WebAPI.Models;
using WebAPI.Services;

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AchatController : ControllerBase
    {
        public virtual string? UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        private IAchatService _service;

        public AchatController(IAchatService service)
        {
            _service = service;
        }

        [HttpGet]
        public ActionResult<Article> VendreArticle(int articleId, int quantite)
        {
            if (quantite <= 0)
                return BadRequest("Impossible de vendre une quantité négative " + quantite);
            try
            {
                Article? article = _service.VendreArticle(UserId!, articleId, quantite);

                if (article != null)
                {
                    if (UserId != article.UserId)
                    {
                        return Unauthorized("Vous n'êtes pas le propriétaire de cet article");
                    }

                    return Ok(article);
                }
                    
                return NotFound();
            }
            catch (NotEnoughArticlesException)
            {
                return BadRequest();
            }
        }
    }
}