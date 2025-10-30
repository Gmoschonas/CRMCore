using CRM.API.Models;
using CRM.API.Models.Interfaces;
using CRM.Shared.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CRM.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SearchResultController : ControllerBase
    {
        private readonly ISearchResultRepository searchResultRepository;

        public SearchResultController(ISearchResultRepository searchResultRepository)
        {
            this.searchResultRepository = searchResultRepository;
        }


        //[Authorize]
        [HttpGet]
        public async Task<ActionResult> GetResultByText(string searchText)
        {
            try
            {
                // Retrieve all contacts asynchronously
                return Ok( await searchResultRepository.GetResultByText(searchText));



            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                   "Error retrieving data from the database");
            }


        }
    }
}
