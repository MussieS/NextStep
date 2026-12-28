using NextStep.Web.Interfaces;
using NextStep.Web.Models;

namespace NextStep.Web.Services;

public class StudentProfileService
{
    private readonly IStudentProfileRepository repository;

    public StudentProfileService(
        IStudentProfileRepository repository)
    {
        this.repository = repository;
    }

    // Retrieve the student profile.
    public async Task<StudentProfile?> GetAsync()
    {
        return await repository.GetAsync();
    }

    // Validate and save the student profile.
    public async Task SaveAsync(StudentProfile profile)
    {
        ValidateProfile(profile);

        await repository.SaveAsync(profile);
    }

    // Validate student qualifications.
    private void ValidateProfile(StudentProfile profile)
    {
        if (string.IsNullOrWhiteSpace(profile.FullName))
        {
            throw new ArgumentException("Full name is required.");
        }

        if (string.IsNullOrWhiteSpace(profile.University))
        {
            throw new ArgumentException("University is required.");
        }

        if (string.IsNullOrWhiteSpace(profile.PrimaryMajor))
        {
            throw new ArgumentException("Primary major is required.");
        }

        if (profile.GPA.HasValue &&
            (!double.IsFinite(profile.GPA.Value) ||
             profile.GPA.Value < 0 ||
             profile.GPA.Value > 4.0))
        {
            throw new ArgumentException(
                "GPA must be between 0 and 4.0.");
        }

        if (profile.ActuarialExamsPassed < 0)
        {
            throw new ArgumentException(
                "The number of passed exams cannot be negative.");
        }
    }
}