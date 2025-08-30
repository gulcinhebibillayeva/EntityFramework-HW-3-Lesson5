// See https://aka.ms/new-console-template for more information
using (AcademyContext db = new())
{
   

    Group group = new Group()
    {
        GroupName="Programming",
        GroupRating=12,
        GroupYear=1
    };
    db.Groups.Add(group);

    Teacher teachers = new Teacher()
    {
        FirstName="Gullu",
        LastName="Huseynli",
        Salary=1500,
        EmploymentDate=new DateTime(2022,10,10)
    };

    db.Teachers.Add(teachers);


    Faculty faculties = new Faculty()
    {
        FacultyName="Faculty1"
    };
    db.Faculties.Add(faculties);



    Student student = new()
    {
        FirstName = "Gulcin",
        LastName = "Hebibillayeva",
        Group=group,
        Faculty=faculties


    };
    db.Students.Add(student);

    Departmet departmet = new Departmet()
    {
        DepartmentName = "Department1",
        Financing=15000,
        Teachers = new List<Teacher> { teachers }
    };
    db.Departmets.Add(departmet);   

    db.SaveChanges();

}