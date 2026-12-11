using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Moq;
using WebAPI.Controllers;
using WebAPI.Exceptions;
using WebAPI.Models;
using WebAPI.Services;

namespace WebAPI.Tests;

[TestClass]
public class AchatControllerTests
{



    [TestMethod]
    public void AcheterArticle()
    {
        const string UserId = "user123";
        //setup des Mocks pour le service et le controller
        var _service = new Mock<IAchatService>();
        var controller = new Mock<AchatController>(_service.Object){CallBase = true};
        controller.Setup(c => c.UserId).Returns(UserId);

        //Test si la quantité est 0 ou néative
        Assert.IsInstanceOfType(controller.Object.VendreArticle(1, 0).Result, typeof(BadRequestObjectResult));

        //Test si l'article n'existe pas
        _service.Setup(s => s.VendreArticle(UserId, 1, 1)).Returns((Article?)null);
        Assert.IsInstanceOfType(controller.Object.VendreArticle(1, 1).Result, typeof(NotFoundResult));

        //Test si l'article existe mais que l'utilisateur n'est pas le propriétaire
        _service.Setup(s => s.VendreArticle(UserId, 1, 1)).Returns(new Article { Id = 1, UserId = "user456" });
        Assert.IsInstanceOfType(controller.Object.VendreArticle(1, 1).Result, typeof(UnauthorizedObjectResult));

        //Test si l'article existe mais que la quantité demandée est supérieure à la quantité disponible
        _service.Setup(s => s.VendreArticle(UserId,1,5)).Throws(new NotEnoughArticlesException());
        Assert.IsInstanceOfType(controller.Object.VendreArticle(1, 5).Result, typeof(BadRequestResult));

        //Test si l'article existe et que l'utilisateur est le propriétaire
        _service.Setup(s => s.VendreArticle(UserId,1,1)).Returns(new Article { Id = 1, UserId = UserId });
        Assert.AreEqual(controller.Object.VendreArticle(1, 1).Result, new ObjectResult(new Article { Id = 1, UserId = UserId }));

    }
}
