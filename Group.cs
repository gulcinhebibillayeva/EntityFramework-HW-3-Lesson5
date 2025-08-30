// See https://aka.ms/new-console-template for more information
class Group
{
    public int GroupId { get; set; }
    public string GroupName { get; set; }
    public int GroupRating { get; set; }

    public int GroupYear { get; set; }
    public List<Student> Students { get; set; }
    public List<Teacher> Teachers { get; set; } = [];
}
