using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations
{
    public class OnboardingPageLocalizationConfiguration : IEntityTypeConfiguration<OnboardingPageLocalization>
    {
        public void Configure(EntityTypeBuilder<OnboardingPageLocalization> builder)
        {
            builder.HasKey(c => c.Id);

        }
    }
}
