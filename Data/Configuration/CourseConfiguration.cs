using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TmsApi.Entities; // Make sure your Course entity lives here

namespace TmsApi.Configurations
{
    public class CourseConfiguration : IEntityTypeConfiguration<Course>
    {
        public void Configure(EntityTypeBuilder<Course> builder)
        {
            // Primary key
            builder.HasKey(c => c.Id);

            // Properties
            builder.Property(c => c.Title)
                .HasMaxLength(100)
                .IsRequired();

            //builder.Property(c => c.Description)
                //.HasMaxLength(500);

            // Relationships
            builder.HasMany(c => c.Enrollments)
                .WithOne(e => e.Course)
                .HasForeignKey(e => e.CourseId)
                .OnDelete(DeleteBehavior.Restrict); 
            // Restrict delete so you don’t accidentally wipe enrollments when deleting a course
        }
    }
}
