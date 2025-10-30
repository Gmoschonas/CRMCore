using CRM.API.Models;
using CRM.API.Models.Repositories;
using CRM.Shared;
using CRM.Shared.Campaign;
using CRM.Shared.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CRM.API.Controllers
{
    // Controller for managing cases
    [Route("api/[controller]")]
    [ApiController]
    public class CaseController : ControllerBase
    {
        private readonly ICaseRepository caseRepository;

        // Constructor injecting case repository
        public CaseController(ICaseRepository caseRepository)
        {
            this.caseRepository = caseRepository;
        }

        // Endpoint for retrieving a case by its ID
        [Authorize]
        [HttpGet("{id:Guid}")]
        public async Task<ActionResult<Case>> GetCaseById(Guid id)
        {
            try
            {
                var result = await caseRepository.GetCaseById(id);

                if (result == null)
                {
                    return NotFound();
                }

                return result;
            }
            catch (Exception)
            {
                // Handling internal server error
                return StatusCode(StatusCodes.Status500InternalServerError,
                    "Error retrieving data from the database");
            }
        }

        // Endpoint for retrieving all cases
        [Authorize]
        [HttpGet]
        public async Task<ActionResult> GetCases()
        {
            try
            {
                return Ok(await caseRepository.GetCases());
            }
            catch (Exception)
            {
                // Handling internal server error
                return StatusCode(StatusCodes.Status500InternalServerError,
                    "Error retrieving data from the database");
            }
        }

        // Endpoint for retrieving the summary of cases' status codes
        [Authorize]
        [HttpGet(template: "casessumstatuscode")]
        public async Task<ActionResult> GetCasesSumStatusCode()
        {
            try
            {
                return Ok(await caseRepository.GetCasesSumStatusCode());
            }
            catch (Exception)
            {
                // Handling internal server error
                return StatusCode(StatusCodes.Status500InternalServerError,
                    "Error retrieving data from the database");
            }
        }

        // Endpoint for retrieving cases by customer ID
        [Authorize]
        [HttpGet(template: "CaseByCustomerId/{customerId:Guid}")]
        public async Task<ActionResult<IEnumerable<Case>>> GetCaseByCustomerId(Guid customerId, bool isContact)
        {
            try
            {
                var cases = await caseRepository.GetCaseByCustomerId(customerId, isContact);
                if (cases != null)
                {
                    return Ok(cases);
                }
                else
                {
                    return NotFound();
                }
            }
            catch (Exception)
            {
                // Handling internal server error
                return StatusCode(StatusCodes.Status500InternalServerError, "Error retrieving data from the database");
            }
        }

        // Endpoint for retrieving the summary of open and closed cases
        [Authorize]
        [HttpGet(template: "casesopenclose")]
        public async Task<ActionResult> GetCasesOpenClose()
        {
            try
            {
                return Ok(await caseRepository.GetCasesOpenClose());
            }
            catch (Exception)
            {
                // Handling internal server error
                return StatusCode(StatusCodes.Status500InternalServerError,
                    "Error retrieving data from the database");
            }
        }

        // Endpoint for retrieving the summary of cases' actions
        [Authorize]
        [HttpGet(template: "CasesActionsSummary")]
        public async Task<ActionResult> GetCasesActionsSummary()
        {
            try
            {
                return Ok(await caseRepository.GetCasesActionsSummary());
            }
            catch (Exception)
            {
                // Handling internal server error
                return StatusCode(StatusCodes.Status500InternalServerError,
                    "Error retrieving data from the database");
            }
        }

        // Endpoint for creating a new case
        [Authorize]
        [HttpPost]
        public async Task<ActionResult<Case>> CreateCase(CasesViewModel caseNew)
        {
            try
            {
                if (caseNew == null)
                    return BadRequest();

                // Creating a new case instance
                var newCase = new Case
                {
                    // Assigning properties from view model
                    CaseID = caseNew.CaseID,
                    CampaignID = caseNew.CampaignID,
                    DisplayName = caseNew.DisplayName,
                    Description = caseNew.Description,
                    PriorityCodeID = caseNew.PriorityCodeID,
                    ProductID = caseNew.ProductID,
                    CasePauseMask = caseNew.CasePauseMask,
                    CaseIsInt = caseNew.CaseIsInt,
                    CaseCodeRelation = caseNew.CaseIsInt,
                    CaseTypeCodeID = caseNew.CaseTypeCodeID,
                    ServiceStageID = 1, //caseNew.ServiceStageID,
                    ActualServiceUnits = caseNew.ActualServiceUnits,
                    CustomerContacted = caseNew.CustomerContacted,
                    CustomerId = caseNew.CustomerId,
                    FollowupBy = caseNew.FollowupBy,
                    FollowUpTaskCreated = caseNew.FollowUpTaskCreated,
                    InfluenceScore = caseNew.InfluenceScore,
                    IsDecrementing = caseNew.IsDecrementing,
                    IsEscalated = caseNew.IsEscalated,
                    MasterId = caseNew.CaseID,
                    ParentCaseId = caseNew.ParentCaseId,
                    ResolveBy = caseNew.ResolveBy,
                    ResponseBy = caseNew.ResponseBy,
                    RouteCase = caseNew.RouteCase,
                    SentimentValue = caseNew.SentimentValue,
                    StageId = caseNew.StageId,
                    ModifiedByDisplayName = caseNew.CreatedByDisplayName,
                    CaseOriginCodeID = caseNew.CaseOriginCodeID,
                    CreatedBy = caseNew.CreatedBy,
                    CreatedByDisplayName = caseNew.CreatedByDisplayName,
                    CreatedOn = DateTime.Now,
                    ModifiedBy = caseNew.CreatedBy,
                    ModifiedOn = DateTime.Now
                };

                // Adding the new case to the repository
                return await caseRepository.AddCase(newCase);
            }
            catch (Exception ex)
            {
                // Handling internal server error
                return StatusCode(StatusCodes.Status500InternalServerError,
                    "Error creating new Campaign record");
            }
        }

        // Endpoint for updating an existing case
        [Authorize]
        [HttpPut("{id:Guid}")]
        public async Task<ActionResult<Case>> UpdateCase(Guid id, CasesViewModel Case)
        {
            try
            {
                if (id != Case.CaseID)
                    return BadRequest("Case ID mismatch");

                var CaseToUpdate = await caseRepository.GetCaseById(id);

                if (CaseToUpdate == null)
                {
                    return NotFound($"Case with Id = {id} not found");
                }

                return await caseRepository.UpdateCase(Case);
            }
            catch (Exception ex)
            {
                // Handling internal server error
                return StatusCode(StatusCodes.Status500InternalServerError,
                    "Error updating Case record");
            }
        }

        // Endpoint for deleting a case by its ID
        [Authorize]
        [HttpDelete("{id:int}")]
        public async Task<ActionResult> DeleteCase(Guid id)
        {
            try
            {
                var CaseToDelete = await caseRepository.GetCaseById(id);

                if (CaseToDelete == null)
                {
                    return NotFound($"Case with Id = {id} not found");
                }

                await caseRepository.DeleteCase(id);

                return Ok($"Case with Id = {id} deleted");
            }
            catch (Exception ex)
            {
                // Handling internal server error
                return StatusCode(StatusCodes.Status500InternalServerError,
                    "Error deleting Case record");
            }
        }
    }
}
