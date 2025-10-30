using CRM.API.Interfaces;
using CRM.API.Models;
using CRM.Shared;
using CRM.Shared.Campaign;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CRM.API.Controllers
{
    // Controller for managing actions
    [Route("api/[controller]")]
    [ApiController]
    public class ActionController : ControllerBase
    {
        private readonly IActionRepository actionRepository;

        // Constructor injecting action repository
        public ActionController(IActionRepository actionRepository)
        {
            this.actionRepository = actionRepository;
        }

        // Endpoint for retrieving all actions by case ID
        [Authorize]
        [HttpGet("{caseId:Guid}")]
        public async Task<ActionResult> GetAllActionsByCaseId(Guid caseId)
        {
            try
            {
                // Returning OK status with the retrieved actions by case ID
                return Ok(await actionRepository.GetAllActionsByCaseId(caseId));
            }
            catch (Exception)
            {
                // Handling internal server error
                return StatusCode(StatusCodes.Status500InternalServerError,
                   "Error retrieving data from the database");
            }
        }

        // Endpoint for retrieving last actions
        [Authorize]
        [HttpGet(template: "lastactions")]
        public async Task<ActionResult> GetLastActions()
        {
            try
            {
                // Returning OK status with the last actions retrieved
                return Ok(await actionRepository.GetLastActions());
            }
            catch (Exception)
            {
                // Handling internal server error
                return StatusCode(StatusCodes.Status500InternalServerError,
                   "Error retrieving data from the database");
            }
        }

    }
}
