using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Common.Interfaces.Services.Versioning;
using Application.Common.Models.Enums;
using Application.Common.Models.Identity;
using Application.Utilities.Attributes;
using Newtonsoft.Json;

namespace Application.Common.Models.AssistantModels.Users
{
    public class JoinedUserInfo : IVersionable
    {
        public Guid UserId { get; set; }
        public string UserName { get; set; } = null!;
        public string FullName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public JobRole JobRole { get; set; }
        [JsonIgnore]
        public string UniqueIdentifier { get; set; } = null!;

        public class Mapping : Profile
        {
            public Mapping()
            {
                CreateMap<IApplicationUser, JoinedUserInfo>()
                    .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => Guid.Parse(src.Id)));
            }
        }
    }
}
