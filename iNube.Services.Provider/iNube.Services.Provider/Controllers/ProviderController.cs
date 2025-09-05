using iNube.Services.Provider;
using iNube.Services.Provider.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace iNube.Services.Controllers.Provider
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    [Authorize(AuthenticationSchemes = "Bearer")]
    public class ProviderController 
    {


        private IProviderService _ProviderService;

        public ProviderController(IProviderService ProviderService)
        {
            _ProviderService = ProviderService;
        }

     

        [HttpGet]
        public async Task<IActionResult> _LoadProviderDashBoards(string TypeVAPT, string StatusIdVAPT, string UserVAPT)
        {

            var response = await _ProviderService._LoadProviderDashBoards(TypeVAPT, StatusIdVAPT, UserVAPT);
            return Ok(response);

        }

        private IActionResult Ok(Provider1 response)
        {
            throw new NotImplementedException();
        }
    }
}
