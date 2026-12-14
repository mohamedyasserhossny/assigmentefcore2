using assigmentefcore2.models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assigmentefcore2.configrations
{
    internal class organizerprofileconfigrations : IEntityTypeConfiguration<organizerprofile>
    {
        public void Configure(EntityTypeBuilder<organizerprofile> builder)
        {
            builder.HasKey(p => p.OrganizerProfileId);
            builder.Property(p => p.Bio).HasMaxLength(500);
            builder.Property(p => p.Website).HasMaxLength(200);
            builder.Property(p => p.Logo).HasMaxLength(200);
            builder.HasOne(o => o.organizer).WithOne(o => o.organizerprofile).HasForeignKey<organizerprofile>(o => o.organizerid);

        }
    }
}
