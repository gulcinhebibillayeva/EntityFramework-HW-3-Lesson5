// See https://aka.ms/new-console-template for more information
using System.ComponentModel.DataAnnotations;

class Departmet
{
    [Key]
  
    public int DepartmentId { get; set; }
    public string DepartmentName { get; set; }
    public double Financing { get; set; }
    public List<Teacher> Teachers { get; set; }
}
