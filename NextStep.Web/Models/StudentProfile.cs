using NextStep.Web.Enums;

namespace NextStep.Web.Models;

public class StudentProfile
{
    public int Id { get; set; }

    public string FullName { get; set; } = string.Empty;

    public string University { get; set; } = string.Empty;

    public string PrimaryMajor { get; set; } = string.Empty;

    public string SecondaryMajor { get; set; } = string.Empty;

    public string Minor { get; set; } = string.Empty;

    public double? GPA { get; set; }

    public DateTime? GraduationDate { get; set; }

    public ResidencyStatus ResidencyStatus { get; set; }
        = ResidencyStatus.NotSpecified;

    public WorkAuthorization WorkAuthorization { get; set; }
        = WorkAuthorization.NotSpecified;

    public int ActuarialExamsPassed { get; set; }
}