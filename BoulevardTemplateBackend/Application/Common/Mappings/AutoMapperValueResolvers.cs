using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Application.Common.Interfaces.Identity;
using Application.Common.Models.Identity;
using Application.Identity.HelperClasses;
using Application.Identity.Queries.GetUsersWithPagination;
using Domain.Enums;

namespace Application.Common.Mappings
{
    //public class PriceTermGeographicalGroupsResolver : IValueResolver<GeographicalGroup, GetGeographicalGroupsWithPaginationDto, PriceTerm?>
    //{
    //    public PriceTerm? Resolve(GeographicalGroup source, GetGeographicalGroupsWithPaginationDto destination, PriceTerm? destMember, ResolutionContext context)
    //    {
    //        // Check if the source PriceTerm is null
    //        if (!source.PriceTerm.HasValue)
    //        {
    //            return null; // Return null if source is null
    //        }

    //        // Convert the int value to the corresponding PriceTerm enum
    //        return (PriceTerm)source.PriceTerm.Value;
    //    }
    //}

    //public class UserGroupNamesResolver : IValueResolver<IApplicationUser, GetUsersWithPaginationDto, List<string>>
    //{
    //    private readonly IApplicationGroupManager _applicationGroupManager;

    //    public UserGroupNamesResolver(IApplicationGroupManager applicationGroupManager)
    //    {
    //        _applicationGroupManager = applicationGroupManager;
    //    }

    //    public List<string> Resolve(IApplicationUser source, GetUsersWithPaginationDto destination, List<string> destMember, ResolutionContext context)
    //    {
    //        List<string> res = new List<string>();
    //        if (source.Id == null)
    //            return res;
    //        var groups =  _applicationGroupManager.GetUserGroupsAsync(source.Id).GetAwaiter().GetResult();
    //        foreach (var group in groups)
    //        {
    //            res.Add(group.Name);
    //        }
    //        return res;
    //    }
    //}
}
