using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

using Application.Common.Extensions;
using Application.Common.Interfaces.Services.Versioning;
using Application.Common.Models.MongoModels;
using Domain.Entities;
using Domain.Enums;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using static MongoDB.Driver.WriteConcern;

namespace Application.Versions.Queries.GetViewVersion
{
    public class GetViewVersionQuery : IRequest<VersionViewModel>
    {
        public string VersionId { get; set; } = null!;
    }

    public class GetViewVersionQueryHandler : IRequestHandler<GetViewVersionQuery, VersionViewModel>
    {
        private readonly ILogger<GetViewVersionQueryHandler> _logger;
        private readonly IVersioningService _versioningService;

        public GetViewVersionQueryHandler(ILogger<GetViewVersionQueryHandler> logger,
                                               IVersioningService versioningService)
        {
            _logger = logger;
            _versioningService = versioningService;
        }
        public async Task<VersionViewModel> Handle(GetViewVersionQuery request, CancellationToken cancellationToken)
        {
            // get version and map it to dto
            var version = await _versioningService.GetById(request.VersionId);

            VersionViewModel versionMongoViewModel = new VersionViewModel();
            versionMongoViewModel.VersionId = request.VersionId;
            versionMongoViewModel.ChangeType = ((VersionChangeType)version.ChangeType).ToString();
            versionMongoViewModel.EntityType = ((VersionEntityType)version.VersionEntityType).ToString();

            if (version.OldEntity != "")
            {
                //Remove UniqueIdentifier property from JSON OldEntity if existed
                string tempOldEntity = RemoveUniqueIdentifier(version.OldEntity);
                versionMongoViewModel.PreviousObject = tempOldEntity.DeepGetVersionEntity();
            }
            if (version.NewEntity != null)
            {
                //Remove UniqueIdentifier property from JSON NewEntity if existed
                string tempNewEntity = RemoveUniqueIdentifier(version.NewEntity);
                versionMongoViewModel.CurrentObject = tempNewEntity.DeepGetVersionEntity();
            }
            if (version.VersionDetails.Any())
            {
                versionMongoViewModel.VersionDetails = new List<VersionViewDetail>();
                foreach (var details in version.VersionDetails)
                {
                    if (details.UniqueIdentifierOfTheEntity == "UniqueIdentifier")
                    {
                        continue;
                    }
                    var versionViewDetail = new VersionViewDetail();

                    versionViewDetail.Property = details.IsListItem ? details.ListPropertyName : details.UniqueIdentifierOfTheEntity;
                    versionViewDetail.ChangeType = ((VersionChangeType)details.ChangeType).ToString();
                    versionViewDetail.IsListItem = details.IsListItem;
                    //Check if old value or new value are objects have UniqueIdentifier property and remove it 
                    string tempOldValue = details.OldValue != null ? RemoveUniqueIdentifier(details.OldValue) : details.OldValue;
                    string tempNewValue = details.NewValue != null ? RemoveUniqueIdentifier(details.NewValue) : details.NewValue;

                    versionViewDetail.OldValue = tempOldValue.DeepGetVersionEntity();
                    versionViewDetail.NewValue = tempNewValue.DeepGetVersionEntity();

                    versionMongoViewModel.VersionDetails.Add(versionViewDetail);
                }
            }
            return versionMongoViewModel;
        }
        string RemoveUniqueIdentifier(string json)
        {
            // Check for "UniqueIdentifier":null or "UniqueIdentifier":""
            if (json.Contains("\"UniqueIdentifier\":null") || json.Contains("\"UniqueIdentifier\":\""))
            {
                // Find the start index of "UniqueIdentifier"
                int startIndex = json.IndexOf("\"UniqueIdentifier\"");
                int endIndex = json.IndexOf(",", startIndex) + 1; // +1 to include the comma

                // If it's the last element, find the closing brace instead
                if (endIndex == 0 || json[endIndex - 1] == '}')
                {
                    endIndex = json.IndexOf("}", startIndex);
                    startIndex--;
                }

                // Remove the "UniqueIdentifier" key-value pair
                json = json.Remove(startIndex, endIndex - startIndex);

                // Clean up any trailing commas
                json = json.TrimEnd(',');

                // If the last character is a comma, remove it
                if (json.EndsWith(","))
                {
                    json = json.TrimEnd(',');
                }

                // If the last character is a brace, check for a trailing comma
                if (json.EndsWith("}"))
                {
                    json = json.TrimEnd(',');
                }

                // If the JSON is now empty or just braces, fix the format
                if (json == "{}")
                {
                    return "{}";
                }
            }

            // Return the cleaned JSON string
            return json;
        }

    }
}
