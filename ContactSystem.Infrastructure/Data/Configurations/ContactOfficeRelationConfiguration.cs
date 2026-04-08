using ContactSystem.Application.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ContactSystem.Infrastructure.Data.Configurations
{
    public class ContactOfficeRelationConfiguration : IEntityTypeConfiguration<ContactOfficeRelation>
    {
        public void Configure(EntityTypeBuilder<ContactOfficeRelation> builder)
        {
            builder.HasKey(x => new { x.ContactId, x.OfficeId });
        }
    }
}
