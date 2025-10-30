using CRM.API.Models;
using CRM.API.Models.Interfaces;
using CRM.API.Models.Repositories.Activity;
using CRM.Shared;
using CRM.Shared.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CRM.API.Controllers
{
    // Controller for managing campaigns
    [Route("api/[controller]")]
    [ApiController]
    public class CampaignController : ControllerBase
    {
        private readonly ICampaignRepository campaignRepository;

        // Constructor injecting campaign repository
        public CampaignController(ICampaignRepository campaignRepository)
        {
            this.campaignRepository = campaignRepository;
        }

        // Endpoint for retrieving a campaign by ID
        [Authorize]
        [HttpGet("{id:Guid}")]
        public async Task<ActionResult<CRM.Shared.Campaigns>> GetCampaignsById(Guid id)
        {
            try
            {
                var result = await campaignRepository.GetCampaign(id);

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

        // Endpoint for retrieving all campaigns
        [Authorize]
        [HttpGet()]
        public async Task<ActionResult> GetAllCampaign()
        {
            try
            {
                var result = await campaignRepository.GetAllCampaign();

                if (result.Any())
                {
                    return Ok(result);
                }

                return NotFound();
            }
            catch (Exception)
            {
                // Handling internal server error
                return StatusCode(StatusCodes.Status500InternalServerError,
                   "Error retrieving data from the database");
            }
        }

        // Endpoint for creating a new campaign
        [Authorize]
        [HttpPost]
        public async Task<ActionResult<Campaigns>> Createproduct(CampaignViewModel campaign)
        {
            try
            {
                if (campaign == null)
                    return BadRequest();

                // Generate a unique ID for the new campaign
                Guid CampaignIdi = Guid.NewGuid();
                var Campaigni = new Campaigns
                {
                    // Assigning properties from the view model
                    CampaignID = CampaignIdi,
                    CodeName = campaign.CodeName,
                    Name = campaign.Name,
                    CampStartStatus = campaign.CampStartStatus,
                    CampInsdate = campaign.CampInsdate,
                    ActualStart = campaign.ActualStart,
                    ActualEnd = campaign.ActualEnd,
                    BudgetedCost = campaign.BudgetedCost,
                    ProposedStart = campaign.ProposedStart,
                    ProposedEnd = campaign.ProposedEnd,
                    StageId = CampaignIdi,
                    TypeCodeID = campaign.TypeCodeID,
                    StatusCodeID = campaign.StatusCodeID,
                    StateCodeID = campaign.StateCodeID,

                    CreatedBy = campaign.CreatedBy,
                    CreatedByDisplayName = campaign.CreatedByDisplayName,

                    CreatedOn = DateTime.Now,
                    ModifiedBy = campaign.CreatedBy ?? "jhjh",
                    ModifiedByDisplayName = campaign.CreatedByDisplayName ?? "khkh",

                    ModifiedOn = DateTime.Now
                };

                // Add the new campaign to the repository
                return await campaignRepository.AddCampaign(Campaigni);
            }
            catch (Exception ex)
            {
                // Handling internal server error
                return StatusCode(StatusCodes.Status500InternalServerError,
                    "Error creating new Campaign record");
            }
        }

        // Endpoint for updating an existing campaign
        [Authorize]
        [HttpPut("{id:Guid}")]
        public async Task<ActionResult<Campaigns>> UpdateProduct(Guid id, Campaigns campaign)
        {
            try
            {
                if (id != campaign.CampaignID)
                    return BadRequest("campaign ID mismatch");

                // Retrieve the existing campaign from the repository
                var campaignToUpdate = await campaignRepository.GetCampaign(id);

                if (campaignToUpdate == null)
                {
                    return NotFound($"campaign with Id = {id} not found");
                }

                // Update properties of the existing campaign with the new values
                campaignToUpdate.Name = campaign.Name;
                campaignToUpdate.ModifiedBy = campaign.ModifiedBy;
                campaignToUpdate.ModifiedByDisplayName = campaign.ModifiedByDisplayName;
                campaignToUpdate.ModifiedOn = campaign.ModifiedOn;
                campaignToUpdate.Message = campaign.Message;
                campaignToUpdate.Objective = campaign.Objective;
                campaignToUpdate.ProposedEnd = campaign.ProposedEnd;
                campaignToUpdate.ProposedStart = campaign.ProposedStart;
                campaignToUpdate.StageId = campaign.StageId;
                campaignToUpdate.StateCodeID = campaign.StateCodeID;
                campaignToUpdate.StatusCodeID = campaign.StatusCodeID;
                campaignToUpdate.TypeCodeID = campaign.TypeCodeID;
                campaignToUpdate.ActualEnd = campaign.ActualEnd;
                campaignToUpdate.ActualStart = campaign.ActualStart;
                campaignToUpdate.CodeName = campaign.CodeName;

                // Update the campaign in the repository
                return await campaignRepository.UpdateCampaign(campaignToUpdate);
            }
            catch (Exception ex)
            {
                // Handling internal server error
                return StatusCode(StatusCodes.Status500InternalServerError,
                    "Error updating campaign record");
            }
        }

        // Endpoint for deleting a campaign
        [Authorize]
        [HttpDelete("{id:Guid}")]
        public async Task<ActionResult> DeleteCampaign(Guid id)
        {
            try
            {
                // Retrieve the campaign to delete from the repository
                var campaignToDelete = await campaignRepository.GetCampaign(id);

                if (campaignToDelete == null)
                {
                    return NotFound($"Campaign with Id = {id} not found");
                }

                // Delete the campaign from the repository
                await campaignRepository.DeleteCampaign(id);

                return Ok($"Campaign with Id = {id} deleted");
            }
            catch (Exception ex)
            {
                // Handling internal server error
                return StatusCode(StatusCodes.Status500InternalServerError,
                    "Error deleting Campaign record");
            }
        }
    }
}
