using CRM.API.Models;
using CRM.API.Models.Interfaces;
using CRM.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CRM.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ResponseController : ControllerBase
    {
        private readonly IResponseRepository responseController;

        public ResponseController(IResponseRepository responseController)
        {
            this.responseController = responseController;
        }

        [Authorize]
        [HttpGet]
        public async Task<ActionResult> GetResponses()
        {
            try
            {
                return Ok(await responseController.GetResponses());
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    "Error retrieving data from the database");
            }
        }

    }
}
