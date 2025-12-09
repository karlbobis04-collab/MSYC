using Microsoft.EntityFrameworkCore;

namespace MYSC.Models
{
    public partial class CompanyDBContext : DbContext
    {

        private readonly IConfiguration _configuration;
        public CompanyDBContext(DbContextOptions<CompanyDBContext> options, IConfiguration configuration)
            : base(options)
        {
            _configuration = configuration;
        }

        public virtual DbSet<Contact> Contacts { get; set; }

        public virtual DbSet<Language> Languages { get; set; }

        public virtual DbSet<Social> Socials { get; set; }
        public virtual DbSet<User> Users { get; set; }
        public virtual DbSet<New> News { get; set; }
        public virtual DbSet<Event> Events { get; set; }
        public virtual DbSet<Vision> Visions { get; set; }
        public virtual DbSet<History> Histories { get; set; }
        public virtual DbSet<Philosophy> Philosophies { get; set; }
        public virtual DbSet<Team> Teams { get; set; }
        public virtual DbSet<Division> Divisions { get; set; }
        public virtual DbSet<DivisionDetail> DivisionDetails { get; set; }
        public virtual DbSet<OnlineForm> OnlineForms { get; set; }
        public virtual DbSet<OnlineFormSection> OnlineFormSections { get; set; }
        public virtual DbSet<OnlineFormElement> OnlineFormElements { get; set; }
        public virtual DbSet<OnlineFormData> OnlineFormDatas { get; set; }
        public virtual DbSet<OnlineFormDataDetail> OnlineFormDataDetails { get; set; }

        public virtual DbSet<WhatToDoDetail> WhatToDoDetails { get; set; }
        public virtual DbSet<Webconfig> Webconfig { get; set; }
        public virtual DbSet<Slider> Sliders { get; set; }

        public virtual DbSet<Gallery> Galleries { get; set; }

        public virtual DbSet<GalleryDetail> GalleryDetails { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                var connectionString = _configuration.GetConnectionString("CompanyDB");
                optionsBuilder.UseSqlServer(connectionString);
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasAnnotation("Relational:Collation", "SQL_Latin1_General_CP1_CI_AS");

            modelBuilder.Entity<Contact>(entity =>
            {
                entity.ToTable("Contact");

                entity.Property(e => e.ContactId).HasColumnName("ContactID");

                entity.Property(e => e.CreatedAt).HasColumnType("datetime");

                entity.Property(e => e.Email).HasMaxLength(50);

                entity.Property(e => e.ToEmail).HasMaxLength(50);

                entity.Property(e => e.Message).HasColumnType("text");

                entity.Property(e => e.Name).HasMaxLength(50);
                entity.Property(e => e.Subject).HasMaxLength(50);
                entity.Property(e => e.Phone).HasMaxLength(50);

                entity.Property(e => e.UpdatedAt).HasColumnType("datetime");
            });
          

            modelBuilder.Entity<Language>(entity =>
            {
                entity.ToTable("Languages");
                entity.Property(e => e.Id).HasColumnName("Id");

                entity.Property(e => e.LangId).HasMaxLength(255);

                entity.Property(e => e.LangText).HasColumnType("text");


            });
            modelBuilder.Entity<Social>(entity =>
            {
                entity.ToTable("Socials");
                entity.Property(e => e.Id).HasColumnName("Id");

                entity.Property(e => e.SocialId).HasMaxLength(50);

                entity.Property(e => e.SocialUrl).HasMaxLength(255);


            });
             modelBuilder.Entity<New>(entity =>
             {
                 entity.ToTable("News");
                 entity.Property(e => e.Id).HasColumnName("Id");

                 entity.Property(e => e.Title).HasColumnType("text");
                 entity.Property(e => e.Text).HasColumnType("text");
                 entity.Property(e => e.PublishDate).HasMaxLength(50);
                 entity.Property(e => e.Hyperlink).HasColumnType("text");
                 entity.Property(e => e.ImageUrl).HasColumnType("text");
                 entity.Property(e => e.CreatedAt).HasColumnType("datetime");
                 entity.Property(e => e.UpdatedAt).HasColumnType("datetime");
                 entity.Property(e => e.Status).HasColumnType("int");
             });

            modelBuilder.Entity<Event>(entity =>
            {
                entity.ToTable("Events");
                entity.Property(e => e.Id).HasColumnName("Id");
                entity.Property(e => e.Title).HasMaxLength(255);
                entity.Property(e => e.Text).HasColumnType("text");
                entity.Property(e => e.CreatedAt).HasColumnType("datetime");
                entity.Property(e => e.UpdatedAt).HasColumnType("datetime");
                entity.Property(e => e.Photo).HasColumnType("text");
                entity.Property(e => e.Status).HasColumnType("int");
            });
            modelBuilder.Entity<Vision>(entity =>
            {
                entity.ToTable("Visions");
                entity.Property(e => e.Id).HasColumnName("Id");
                entity.Property(e => e.Title).HasMaxLength(255);
                entity.Property(e => e.Text).HasColumnType("text");
                entity.Property(e => e.CreatedAt).HasColumnType("datetime");
                entity.Property(e => e.UpdatedAt).HasColumnType("datetime");
                entity.Property(e => e.Photo).HasColumnType("text");
            });
            modelBuilder.Entity<History>(entity =>
            {
                entity.ToTable("Histories");
                entity.Property(e => e.Id).HasColumnName("Id");
                entity.Property(e => e.Title).HasMaxLength(255);
                entity.Property(e => e.Text).HasColumnType("text");
                entity.Property(e => e.CreatedAt).HasColumnType("datetime");
                entity.Property(e => e.UpdatedAt).HasColumnType("datetime");
                entity.Property(e => e.Photo).HasColumnType("text");
            });
            modelBuilder.Entity<Philosophy>(entity =>
            {
                entity.ToTable("Philosophies");
                entity.Property(e => e.Id).HasColumnName("Id");
                entity.Property(e => e.Title).HasMaxLength(255);
                entity.Property(e => e.Text).HasColumnType("text");
                entity.Property(e => e.CreatedAt).HasColumnType("datetime");
                entity.Property(e => e.UpdatedAt).HasColumnType("datetime");
                entity.Property(e => e.Photo).HasColumnType("text");
            });
            modelBuilder.Entity<Team>(entity =>
            {
                entity.ToTable("Teams");
                entity.Property(e => e.Id).HasColumnName("Id");
                entity.Property(e => e.Name).HasMaxLength(255);
                entity.Property(e => e.Role).HasMaxLength(255);
                entity.Property(e => e.FacebookUrl).HasColumnType("text");
                entity.Property(e => e.TwitterUrl).HasColumnType("text");
                entity.Property(e => e.LinkedinUrl).HasColumnType("text");
                entity.Property(e => e.CreatedAt).HasColumnType("datetime");
                entity.Property(e => e.UpdatedAt).HasColumnType("datetime");
                entity.Property(e => e.Photo).HasColumnType("text");
            });

            modelBuilder.Entity<Division>(entity =>
            {
                entity.ToTable("Divisions");
                entity.Property(e => e.Id).HasColumnName("Id");
                entity.Property(e => e.Title).HasMaxLength(255);
                entity.Property(e => e.Text).HasColumnType("text");
                entity.Property(e => e.FacebookUrl).HasColumnType("text");
                entity.Property(e => e.TwitterUrl).HasColumnType("text");
                entity.Property(e => e.LinkedinUrl).HasColumnType("text");
                entity.Property(e => e.YoutubeURL).HasColumnType("text");
                entity.Property(e => e.InstagramUrl).HasColumnType("text");
                entity.Property(e => e.Street).HasMaxLength(255);
                entity.Property(e => e.City).HasMaxLength(255);
                entity.Property(e => e.Country).HasMaxLength(255);
                entity.Property(e => e.Tell).HasMaxLength(255);
                entity.Property(e => e.Email).HasMaxLength(255);
                entity.Property(e => e.Fax).HasMaxLength(255);
                entity.Property(e => e.CreatedAt).HasColumnType("datetime");
                entity.Property(e => e.UpdatedAt).HasColumnType("datetime");
                entity.Property(e => e.Photo).HasColumnType("text");
            });
            modelBuilder.Entity<DivisionDetail>(entity =>
            {
                entity.ToTable("DivisionDetail");
                entity.Property(e => e.Id).HasColumnName("Id");
                entity.Property(e => e.Photo).HasColumnType("text");
                entity.Property(e => e.DivisionId).HasColumnType("int");
                entity.Property(e => e.Title).HasColumnType("text");
                entity.Property(e => e.HyperLink).HasColumnType("text");
                entity.Property(e => e.CreatedAt).HasColumnType("datetime");
                entity.Property(e => e.UpdatedAt).HasColumnType("datetime");
            });
            modelBuilder.Entity<WhatToDoDetail>(entity =>
            {
                entity.ToTable("WhatToDoDetail");
                entity.Property(e => e.Id).HasColumnName("Id");
                entity.Property(e => e.Photo).HasColumnType("text");
                entity.Property(e => e.Title).HasMaxLength(255);
                entity.Property(e => e.HyperLink).HasColumnType("text");
                entity.Property(e => e.CreatedAt).HasColumnType("datetime");
                entity.Property(e => e.UpdatedAt).HasColumnType("datetime");
            });
            modelBuilder.Entity<OnlineForm>(entity =>
            {
                entity.ToTable("OnlineForms");
                entity.Property(e => e.Id).HasColumnName("Id");
                entity.Property(e => e.Title).HasMaxLength(255);
                entity.Property(e => e.Text).HasColumnType("text");
                entity.Property(e => e.Status).HasColumnType("int");
                entity.Property(e => e.CreatedAt).HasColumnType("datetime");
                entity.Property(e => e.UpdatedAt).HasColumnType("datetime");
                entity.Property(e => e.Photo).HasColumnType("text");
            });
            modelBuilder.Entity<OnlineFormSection>(entity =>
            {
                entity.ToTable("OnlineFormSections");
                entity.Property(e => e.Id).HasColumnName("Id");
                entity.Property(e => e.OnlineFormId).HasColumnType("int");
                entity.Property(e => e.Title).HasMaxLength(255);
                entity.Property(e => e.Text).HasColumnType("text");
                entity.Property(e => e.CreatedAt).HasColumnType("datetime");
                entity.Property(e => e.UpdatedAt).HasColumnType("datetime");
            });
            modelBuilder.Entity<OnlineFormData>(entity =>
            {
                entity.ToTable("OnlineFormDatas");
                entity.Property(e => e.Id).HasColumnName("Id");
                entity.Property(e => e.OnlineFormId).HasColumnType("int");
                entity.Property(e => e.CreatedAt).HasColumnType("datetime");
                entity.Property(e => e.UpdatedAt).HasColumnType("datetime");
            });
            modelBuilder.Entity<OnlineFormDataDetail>(entity =>
            {
                entity.ToTable("OnlineFormDataDetails");
                entity.Property(e => e.Id).HasColumnName("Id");
                entity.Property(e => e.OnlineFormDataId).HasColumnType("int");
                entity.Property(e => e.Key).HasMaxLength(255);
                entity.Property(e => e.Value).HasColumnType("text");
                entity.Property(e => e.CreatedAt).HasColumnType("datetime");
                entity.Property(e => e.UpdatedAt).HasColumnType("datetime");
            });
            modelBuilder.Entity<OnlineFormElement>(entity =>
            {
                entity.ToTable("OnlineFormElements");
                entity.Property(e => e.Id).HasColumnName("Id");
                entity.Property(e => e.OnlineFormSectionId).HasColumnType("int");
                entity.Property(e => e.Type).HasMaxLength(255);
                entity.Property(e => e.Label).HasMaxLength(255);
                entity.Property(e => e.Note).HasColumnType("text");
                entity.Property(e => e.CreatedAt).HasColumnType("datetime");
                entity.Property(e => e.UpdatedAt).HasColumnType("datetime");
                entity.Property(e => e.Required).HasColumnType("int");                
            });
            modelBuilder.Entity<Gallery>(entity =>
            {
                entity.ToTable("Gallery");
                entity.Property(e => e.Id).HasColumnName("Id");
                entity.Property(e => e.Title).HasMaxLength(255);
                entity.Property(e => e.Photo).HasColumnType("text");
                entity.Property(e => e.Text).HasColumnType("text");
                entity.Property(e => e.CreatedAt).HasColumnType("datetime");
                entity.Property(e => e.UpdatedAt).HasColumnType("datetime");
            });
            modelBuilder.Entity<GalleryDetail>(entity =>
            {
                entity.ToTable("GalleryDetail");
                entity.Property(e => e.Id).HasColumnName("Id");
                entity.Property(e => e.Photo).HasColumnType("text");
                entity.Property(e => e.GalleryId).HasColumnType("int");
                entity.Property(e => e.CreatedAt).HasColumnType("datetime");
                entity.Property(e => e.UpdatedAt).HasColumnType("datetime");
            });

            modelBuilder.Entity<User>(entity =>
            {
                entity.ToTable("Users");

                entity.Property(e => e.Id).HasColumnName("Id");

                entity.Property(e => e.CreatedAt).HasColumnType("datetime");

                entity.Property(e => e.Email).HasMaxLength(50);

                entity.Property(e => e.Password).HasMaxLength(50);
                entity.Property(e => e.Role).HasMaxLength(50);

                entity.Property(e => e.Name).HasMaxLength(50);

                entity.Property(e => e.UpdatedAt).HasColumnType("datetime");
            });
            modelBuilder.Entity<Slider>(entity =>
            {
                entity.ToTable("Sliders");
                entity.Property(e => e.Id).HasColumnName("Id");
                entity.Property(e => e.Title).HasColumnType("text");
                entity.Property(e => e.Text).HasColumnType("text");
                entity.Property(e => e.ImageUrl).HasColumnType("text");
            });
            modelBuilder.Entity<Webconfig>(entity =>
            {
                entity.ToTable("Webconfig");
                entity.Property(e => e.Id).HasColumnName("Id");

                entity.Property(e => e.Item).HasMaxLength(50);

                entity.Property(e => e.Content).HasColumnType("text");


            });
            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
