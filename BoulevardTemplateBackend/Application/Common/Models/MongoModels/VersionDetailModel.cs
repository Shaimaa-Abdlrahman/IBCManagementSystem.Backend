using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Common.Extensions;
using Domain.Entities.Mongo;

namespace Application.Common.Models.MongoModels
{
    public class VersionDetailModel
    {

        //public string AggregatorEntityUniqueIdentifier { get; set; } = null!;// AggregatorEntityUniqueIdentifier of the Version parent
        public string UniqueIdentifierOfTheEntity { get; set; } = null!;// property name of unique identifier
        public string OldValue { get; set; } = null!;// the current value of property 
        public string NewValue { get; set; } = null!;// the new value of property 
        public int ChangeType { get; set; }// Added ,Modified ,Deleted

        public class Mapping : Profile // very important for [OldValue,NewValue] to be displayed in correct string without the chart ("\) in the start and the end of the string
        {
            public Mapping()
            {
                CreateMap<VersionDetail, VersionDetailModel>()
                    .ForMember(dest => dest.OldValue, opt => opt.MapFrom(src => src.OldValue.FromJson(typeof(string))))
                    .ForMember(dest => dest.NewValue, opt => opt.MapFrom(src => src.NewValue.FromJson(typeof(string))));
            }
        }
    }
}
