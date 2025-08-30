// See https://aka.ms/new-console-template for more information
class Student
{
    public int StudentId { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public int GroupId {  get; set; }   
    public virtual Group Group { get; set; }

    public int FacultyId {  get; set; }

    public virtual Faculty Faculty { get; set; }
    

    

}
