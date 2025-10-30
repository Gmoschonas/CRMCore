using CRM.Shared;
using CRM.Shared.ViewModels;

namespace CRM.API.Models.Interfaces
{
    public interface ISearchResultRepository
    {
        Task<IEnumerable<SearchResultViewModel>> GetResultByText(string searchText);

    }
}
