using TalentoPlus.Domain.Enums;

namespace TalentoPlus.Domain.Entities;

public class Employee
{
    
    public int Id { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    
    public DocumentType DocumentType { get; set; }
    public string DocumentNumber { get; set; }
    
    public DateTime DateOfBirth { get; set; }
    
    public string Address { get; set; }
    public string PhoneNumber { get; set; }
    public string Email { get; set; }
    
    public PositionType Position { get; set; }
    
    public decimal Salary { get; set; }
    
    public EmployeeStatus Status { get; set; }
    
    public DateTime HireDate { get; set; }
    
    public EducationLevel EducationLevel { get; set; }

    public string ProfessionalProfile { get; set; }
    
    public int DepartmentId { get; set; }
    public Department? Department { get; set; }
    
    
    public int? UserId { get; set; }
    public ApplicationUser? User { get; set; }
    
    public List<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
}