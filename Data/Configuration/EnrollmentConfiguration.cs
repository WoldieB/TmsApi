using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TmsApi.Entities; // Make sure Enrollment entity lives here

namespace TmsApi.Configurations
{
    public class EnrollmentConfiguration : IEntityTypeConfiguration<Enrollment>
    {
        public void Configure(EntityTypeBuilder<Enrollment> builder)
        {
            // Primary key
            builder.HasKey(e => e.Id);

            // Properties
            builder.Property(e => e.Grade)
                .HasColumnType("decimal(3,2)");

            builder.Property(e => e.EnrolledAt)
                .IsRequired();

            // Relationships
            builder.HasOne(e => e.Student)
                .WithMany(s => s.Enrollments)
                .HasForeignKey(e => e.StudentId)
                .OnDelete(DeleteBehavior.Restrict); 
            // Restrict so deleting a student doesn’t cascade into enrollments unless you explicitly want that

            builder.HasOne(e => e.Course)
                .WithMany(c => c.Enrollments)
                .HasForeignKey(e => e.CourseId)
                .OnDelete(DeleteBehavior.Restrict); 
            // Prevent accidental cascade delete of enrollments when a course is deleted
        }
    }
}
