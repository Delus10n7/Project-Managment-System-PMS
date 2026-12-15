using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PMS.Domain.Entities;

namespace PMS.Infrastructure.Persistence.Configurations;

/// <summary>Настраивает комментарии к рабочим задачам.</summary>
public sealed class WorkTaskCommentConfiguration : IEntityTypeConfiguration<WorkTaskComment>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<WorkTaskComment> builder)
    {
        builder.ToTable("WorkTaskComments");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Content).HasMaxLength(4000).IsRequired();

        builder.HasOne(x => x.WorkTask)
            .WithMany(x => x.Comments)
            .HasForeignKey(x => x.WorkTaskId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Author)
            .WithMany(x => x.WorkTaskComments)
            .HasForeignKey(x => x.AuthorId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
