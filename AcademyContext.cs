// See https://aka.ms/new-console-template for more information
using Microsoft.EntityFrameworkCore;

class AcademyContext :DbContext
{
    public DbSet<Student> Students { get; set; }
    public DbSet<Teacher> Teachers { get; set; }    
    public DbSet<Group>Groups { get; set; }

    public DbSet<Faculty> Faculties { get; set; }
    public DbSet<Departmet> Departmets { get; set; }


    public AcademyContext()
      
    {
        Database.EnsureDeleted();
        Database.EnsureCreated();
        
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer(@"Server=(localdb)\MSSQLLocalDB;Database=AcademyDB;Integrated Security=True;Trust Server Certificate=True;");
    }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .Entity<Group>()
            .HasKey(x => x.GroupId);
        modelBuilder
            .Entity<Group>()
            .Property(x => x.GroupId)
            .HasColumnName("Id")
            .HasColumnType("int")
            .ValueGeneratedOnAdd();


        modelBuilder
            .Entity<Group>()
            .Property(x => x.GroupName)
            .HasColumnType("nvarchar(50)")
            .IsRequired();
        modelBuilder
            .Entity<Group>()
            .HasIndex(x => x.GroupName)
            .IsUnique();

        modelBuilder
            .Entity<Group>()
            .Property(x => x.GroupRating)
            .HasColumnType("int")
            .IsRequired();

        modelBuilder
            .Entity<Group>()
            .ToTable(x => x.HasCheckConstraint("CK_GroupRating",
            "GroupRating>= 1 AND GroupRating<=12"));
        modelBuilder
            .Entity<Group>()
            .ToTable(x => x.HasCheckConstraint("CK_GroupYear",
            "GroupYear >= 1 AND GroupYear<=4"));




        modelBuilder
            .Entity<Departmet>()
            .Property(x => x.DepartmentId)
            .HasColumnName("Id")
            .HasColumnType("int")
            .IsRequired()
            .ValueGeneratedOnAdd();
        modelBuilder
            .Entity<Departmet>()
            .HasKey(x => x.DepartmentId);
        modelBuilder
            .Entity<Departmet>()
            .Property(x => x.Financing)
            .HasColumnType("money")
            .IsRequired()
            .HasDefaultValue(0);
        modelBuilder
            .Entity<Departmet>()
            .ToTable(x => x.HasCheckConstraint("CK_Financing", "Financing>=0"));
        modelBuilder
            .Entity<Departmet>()
            .Property(x => x.DepartmentName)
            .HasColumnType("nvarchar(100)")
            .IsRequired();

        modelBuilder
            .Entity<Departmet>()
            .HasIndex(x => x.DepartmentName)
            .IsUnique();
        modelBuilder
            .Entity<Faculty>()
            .Property (x => x.FacultyId)
            .HasColumnType ("int")
            .IsRequired()
            .ValueGeneratedOnAdd ();
        modelBuilder
            .Entity<Faculty>()
            .HasKey(x=>x.FacultyId);

        modelBuilder
            .Entity<Faculty>()
            .Property(x => x.FacultyName)
            .HasColumnType("nvarchar(100)")
            .IsRequired();
        modelBuilder
            .Entity<Teacher>()
            .Property(x => x.TeacherId)
            .HasColumnType("int")
            .IsRequired()
            .ValueGeneratedOnAdd();
        modelBuilder
            .Entity<Teacher>()
            .HasKey(x => x.TeacherId);

        modelBuilder
            .Entity<Teacher>()
            .Property(x => x.EmploymentDate)
            .HasColumnType("Date")
            .IsRequired();
        modelBuilder
           .Entity<Teacher>()
            .ToTable(x => x.HasCheckConstraint("CK_EmploymentDate", "EmploymentDate>='1990-01-01'"));


        modelBuilder
            .Entity<Teacher>()
            .Property(x => x.FirstName)
            .HasColumnType("nvarchar(50)")
            .IsRequired();


        modelBuilder
            .Entity<Teacher>()
            .Property(x => x.Salary)
            .HasColumnType("money")
            .IsRequired();

        modelBuilder
            .Entity<Teacher>()
            .ToTable(x => x.HasCheckConstraint("CK_Salary", "Salary>=(0)"));
        modelBuilder
            .Entity<Teacher>()
            .Property(x => x.LastName)
            .HasColumnType("nvarchar(30)")
            .IsRequired();

        modelBuilder
            .Entity<Student>()
            .Property(x => x.FirstName)
            .HasColumnType("nvarchar(50)")
            .IsRequired();
        modelBuilder
            .Entity<Student>()
            .Property(x => x.StudentId)
            .HasColumnType("int")
            .IsRequired();
        modelBuilder
            .Entity<Student>()
            .HasKey(x => x.StudentId);

        modelBuilder
            .Entity<Student>()
            .Property(x => x.LastName)
            .HasColumnType("nvarchar(max)")
            .IsRequired();

    }


}
