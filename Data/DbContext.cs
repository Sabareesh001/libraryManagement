using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Data
{
    public class DataBaseContext:DbContext
    {
        public DataBaseContext(DbContextOptions<DataBaseContext> options):base(options)
        {

        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseNpgsql("Host=localhost;Database=libraryManagement;Username=postgres;Password=root");
        }

        public DbSet<Models.Book> Books { get; set; }
        public DbSet<Models.Member> Members { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Models.Book>(entity =>
            {
                entity.ToTable("books");
                entity.HasKey(e => e.BookId);
                entity.Property(e => e.BookId).HasColumnName("book_id").ValueGeneratedOnAdd();
                entity.Property(e => e.Title).HasColumnName("title").IsRequired();
                entity.Property(e => e.Author).HasColumnName("author").IsRequired();
                entity.Property(e => e.ISBN).HasColumnName("isbn").IsRequired();
                entity.Property(e => e.PublishedYear).HasColumnName("published_year").IsRequired();
                entity.Property(e => e.AvailableCopies).HasColumnName("available_copies").IsRequired().HasDefaultValue(0);
                entity.HasIndex(e => e.ISBN).IsUnique();
            });
            modelBuilder.Entity<Models.Member>(entity =>
            {
                entity.ToTable("members");
                entity.HasKey(e => e.MemberId);
                entity.Property(e => e.MemberId).HasColumnName("member_id").ValueGeneratedOnAdd();
                entity.Property(e => e.FullName).HasColumnName("full_name").IsRequired();
                entity.Property(e => e.Email).HasColumnName("email").IsRequired();
                entity.Property(e => e.PhoneNumber).HasColumnName("phone_number").IsRequired();
                entity.Property(e => e.MembershipDate).HasColumnName("membership_date").IsRequired().HasDefaultValueSql("CURRENT_TIMESTAMP");
                entity.HasIndex(e => e.Email).IsUnique();
            });
        }

    }
}