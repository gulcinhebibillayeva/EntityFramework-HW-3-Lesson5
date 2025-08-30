// See https://aka.ms/new-console-template for more information
class Teacher
{
    public int TeacherId { get; set; }
    public DateTime EmploymentDate { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }

    public double Salary {  get; set; }


    public List<Group> Groups { get; set; }
    public int DepartmentId { get; set; }
    public virtual Departmet Departmet {get;set;}
   
}
