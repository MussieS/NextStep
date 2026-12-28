using NextStep.Web.Models;

namespace NextStep.Web.Interfaces;

public interface IStudentProfileRepository
{
    Task<StudentProfile?> GetAsync();

    Task SaveAsync(StudentProfile profile);
}