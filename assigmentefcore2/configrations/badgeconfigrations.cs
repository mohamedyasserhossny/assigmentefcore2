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
    internal class badgeconfigrations : IEntityTypeConfiguration<badges>
    {
        public void Configure(EntityTypeBuilder<badges> builder)
        {
            builder.HasKey(b => b.BadgeId);
            builder.Property(b => b.BadgeNumber).IsRequired();
            builder.Property(b => b.IssueDate).IsRequired();
            builder.Property(b => b.tier).HasConversion<string>().IsRequired();
            builder.HasOne(b => b.attende).WithOne(b => b.badges).HasForeignKey<badges>(b => b.attendeid);
        }
    }
}
