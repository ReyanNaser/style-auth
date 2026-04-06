using DM.DomainModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DA.Models.DomainModelsConfigurations
{
    public class OTPConfiguration : IEntityTypeConfiguration<OTPVerification>
    {

        public void Configure(EntityTypeBuilder<OTPVerification> builder)
        {
            builder.HasMany(x => x.HistoryLogs)
                .WithOne(x => x.OTPVerification)
                .HasForeignKey(x => x.OTPVerificationId);

 

        }
    }
}
