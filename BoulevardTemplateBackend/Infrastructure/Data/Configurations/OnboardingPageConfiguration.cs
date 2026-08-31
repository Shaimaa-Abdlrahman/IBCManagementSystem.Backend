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
    public class OnboardingPageConfiguration : IEntityTypeConfiguration<OnboardingPage>
    {
        public void Configure(EntityTypeBuilder<OnboardingPage> builder)
        {
            builder.HasKey(c => c.Id);
            builder.Property(c => c.Title).HasMaxLength(20);
            builder.Property(c => c.Description).HasMaxLength(55);

        }
    }
}
