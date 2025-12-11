using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace AtlantisMarketplace.Api.Controllers;


public class AtlantisControllerBase : ControllerBase
{
    //Pretend we are getting this from auth header
    protected string GetLoggedUserId()
    {
        return "FakeUserId";
    }
}