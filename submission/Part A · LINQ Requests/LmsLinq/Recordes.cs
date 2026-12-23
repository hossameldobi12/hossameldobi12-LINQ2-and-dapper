using LmsLinq.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace LmsLinq
{
    public sealed record CourseResult(
    string Code,
    string Title,
    decimal CreditHours,
    int PublishedModules
);

    public sealed record InstructorResult02(
    string Instructor,
    string? AcademicTitle,
    int Sections,
    int DifferentCourses
);
    public sealed record InstructorSection02(
    InstructorProfile Instructor,
    Section Section
);
    public sealed record EnrollmentDepartmentResult03(
    string Term,
    string Department,
    int Graded,
    decimal AverageScore
);

    public sealed record StudentDebtResult04(
    string StudentNumber,
    string StudentName,
    int Invoices,
    decimal Owed
);

    public sealed record TermInvoice05(
    int TermId,
    Invoice? Invoice
);
    public sealed record TermInvoiceResult05(
    string Term,
    int Invoices,
    decimal Billed,
    decimal Collected
);
    public sealed record StudentCourseResult06(
    string StudentNumber,
    string CourseCode,
    string FailedIn,
    string PassedIn,
    decimal PassingScore
);


    public sealed record RequiredCourseResult07(
        byte? RecommendedTerm,
        string CourseCode,
        string CourseTitle
    );



    public sealed record SectionContact08(
        string Section,
        string Role,
        string Email
    );

    public sealed record EnrollmentPrerequisite09(
    Enrollment Enrollment,
    CoursePrerequisite Prerequisite
);

    public sealed record MissingPrerequisiteResult09(
        string StudentNumber,
        string EnrolledCourse,
        string MissingPrerequisite,
        decimal MinimumGrade
    );

    public sealed record OverCapacitySection10(
    string Section,
    string CourseCode,
    int Capacity,
    int Enrolled,
    int OverBy
);
    public sealed record GradeDistribution11(
    string Grade,
    int Students,
    double Percent
);

    public sealed record ProgramStudyPath12(
    string ProgramCode,
    string StudyPath
);

    public sealed record CourseSectionStats13(
    string CourseCode,
    string BusiestSection,
    int BusiestStudents,
    string QuietestSection,
    int QuietestStudents
);

    public sealed record ExamHall14(

    int SeatsUsed,
    string FirstStudent,
    string LastStudent
);

    public sealed record StudentGpa15(
    string StudentNumber,
    string FullName,
    decimal Gpa
);

    public record CourseTermAverage16(
    string CourseCode,
    string Term,
    DateOnly StartDate,
    decimal AverageScore);

    public record CourseTermResult16(
        string CourseCode,
        string Term,
        decimal AverageScore,
        decimal Change);

    public record StudentInvoiceSummary17(
    string StudentNumber,
    StudentProfile Student,
    int InvoicesNumber,
    decimal Remaining);

    public record AtRiskStudent18(
    string StudentNumber,
    string CourseCode,
    string Status,
    DateTime EnrolledOn);

    public record HardQuestion19(
    long QuestionId,
    string Prompt,
    int Answers,
    decimal CorrectPercentage);

    public record PassedStudent20(
    string ProgramCode,
    string StudentNumber,
    string StudentName,
    int FirstTermCourses);

}
