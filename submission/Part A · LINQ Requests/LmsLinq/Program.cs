
using LmsLinq;
using LmsLinq.Data;
using LmsLinq.Models;
using static System.Net.WebRequestMethods;

// Pure C# (.NET 10) in-memory LMS — practice LINQ against real-shaped data.
var db = LmsDb.CreateSeeded(seed: 42);

// Helper method for aligned console output
void PrintRow(params (string Value, int Width)[] columns)
{
    Console.WriteLine(
        string.Join(" | ", columns.Select(column =>
            column.Value.PadRight(column.Width))));
}


//Q01

Console.WriteLine("\n========================================");
Console.WriteLine("                 Q01");
Console.WriteLine("========================================\n");

var courses01 = db.CourseList
    .Where(course => course.Department.Code == "AI" &&
                    course.IsActive &&
                    course.CreditHours >= 3 &&
                    course.Modules.Any(module => module.IsPublished))
    .Select(course => new CourseResult(
        course.Code,
        course.Title,
        course.CreditHours,
        course.Modules.Count(module => module.IsPublished)
    ))
    .OrderByDescending(course => course.CreditHours)
    .ThenBy(course => course.Title);

PrintRow(("Course Code", 12), ("Course Title", 45),
         ("Credit Hours", 13), ("Published Modules", 18));

Console.WriteLine();

foreach (var course01 in courses01)
{
    PrintRow(
        (course01.Code, 12),
        (course01.Title, 45),
        (course01.CreditHours.ToString(), 13),
        (course01.PublishedModules.ToString(), 18));
}


//Q02

Console.WriteLine("\n========================================");
Console.WriteLine("                 Q02");
Console.WriteLine("========================================\n");

var instructorResults02 = db.InstructorList
    .SelectMany(
        instructor => instructor.SectionAssignments,
        (instructor, assignment) => new InstructorSection02(
            instructor,
            assignment.Section
        ))
    .Where(instructorSection =>
        instructorSection.Section.Term.TermCode == "2026-SPRING" &&
        instructorSection.Section.Course.Department.Code == "CS")
    .GroupBy(instructorSection => instructorSection.Instructor.Id)
    .Select(instructorGroup => new InstructorResult02(
        $"{instructorGroup.First().Instructor.User.FirstName} {instructorGroup.First().Instructor.User.LastName}",
        instructorGroup.First().Instructor.AcademicTitle,
        instructorGroup.Count(),
        instructorGroup
            .Select(instructorSection => instructorSection.Section.CourseId)
            .Distinct()
            .Count()
    ))
    .OrderByDescending(instructorResult => instructorResult.Sections);

PrintRow(("Instructor", 30), ("Academic Title", 20),
         ("Sections", 10), ("Different Courses", 18));

Console.WriteLine();

foreach (var instructorResult02 in instructorResults02)
{
    PrintRow(
        (instructorResult02.Instructor, 30),
        (instructorResult02.AcademicTitle.ToString(), 20),
        (instructorResult02.Sections.ToString(), 10),
        (instructorResult02.DifferentCourses.ToString(), 18));
}


//Q03

Console.WriteLine("\n========================================");
Console.WriteLine("                 Q03");
Console.WriteLine("========================================\n");

var enrollmentResults03 = db.EnrollmentList
    .Where(enrollment03 => enrollment03.FinalScore != null)
    .GroupBy(enrollment03 => (
        enrollment03.Section.Term.TermCode,
        enrollment03.Section.Course.Department.Code
    ))
    .Select(enrollmentGroup03 => new EnrollmentDepartmentResult03(
        enrollmentGroup03.Key.TermCode,
        enrollmentGroup03.Key.Code,
        enrollmentGroup03.Count(),
        enrollmentGroup03.Average(enrollment03 => enrollment03.FinalScore!.Value)
    ))
    .Where(result03 => result03.Graded >= 50)
    .OrderBy(result03 => result03.Term)
    .ThenByDescending(result03 => result03.AverageScore);

PrintRow(("Term", 15), ("Department", 12),
         ("Graded", 10), ("Average Score", 15));

Console.WriteLine();

foreach (var result03 in enrollmentResults03)
{
    PrintRow(
        (result03.Term, 15),
        (result03.Department, 12),
        (result03.Graded.ToString(), 10),
        (result03.AverageScore.ToString("F2"), 15));
}


//Q04

Console.WriteLine("\n========================================");
Console.WriteLine("                 Q04");
Console.WriteLine("========================================\n");

var invoiceTotals04 = db.InvoiceList
    .AggregateBy(
        invoice04 => invoice04.StudentId,
        (InvoiceCount: 0, TotalOwed: 0m),
        (total04, invoice04) => (
            InvoiceCount: total04.InvoiceCount + 1,
            TotalOwed: total04.TotalOwed +
                (invoice04.TotalAmount - invoice04.PaidAmount)
        )
    );

var studentDebtResults04 = invoiceTotals04
    .Where(result04 => result04.Value.TotalOwed > 15000)
    .Select(result04 =>
    {
        var student04 = db.StudentList
            .Single(student04 => student04.Id == result04.Key);

        return new StudentDebtResult04(
            student04.StudentNumber,
            $"{student04.User.FirstName} {student04.User.LastName}",
            result04.Value.InvoiceCount,
            result04.Value.TotalOwed
        );
    })
    .OrderByDescending(result04 => result04.Owed);

PrintRow(("Student Number", 18), ("Student Name", 30),
         ("Invoices", 12), ("Owed (EGP)", 15));

Console.WriteLine();

foreach (var result04 in studentDebtResults04)
{
    PrintRow(
        (result04.StudentNumber, 18),
        (result04.StudentName, 30),
        (result04.Invoices.ToString(), 12),
        (result04.Owed.ToString("N0"), 15));
}


//Q05

Console.WriteLine("\n========================================");
Console.WriteLine("                 Q05");
Console.WriteLine("========================================\n");

var termInvoices05 = db.AcademicTermList
    .LeftJoin(
        db.InvoiceList,
        term05 => term05.Id,
        invoice05 => invoice05.TermId,
        (term05, invoice05) => new TermInvoice05(
            term05.Id,
            invoice05
        )
    );

var termResults05 = termInvoices05
    .GroupBy(termInvoice05 => termInvoice05.TermId)
    .Select(termGroup05 =>
    {
        var term05 = db.AcademicTermList
            .Single(term05 => term05.Id == termGroup05.Key);

        return new TermInvoiceResult05(
            term05.TermCode,

            termGroup05.Count(
                termInvoice05 => termInvoice05.Invoice != null
            ),

            termGroup05.Sum(
                termInvoice05 => termInvoice05.Invoice == null
                    ? 0m
                    : termInvoice05.Invoice.TotalAmount
            ),

            termGroup05.Sum(
                termInvoice05 => termInvoice05.Invoice == null
                    ? 0m
                    : termInvoice05.Invoice.PaidAmount
            )
        );
    });

PrintRow(("Term", 15), ("Invoices", 12),
         ("Billed (EGP)", 18), ("Collected (EGP)", 18));

Console.WriteLine();

foreach (var termResult05 in termResults05)
{
    PrintRow(
        (termResult05.Term, 15),
        (termResult05.Invoices.ToString(), 12),
        (termResult05.Billed.ToString("N0"), 18),
        (termResult05.Collected.ToString("N0"), 18));
}


//Q06

Console.WriteLine("\n========================================");
Console.WriteLine("                 Q06");
Console.WriteLine("========================================\n");

var failedEnrollments06 = db.EnrollmentList
    .Where(enrollment => enrollment.EnrollmentStatusId == 5);

var passedEnrollments06 = db.EnrollmentList
    .Where(enrollment =>
        enrollment.EnrollmentStatusId == 2 &&
        enrollment.FinalScore.HasValue &&
        enrollment.FinalScore.Value >= enrollment.Section.Course.PassingScore);

var enrollmentPairs06 = failedEnrollments06
    .SelectMany(
        failedEnrollment => passedEnrollments06,
        (failed, passed) => new
        {
            failed,
            passed
        });

var matchingEnrollments06 = enrollmentPairs06
    .Where(pair =>
        pair.failed.StudentId == pair.passed.StudentId &&
        pair.failed.Section.CourseId == pair.passed.Section.CourseId &&
        pair.failed.Section.Term.EndDate < pair.passed.Section.Term.StartDate);

var studentResults06 = matchingEnrollments06
    .Select(pair => new StudentCourseResult06(
        pair.failed.Student.StudentNumber,
        pair.failed.Section.Course.Code,
        pair.failed.Section.Term.TermCode,
        pair.passed.Section.Term.TermCode,
        pair.passed.FinalScore!.Value
    ))
    .OrderBy(result => result.StudentNumber)
    .ThenBy(result => result.CourseCode);

PrintRow(("Student Number", 18), ("Course Code", 13),
         ("Failed In", 15), ("Passed In", 15),
         ("Passing Score", 15));

Console.WriteLine();

foreach (var result06 in studentResults06)
{
    PrintRow(
        (result06.StudentNumber, 18),
        (result06.CourseCode, 13),
        (result06.FailedIn, 15),
        (result06.PassedIn, 15),
        (result06.PassingScore.ToString("F2"), 15));
}


//Q07

Console.WriteLine("\n========================================");
Console.WriteLine("                 Q07");
Console.WriteLine("========================================\n");

var student07 = db.StudentList
    .Single(student => student.StudentNumber == "S202000001");

var activeMembership07 = student07.Memberships
    .Single(membership => membership.IsActive && !membership.IsDeleted);

var requiredCourses07 = activeMembership07.Program.ProgramCourses
    .Where(programCourse => programCourse.IsRequired);

var completedCourseIds07 = activeMembership07.Enrollments
    .Where(enrollment => enrollment.EnrollmentStatus.Code == "COMPLETED")
    .Select(enrollment => enrollment.Section.CourseId);

var remainingCourses07 = requiredCourses07
    .ExceptBy(
        completedCourseIds07,
        programCourse => programCourse.CourseId
    )
    .OrderBy(programCourse => programCourse.RecommendedTerm)
    .ThenBy(programCourse => programCourse.Course.Code)
    .Select(programCourse => new RequiredCourseResult07(
        programCourse.RecommendedTerm,
        programCourse.Course.Code,
        programCourse.Course.Title
    ));

PrintRow(("Recommended Term", 18), ("Course Code", 13),
         ("Course Title", 45));

Console.WriteLine();

foreach (var course07 in remainingCourses07)
{
    PrintRow(
        (course07.RecommendedTerm.ToString(), 18),
        (course07.CourseCode, 13),
        (course07.CourseTitle, 45));
}


//Q08

Console.WriteLine("\n========================================");
Console.WriteLine("                 Q08");
Console.WriteLine("========================================\n");

// Note: The expected output identifies CS403-T6-S1 as the busiest section
// with 35 enrolled students. However, the current seed data contains
// 36 enrolled students in CY202-T6-S1 and 35 in CS403-T6-S1.
// Therefore, CY202-T6-S1 is selected based on the actual data.

var busiestSection08 = db.SectionList
    .Where(section => section.Term.TermCode == "2026-SPRING")
    .OrderByDescending(section =>
        section.Enrollments.Count(enrollment =>
            enrollment.EnrollmentStatus.Code == "ENROLLED"))
    .ThenBy(section => section.SectionCode)
    .First();

var instructorContacts08 = busiestSection08.Instructors
    .Select(assignment => new SectionContact08(
        busiestSection08.SectionCode,
        "Instructor",
        assignment.Instructor.User.Email
    ));

var studentContacts08 = busiestSection08.Enrollments
    .Where(enrollment =>
        enrollment.EnrollmentStatus.Code == "ENROLLED")
    .Select(enrollment => new SectionContact08(
        busiestSection08.SectionCode,
        "Student",
        enrollment.Student.User.Email
    ));

var sectionContacts08 = instructorContacts08
    .UnionBy(
        studentContacts08,
        contact => contact.Email
    );

PrintRow(("Section", 20), ("Role", 15), ("Email", 40));

Console.WriteLine();

foreach (var contact08 in sectionContacts08)
{
    PrintRow(
        (contact08.Section, 20),
        (contact08.Role, 15),
        (contact08.Email, 40));
}


//Q09

Console.WriteLine("\n========================================");
Console.WriteLine("                 Q09");
Console.WriteLine("========================================\n");

var previousEnrollments09 = db.EnrollmentList
    .Where(enrollment => enrollment.FinalScore != null)
    .ToLookup(enrollment => (
        enrollment.StudentId,
        enrollment.Section.CourseId
    ));

var currentEnrollments09 = db.EnrollmentList
    .Where(enrollment =>
        enrollment.Section.Term.TermCode == "2026-SPRING" &&
        enrollment.Section.Course.Department.Code == "CS" &&
        enrollment.EnrollmentStatus.Code == "ENROLLED");

var enrollmentPrerequisites09 = currentEnrollments09
    .SelectMany(
        enrollment => enrollment.Section.Course.Prerequisites,
        (enrollment, prerequisite) =>
            new EnrollmentPrerequisite09(enrollment, prerequisite)
    );

var missingPrerequisites09 = enrollmentPrerequisites09
    .Where(enrollmentPrerequisite =>
        !previousEnrollments09[(
            enrollmentPrerequisite.Enrollment.StudentId,
            enrollmentPrerequisite.Prerequisite.PrerequisiteCourseId
        )]
        .Any(previousEnrollment =>
            previousEnrollment.FinalScore!.Value >=
                enrollmentPrerequisite.Prerequisite.MinimumGradePercent &&
            previousEnrollment.Section.Term.EndDate <
                enrollmentPrerequisite.Enrollment.Section.Term.StartDate
        )
    );

var missingPrerequisiteResults09 = missingPrerequisites09
    .Select(enrollmentPrerequisite => new MissingPrerequisiteResult09(
        enrollmentPrerequisite.Enrollment.Student.StudentNumber,
        enrollmentPrerequisite.Enrollment.Section.Course.Code,
        enrollmentPrerequisite.Prerequisite.PrerequisiteCourse.Code,
        enrollmentPrerequisite.Prerequisite.MinimumGradePercent
    ))
    .OrderBy(result => result.StudentNumber)
    .ThenBy(result => result.EnrolledCourse)
    .ThenBy(result => result.MissingPrerequisite);

PrintRow(("Student Number", 18), ("Enrolled Course", 18),
         ("Missing Prerequisite", 23), ("Minimum Grade", 15));

Console.WriteLine();

foreach (var result09 in missingPrerequisiteResults09)
{
    PrintRow(
        (result09.StudentNumber, 18),
        (result09.EnrolledCourse, 18),
        (result09.MissingPrerequisite, 23),
        (result09.MinimumGrade.ToString("0.##"), 15));
}


//Q10

Console.WriteLine("\n========================================");
Console.WriteLine("                 Q10");
Console.WriteLine("========================================\n");

var sections10 = db.SectionList
    .Where(section => section.Term.TermCode == "2026-SPRING")
    .ToDictionary(
        section => section.Id,
        section => section
    );

var overCapacitySections10 = sections10
    .Select(sectionPair =>
    {
        var section = sectionPair.Value;

        var enrolledCount = db.EnrollmentList
            .Count(enrollment =>
                enrollment.SectionId == sectionPair.Key &&
                enrollment.EnrollmentStatus.CountsTowardCapacity
            );

        return new OverCapacitySection10(
            section.SectionCode,
            section.Course.Code,
            section.Capacity,
            enrolledCount,
            enrolledCount - section.Capacity
        );
    })
    .Where(result => result.OverBy > 0)
    .OrderByDescending(result => result.OverBy)
    .ThenBy(result => result.Section);

PrintRow(("Section", 20), ("Course Code", 13),
         ("Capacity", 12), ("Enrolled", 12), ("Over By", 10));

Console.WriteLine();

foreach (var result10 in overCapacitySections10)
{
    PrintRow(
        (result10.Section, 20),
        (result10.CourseCode, 13),
        (result10.Capacity.ToString(), 12),
        (result10.Enrolled.ToString(), 12),
        (result10.OverBy.ToString(), 10));
}


//Q11

Console.WriteLine("\n========================================");
Console.WriteLine("                 Q11");
Console.WriteLine("========================================\n");

var enrollmentsGroup11 = db.EnrollmentList
    .Where(enrollment =>
        enrollment.Section.Course.Department.Code == "CS" &&
        enrollment.Section.Term.TermCode == "2025-SPRING" &&
        enrollment.FinalGrade != null)
    .CountBy(enrollment => enrollment.FinalGrade!);

var totalStudents11 = enrollmentsGroup11
    .Sum(gradeGroup => gradeGroup.Value);

var result11 = enrollmentsGroup11
    .Select(gradeGroup => new GradeDistribution11(
        gradeGroup.Key,
        gradeGroup.Value,
        (gradeGroup.Value * 100.0) / totalStudents11
    ))
    .OrderBy(gradeGroup => gradeGroup.Grade);

PrintRow(("Grade", 10), ("Students", 12), ("Percent", 12));

Console.WriteLine();

foreach (var gradeGroup in result11)
{
    PrintRow(
        (gradeGroup.Grade.ToString(), 10),
        (gradeGroup.Students.ToString(), 12),
        ($"{gradeGroup.Percent:F1}%", 12));
}


//Q12

Console.WriteLine("\n========================================");
Console.WriteLine("                 Q12");
Console.WriteLine("========================================\n");

var programCourses12 = db.ProgramList
    .Where(program => program.IsActive)
    .OrderBy(program => program.Code)
    .Select(program => new ProgramStudyPath12(
        program.Code,
        program.ProgramCourses
            .Where(programCourse => programCourse.IsRequired)
            .OrderBy(programCourse => programCourse.RecommendedTerm)
            .Take(5)
            .Select(programCourse => programCourse.Course.Code)
            .Aggregate(
                "",
                (acc, next) => string.IsNullOrEmpty(acc)
                    ? next
                    : acc + " → " + next
            )
    ));

PrintRow(("Program Code", 15), ("Study Path", 80));

Console.WriteLine();

foreach (var program in programCourses12)
{
    PrintRow(
        (program.ProgramCode, 15),
        (program.StudyPath, 80));
}


//Q13

Console.WriteLine("\n========================================");
Console.WriteLine("                 Q13");
Console.WriteLine("========================================\n");

var coursesSections13 = db.SectionList
    .Where(section =>
        section.Course.Department.Code == "CS" &&
        section.Term.TermCode == "2026-SPRING")
    .GroupBy(section => section.Course.Code)
    .Where(courseGroup => courseGroup.Count() > 1)
    .Select(courseGroup =>
    {
        var busiestSection = courseGroup.MaxBy(
            section => section.Enrollments.Count()
        );

        var quietestSection = courseGroup.MinBy(
            section => section.Enrollments.Count()
        );

        return new CourseSectionStats13(
            courseGroup.Key,
            busiestSection!.SectionCode,
            busiestSection.Enrollments.Count(),
            quietestSection!.SectionCode,
            quietestSection.Enrollments.Count()
        );
    });

PrintRow(("Course Code", 13), ("Busiest Section", 20),
         ("Students", 12), ("Quietest Section", 20),
         ("Students", 12));

Console.WriteLine();

foreach (var course in coursesSections13)
{
    PrintRow(
        (course.CourseCode, 13),
        (course.BusiestSection, 20),
        (course.BusiestStudents.ToString(), 12),
        (course.QuietestSection, 20),
        (course.QuietestStudents.ToString(), 12));
}


//Q14

Console.WriteLine("\n========================================");
Console.WriteLine("                 Q14");
Console.WriteLine("========================================\n");

var examHalls14 = db.StudentList
    .Where(student => student.Enrollments.Any(enrollment =>
        enrollment.Section.Course.Code == "CS101" &&
        enrollment.Section.Term.TermCode == "2026-SPRING" &&
        enrollment.EnrollmentStatusId == 1
    ))
    .OrderBy(student => student.User.LastName)
    .ThenBy(student => student.User.FirstName)
    .Chunk(40)
    .Select(hall => new ExamHall14(
        hall.Length,
        hall[0].StudentNumber,
        hall[hall.Length - 1].StudentNumber
    ));

PrintRow(("Hall", 12), ("Seats Used", 13),
         ("First Student", 18), ("Last Student", 18));

Console.WriteLine();

foreach (var (index, hall) in examHalls14.Index())
{
    PrintRow(
        ($"Hall {index + 1}", 12),
        (hall.SeatsUsed.ToString(), 13),
        (hall.FirstStudent, 18),
        (hall.LastStudent, 18));
}


//Q15

Console.WriteLine("\n========================================");
Console.WriteLine("                 Q15");
Console.WriteLine("========================================\n");

int size = 10;
int pageNumber = 2;

var students015 = db.StudentList
    .Where(student => student.CurrentGpa.HasValue)
    .Select(student => new StudentGpa15(
        student.StudentNumber,
        student.User.FirstName + " " + student.User.LastName,
        student.CurrentGpa!.Value
    ))
    .OrderByDescending(student => student.Gpa)
    .ThenBy(student => student.StudentNumber)
    .Index();

var pageStudents015 = students015
    .Skip(pageNumber * size)
    .Take(size);

PrintRow(("Rank", 10), ("Student Number", 18),
         ("Student Name", 30), ("GPA", 10));

Console.WriteLine();

foreach (var (index, student) in pageStudents015)
{
    PrintRow(
        ((index + 1).ToString(), 10),
        (student.StudentNumber, 18),
        (student.FullName, 30),
        (student.Gpa.ToString("F2"), 10));
}

var rank100Student015 = students015.ElementAtOrDefault(99);

if (rank100Student015.Item is not null)
{
    PrintRow(
        ((rank100Student015.Index + 1).ToString(), 10),
        (rank100Student015.Item.StudentNumber, 18),
        (rank100Student015.Item.FullName, 30),
        (rank100Student015.Item.Gpa.ToString("F2"), 10));
}


//Q16

Console.WriteLine("\n========================================");
Console.WriteLine("                 Q16");
Console.WriteLine("========================================\n");

var enrollmentsGroup16 = db.EnrollmentList
    .Where(enrollment => enrollment.FinalScore.HasValue)
    .GroupBy(enrollment => enrollment.Section.Course.Code)
    .MaxBy(courseGroup => courseGroup.Count());

var termsGroup16 = enrollmentsGroup16!
    .GroupBy(enrollment => enrollment.Section.Term.TermCode)
    .Select(termGroup => new CourseTermAverage16(
        enrollmentsGroup16!.Key,
        termGroup.Key,
        termGroup.First().Section.Term.StartDate,
        termGroup.Average(enrollment => enrollment.FinalScore!.Value)))
    .OrderBy(term => term.StartDate)
    .TakeLast(5)
    .ToList();

var previousTerms16 = termsGroup16
    .Take(termsGroup16.Count - 1);

var currentTerms16 = termsGroup16
    .Skip(1);

var result16 = previousTerms16
    .Zip(currentTerms16, (previous, current) =>
        new CourseTermResult16(
            current.CourseCode,
            current.Term,
            current.AverageScore,
            current.AverageScore - previous.AverageScore))
    .ToList();

PrintRow(("Course Code", 13), ("Term", 15),
         ("Average Score", 16), ("Change", 12));

Console.WriteLine();

foreach (var term in result16)
{
    PrintRow(
        (term.CourseCode, 13),
        (term.Term, 15),
        (term.AverageScore.ToString("F2"), 16),
        (term.Change.ToString("+0.00;-0.00;0.00"), 12));
}


//Q17

Console.WriteLine("\n========================================");
Console.WriteLine("                 Q17");
Console.WriteLine("========================================\n");

var mobileWalletStudentIds17 = db.PaymentList
    .Where(payment => payment.PaymentMethodId == 4)
    .Select(payment => payment.Invoice.StudentId)
    .ToHashSet();

var openInvoices17 = db.InvoiceList
    .Where(invoice =>
        mobileWalletStudentIds17.Contains(invoice.StudentId) &&
        invoice.TotalAmount > invoice.PaidAmount);

var studentsGroup17 = openInvoices17
    .GroupBy(invoice => invoice.Student.StudentNumber)
    .Select(invoiceGroup => new StudentInvoiceSummary17(
        invoiceGroup.Key,
        invoiceGroup.First().Student,
        invoiceGroup.Count(),
        invoiceGroup.Sum(invoice => invoice.TotalAmount - invoice.PaidAmount)
    ))
    .OrderByDescending(student => student.Remaining);

PrintRow(("Student Number", 18), ("Student Name", 30),
         ("Open Invoices", 16), ("Remaining (EGP)", 18));

Console.WriteLine();


foreach (var student in studentsGroup17)
{
    var studentName =
        $"{student.Student.User.FirstName} {student.Student.User.LastName}";

    PrintRow(
        (student.StudentNumber, 18),
        (studentName, 30),
        (student.InvoicesNumber.ToString(), 16),
        (student.Remaining.ToString("N0"), 18));
}


//Q18

Console.WriteLine("\n========================================");
Console.WriteLine("                 Q18");
Console.WriteLine("========================================\n");

var enrollment18 = db.EnrollmentList
    .OrderByDescending(enrollment => enrollment.EnrolledAtUtc)
    .ThenByDescending(enrollment => enrollment.Id)
    .DistinctBy(enrollment => enrollment.StudentId)
    .Where(enrollment =>
        enrollment.EnrollmentStatusId == 3 ||
        enrollment.EnrollmentStatusId == 6)
    .OrderBy(enrollment => enrollment.Student.StudentNumber)
    .Select(enrollment => new AtRiskStudent18(
        enrollment.Student.StudentNumber,
        enrollment.Section.Course.Code,
        enrollment.EnrollmentStatus.Code,
        enrollment.EnrolledAtUtc));


PrintRow(("Student Number", 18), ("Course Code", 13),
         ("Status", 15), ("Enrolled On", 15));

Console.WriteLine();

foreach (var student in enrollment18)
{
    PrintRow(
        (student.StudentNumber, 18),
        (student.CourseCode, 13),
        (student.Status, 15),
        (student.EnrolledOn.ToString("yyyy-MM-dd"), 15));
}


//Q19

Console.WriteLine("\n========================================");
Console.WriteLine("                 Q19");
Console.WriteLine("========================================\n");

var hardestQuestions19 = db.AttemptAnswerList
    .Where(answer => answer.SelectedChoiceId.HasValue)
    .GroupBy(answer => answer.QuestionId)
    .Where(questionAnswers => questionAnswers.Count() >= 50)
    .Select(questionAnswers => new HardQuestion19(
        questionAnswers.Key,
        questionAnswers.First().Question.Prompt.Length > 30
            ? questionAnswers.First().Question.Prompt[..30] + "…"
            : questionAnswers.First().Question.Prompt,
        questionAnswers.Count(),
        questionAnswers.Count(answer => answer.SelectedChoice!.IsCorrect) * 100m
            / questionAnswers.Count()))
    .OrderBy(question => question.CorrectPercentage)
    .ThenBy(question => question.QuestionId)
    .Take(10);

PrintRow(("Question Id", 13), ("Prompt (first 30 chars)", 35),
         ("Answers", 12), ("Correct", 12));

Console.WriteLine();

foreach (var question in hardestQuestions19)
{
    PrintRow(
        (question.QuestionId.ToString(), 13),
        (question.Prompt, 35),
        (question.Answers.ToString(), 12),
        ($"{question.CorrectPercentage:F1}%", 12));
}


//Q20

Console.WriteLine("\n========================================");
Console.WriteLine("                 Q20");
Console.WriteLine("========================================\n");

var passedStudents20 = db.StudentList
    .SelectMany(student => student.Memberships
        .Where(membership =>
            membership.IsActive &&
            !membership.IsDeleted &&
            membership.Program.IsActive &&

            membership.Program.ProgramCourses
                .Where(programCourse =>
                    programCourse.IsRequired &&
                    programCourse.RecommendedTerm == 1)
                .All(programCourse =>
                    student.Enrollments.Any(enrollment =>
                        enrollment.Section.Course.Id == programCourse.CourseId &&
                        enrollment.EnrollmentStatusId == 2 &&
                        enrollment.FinalScore.HasValue &&
                        enrollment.FinalScore.Value >= enrollment.Section.Course.PassingScore
                    )
                )
        ),
        (student, membership) => new PassedStudent20(
            membership.Program.Code,
            student.StudentNumber,
            $"{student.User.FirstName} {student.User.LastName}",
            membership.Program.ProgramCourses.Count(programCourse =>
                programCourse.IsRequired &&
                programCourse.RecommendedTerm == 1)
        ))
    .OrderBy(student => student.ProgramCode)
    .ThenBy(student => student.StudentNumber);

PrintRow(("Program Code", 15), ("Student Number", 18),
         ("Student Name", 30), ("First-Term Courses", 20));

Console.WriteLine();

foreach (var student in passedStudents20)
{
    PrintRow(
        (student.ProgramCode, 15),
        (student.StudentNumber, 18),
        (student.StudentName, 30),
        (student.FirstTermCourses.ToString(), 20));
}
