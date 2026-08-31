using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Application.Common.Interfaces.Identity;
using Application.Common.Interfaces.Services.Lucene;
using Domain.Common;

namespace Application.Utilities
{
    public class SearchHelper<T> where T : BaseEntity
    {
        private readonly IIdentityService _identityService;
        private readonly ISearchService<T> _searchService;

        public SearchHelper(IIdentityService identityService, ISearchService<T> searchService)
        {
            _identityService = identityService;
            _searchService = searchService;
        }

        public List<Guid> ApplySearch(
    string searchText,
    int pageNumber,
    int pageSize)
        {
            if (string.IsNullOrWhiteSpace(searchText))
            {
                return new();
            }

            List<string> searchTexts = new();

            // Get User Ids that match the search text, if applicable
            var validUserIds = _identityService.GetUsersIdsBySearchText(searchText);
            searchTexts.AddRange(validUserIds);
            searchTexts.Add(searchText);

            var searchResults = _searchService.Search(searchTexts, pageSize * pageNumber);

            var searchResultIds = searchResults
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(x => x.Id!)
                .ToList();


            return searchResultIds;
        }

    }

}
