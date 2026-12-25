

using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;
using System.Text;
using static ConsoleApp1.Recordes;
using static System.Collections.Specialized.BitVector32;


var configrations = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsetting.json")
    .Build();

var connectionString = configrations.GetConnectionString("DefaultConnection") ?? throw new Exception();

using var connection = new SqlConnection(connectionString);





//D01
Console.WriteLine("\n========================================");
Console.WriteLine("                 D01");
Console.WriteLine("========================================\n");


for (int run01 = 1; run01 <= 2; run01++)
{
    string? departmentCode01 = run01 == 1 ? "CS" : null;
    string? title01 = run01 == 1 ? "data" : null;
    decimal? minCreditHours01 = run01 == 1 ? 3 : null;

    int pageNumber01 = run01;
    int pageSize01 = 10;
    int offset01 = (pageNumber01 - 1) * pageSize01;

    var sql01 = new StringBuilder();
    var parameters01 = new DynamicParameters();

    sql01.Append("""
        SELECT
            c.Code,
            c.Title,
            c.CreditHours,
            d.Name AS DepartmentName
        FROM academic.Courses AS c
        INNER JOIN academic.Departments AS d
            ON c.DepartmentId = d.Id
        WHERE 1 = 1
        """);

    if (!string.IsNullOrEmpty(departmentCode01))
    {
        sql01.Append(" AND d.Code = @DepartmentCode");
        parameters01.Add("DepartmentCode", departmentCode01);
    }

    if (!string.IsNullOrWhiteSpace(title01))
    {
        sql01.Append(" AND c.Title LIKE @Title");
        parameters01.Add("Title", $"%{title01}%");
    }

    if (minCreditHours01.HasValue)
    {
        sql01.Append(" AND c.CreditHours >= @MinCreditHours");
        parameters01.Add("MinCreditHours", minCreditHours01.Value);
    }

    sql01.AppendLine();

    sql01.Append("""
        ORDER BY c.Title
        OFFSET @Offset ROWS
        FETCH NEXT @PageSize ROWS ONLY
        """);

    parameters01.Add("Offset", offset01);
    parameters01.Add("PageSize", pageSize01);

    var courses01 = await connection.QueryAsync<CourseRow>(
        sql01.ToString(),
        parameters01
    );

    Console.WriteLine($"\nPage {pageNumber01}");
    Console.WriteLine(
        $"{"Page",-12}{"Course Code",-20}{"Course Title",-30}{"Credit Hours",-16}{"Department"}");

    foreach (var row in courses01)
    {
        Console.WriteLine(
            $"{pageNumber01,-12}{row.Code,-20}{row.Title,-30}{row.CreditHours,-16:F2}{row.DepartmentName}");
    }
}



//D02
Console.WriteLine("\n========================================");
Console.WriteLine("                 D02");
Console.WriteLine("========================================\n");



string email02 = "daniel.johnson.002@faculty.northbridge.edu";
string wrongEmail02 = "ghost@simulation.academy";

var sql02 = """
    SELECT Id, FirstName, Status
    FROM [identity].Users
    WHERE Email = @Email
    """;


var user02 = await connection.QuerySingleOrDefaultAsync<LoginUser>(
    sql02,
    new { Email = email02 }
);

if (user02 is not null)
    Console.WriteLine($"welcome {user02.FirstName}");
else
    Console.WriteLine("wrong e-mail or password");

// Use SingleOrDefault because Email is unique.
// If duplicate emails exist, it throws an exception instead of silently returning the first user.
// If no user is found, it returns null.
var wrongUser02 = await connection.QuerySingleOrDefaultAsync<LoginUser>(
    sql02,
    new { Email = wrongEmail02 }
);

if (wrongUser02 is not null)
    Console.WriteLine($"welcome {wrongUser02.FirstName}");
else
    Console.WriteLine("wrong e-mail or password");


// D03
Console.WriteLine("\n========================================");
Console.WriteLine("                 D03");
Console.WriteLine("========================================\n");

for (int run03 = 1; run03 <= 2; run03++)
{
    string runName03 = run03 == 1 ? "first" : "second";

    // Step 1: Check
    var sqlCheck03 = """
        SELECT Id
        FROM academic.Courses
        WHERE Code = @Code
        """;

    int? courseId03 = await connection.QueryFirstOrDefaultAsync<int?>(
        sqlCheck03,
        new { Code = "CS999" }
    );

    // Step 2: Create
    if (courseId03 is null)
    {
        var sqlInsert03 = """
            INSERT INTO academic.Courses
                (Code, Title, CreditHours, DepartmentId)
            OUTPUT INSERTED.Id
            SELECT
                @Code,
                @Title,
                @CreditHours,
                d.Id
            FROM academic.Departments AS d
            WHERE d.Code = @DepartmentCode
            """;

        courseId03 = await connection.ExecuteScalarAsync<int>(
            sqlInsert03,
            new
            {
                Code = "CS999",
                Title = "Cloud Security",
                CreditHours = 3,
                DepartmentCode = "CS"
            }
        );

        Console.WriteLine(
            $"{runName03,-20}{"create",-20}created CS999, Id {courseId03}"
        );
    }
    else
    {
        Console.WriteLine(
            $"{runName03,-20}{"create",-20}CS999 already exists (Id {courseId03})"
        );
    }

    // Step 3: Update
    var sqlUpdate03 = """
        UPDATE academic.Courses
        SET
            Title = @Title,
            CreditHours = @CreditHours
        WHERE Id = @Id
          AND (
              Title <> @Title
              OR CreditHours <> @CreditHours
          )
        """;

    int rowsUpdated03 = await connection.ExecuteAsync(
        sqlUpdate03,
        new
        {
            Id = courseId03,
            Title = "Cloud Security Engineering",
            CreditHours = 4
        }
    );

    // Step 4: Report
    Console.WriteLine(
        $"{runName03,-20}{"update",-20}" +
        (rowsUpdated03 == 0
            ? "0 rows updated: already up to date"
            : $"{rowsUpdated03} row updated")
    );

    // Step 5: Verify
    var sqlVerify03 = """
        SELECT
            Code,
            Title,
            CreditHours
        FROM academic.Courses
        WHERE Id = @Id
        """;

    var course03 = await connection.QuerySingleAsync<CourseRow03>(
        sqlVerify03,
        new { Id = courseId03 }
    );

    Console.WriteLine(
        $"{runName03,-20}{"verify",-20}" +
        $"{course03.Code} | {course03.Title} | {course03.CreditHours} h"
    );
}


// D04
Console.WriteLine("\n========================================");
Console.WriteLine("                 D04");
Console.WriteLine("========================================\n");


var sql04 = """
    SELECT TOP (1) Id
    FROM delivery.AcademicTerms
    WHERE Status = @Status
    ORDER BY StartDate DESC
    """;

int currentTermId04 = await connection.QuerySingleAsync<int>(
    sql04,
    new { Status = 1 }
);


var sqlCount04 = """
    SELECT
        (
            SELECT COUNT(*)
            FROM [identity].StudentProfiles AS sp
            INNER JOIN [identity].Users AS u
                ON sp.UserId = u.Id
            WHERE u.Status = @ActiveStatus
        ) AS ActiveStudents,

        (
            SELECT COUNT(*)
            FROM delivery.Sections AS s
            WHERE s.TermId = @CurrentTermId
              AND s.Status = @OpenStatus
        ) AS OpenSections,

        (
            SELECT COUNT(*)
            FROM finance.Invoices AS i
            WHERE i.TotalAmount > i.PaidAmount
        ) AS UnpaidInvoices
    """;


var dashboard04 = await connection.QuerySingleAsync<Dashboard>(
    sqlCount04,
    new
    {
        ActiveStatus = 1,
        CurrentTermId = currentTermId04,
        OpenStatus = 1
    }
);


Console.WriteLine(
    $"{"Active Students",-20}{"Open Sections",-20}{"Unpaid Invoices"}");

Console.WriteLine(
    $"{dashboard04.ActiveStudents,-20}" +
    $"{dashboard04.OpenSections,-20}" +
    $"{dashboard04.UnpaidInvoices}");




// D05
Console.WriteLine("\n========================================");
Console.WriteLine("                 D05");
Console.WriteLine("========================================\n");

// Step 1: Run the old version



// Problem: N+1 Query Problem.
// The code executes one query to get all sections,
// then two additional queries for every section.
// This causes many database round trips.
// As the number of sections increases, execution time increases significantly.




var stopwatchOld05 = System.Diagnostics.Stopwatch.StartNew();

var sections05 = await connection.QueryAsync<Section05>(
    """
    SELECT
        Id,
        SectionCode,
        CourseId
    FROM delivery.Sections
    WHERE TermId = @TermId
    """,
    new { TermId = currentTermId04 }
);

foreach (var section05 in sections05)
{
    var course05 = await connection.QueryFirstAsync<Course05>(
        """
        SELECT
            Id,
            Code,
            Title
        FROM academic.Courses
        WHERE Id = @Id
        """,
        new { Id = section05.CourseId }
    );

    var students05 = await connection.ExecuteScalarAsync<int>(
        """
        SELECT COUNT(*)
        FROM delivery.Enrollments
        WHERE SectionId = @Id
        """,
        new { Id = section05.Id }
    );

    Console.WriteLine(
        $"old          {section05.SectionCode} | " +
        $"{course05.Code} | {course05.Title} | {students05}"
    );
}

stopwatchOld05.Stop();

Console.WriteLine(
    $"old took {stopwatchOld05.ElapsedMilliseconds} ms"
);





// Step 2: Fix - New version

// The new version is significantly faster because it reduces
// thousands of database round trips to a single query.
// Using JOIN and a correlated subquery avoids the N+1 Query Problem.

var stopwatchNew05 = System.Diagnostics.Stopwatch.StartNew();

var sqlNew05 = """
    SELECT
        s.SectionCode,
        c.Code,
        c.Title,
        (
            SELECT COUNT(*)
            FROM delivery.Enrollments AS e
            WHERE e.SectionId = s.Id
        ) AS Students
    FROM delivery.Sections AS s
    INNER JOIN academic.Courses AS c
        ON s.CourseId = c.Id
    WHERE s.TermId = @TermId
    """;

var sectionsNew05 = await connection.QueryAsync<SectionSummary05>(
    sqlNew05,
    new { TermId = currentTermId04 }
);

foreach (var section05 in sectionsNew05)
{
    Console.WriteLine(
        $"new          {section05.SectionCode} | " +
        $"{section05.Code} | {section05.Title} | {section05.Students}"
    );
}

stopwatchNew05.Stop();

Console.WriteLine(
    $"new took {stopwatchNew05.ElapsedMilliseconds} ms"
);


// Step 3: Compare

Console.WriteLine("\n========== Performance Comparison ==========");

Console.WriteLine(
    $"Old Version: {stopwatchOld05.ElapsedMilliseconds} ms"
);

Console.WriteLine(
    $"New Version: {stopwatchNew05.ElapsedMilliseconds} ms"
);







// D06
Console.WriteLine("\n========================================");
Console.WriteLine("                 D06");
Console.WriteLine("========================================\n");

// Step 1: Get Current Term

var sqlTerm06 = """
    SELECT TOP (1) Id
    FROM delivery.AcademicTerms
    WHERE Status = @Status
    ORDER BY StartDate DESC
    """;

int currentTermId06 = await connection.QuerySingleAsync<int>(
    sqlTerm06,
    new { Status = 1 }
);

// Step 2: Get Sections with Courses

var sql06 = """
    SELECT
        s.SectionCode,
        c.Id,
        c.Title
    FROM delivery.Sections AS s
    INNER JOIN academic.Courses AS c
        ON s.CourseId = c.Id
    WHERE s.TermId = @TermId
    """;

var sections06 = await connection.QueryAsync<Section06, Course06, Section06>(
    sql06,
    (section06, course06) =>
    {
        section06.Course = course06;
        return section06;
    },
    new { TermId = currentTermId06 }
);

// Dapper uses Id as the default splitOn column.
// It knows that Course columns start from Id.



Console.WriteLine(
    $"{"Section",-20}{"Course Title"}"
);

foreach (var section06 in sections06)
{
    Console.WriteLine(
        $"{section06.SectionCode,-20}{section06.Course?.Title}"
    );
}



// D07
Console.WriteLine("\n========================================");
Console.WriteLine("                 D07");
Console.WriteLine("========================================\n");

// Step 1: Get Current Term

var sqlTerm07 = """
    SELECT TOP (1) Id
    FROM delivery.AcademicTerms
    WHERE Status = @Status
    ORDER BY StartDate DESC
    """;

int currentTermId07 = await connection.QuerySingleAsync<int>(
    sqlTerm07,
    new { Status = 1 }
);

// Step 2: Get Top 10 Unpaid Invoices

var sql07 = """
    SELECT TOP (10)
        i.InvoiceNumber,
        (i.TotalAmount - i.PaidAmount) AS Remaining,

        sp.StudentNumber,

        u.FirstName,
        u.LastName,
        u.Email
    FROM finance.Invoices AS i
    INNER JOIN [identity].StudentProfiles AS sp
        ON i.StudentId = sp.Id
    INNER JOIN [identity].Users AS u
        ON sp.UserId = u.Id
    WHERE i.TermId = @TermId
      AND i.TotalAmount > i.PaidAmount
    ORDER BY Remaining DESC
    """;

// Step 3: Multi-Mapping

// splitOn tells Dapper where each mapped object starts.
// Without splitOn, Dapper uses "Id" by default.
// Since the SELECT statement does not contain an Id column,
// Dapper cannot identify where StudentProfile and User data start.

var invoices07 = await connection.QueryAsync<
    Invoice07,
    StudentProfile07,
    User07,
    Invoice07>(
    sql07,
    (invoice07, student07, user07) =>
    {
        student07.User = user07;
        invoice07.Student = student07;

        return invoice07;
    },
    new { TermId = currentTermId07 },
    splitOn: "StudentNumber,FirstName"
);

// Step 4: Print

int invoiceCount07 = invoices07.Count();

Console.WriteLine($"Current Term Id: {currentTermId07}");
Console.WriteLine($"Invoices found: {invoiceCount07}");

// The latest term (TermId = 12) has no invoices in the database.
// Although it contains sections, no invoices have been generated for it.
// Therefore, D07 correctly returns zero invoices for the current term.
// We should not use an older term just to get invoice results,
// because the assignment specifically asks for the current term.

if (invoiceCount07 == 0)
{
    Console.WriteLine(
        "No unpaid invoices found for the current term."
    );
}
else
{
    Console.WriteLine(
        $"{"Invoice Number",-25}" +
        $"{"Student Number",-25}" +
        $"{"Student Name",-30}" +
        $"{"Email",-45}" +
        "Remaining (EGP)"
    );

    foreach (var invoice07 in invoices07)
    {
        string studentName07 =
            $"{invoice07.Student!.User!.FirstName} " +
            $"{invoice07.Student.User.LastName}";

        Console.WriteLine(
            $"{invoice07.InvoiceNumber,-25}" +
            $"{invoice07.Student.StudentNumber,-25}" +
            $"{studentName07,-30}" +
            $"{invoice07.Student.User.Email,-45}" +
            $"{invoice07.Remaining:F2}"
        );
    }
}









// D08
Console.WriteLine("\n========================================");
Console.WriteLine("                 D08");
Console.WriteLine("========================================\n");

// Ensure connection is open.
if (connection.State != ConnectionState.Open)
{
    await connection.OpenAsync();
}

// Step 1: Find the oldest unpaid invoice.
var sqlFind08 = """
    SELECT TOP (1)
        Id,
        InvoiceNumber,
        CurrencyCode,
        TotalAmount,
        PaidAmount,
        TotalAmount - PaidAmount AS Remaining
    FROM finance.Invoices
    WHERE TotalAmount > PaidAmount
    ORDER BY IssuedAtUtc ASC, Id ASC;
    """;

var invoice08 = await connection.QuerySingleOrDefaultAsync<InvoiceToPay08>(
    sqlFind08
);

if (invoice08 is null)
{
    Console.WriteLine("No unpaid invoices found.");
}
else
{
    Console.WriteLine($"Invoice: {invoice08.InvoiceNumber}");
    Console.WriteLine($"Remaining: {invoice08.Remaining:N2} EGP\n");

    // Try 1: Pay 500.
    var result50008 = await ProcessPayment08(
        connection,
        invoice08,
        500m
    );

    Console.WriteLine($"{"pay 500",-23}{result50008.Message}");

    // Try 2: Pay more than the remaining amount.
    var tooMuch08 = result50008.Remaining + 1m;

    var resultTooMuch08 = await ProcessPayment08(
        connection,
        invoice08,
        tooMuch08
    );

    Console.WriteLine($"{"pay too much",-23}{resultTooMuch08.Message}");

    // Try 3: Pay zero.
    var resultZero08 = await ProcessPayment08(
        connection,
        invoice08,
        0m
    );

    Console.WriteLine($"{"pay 0",-23}{resultZero08.Message}");

    // Try 4: Pay exactly what remains.
    var resultRest08 = await ProcessPayment08(
        connection,
        invoice08,
        result50008.Remaining
    );

    Console.WriteLine($"{"pay the rest",-23}{resultRest08.Message}");
}


// Process payment method.
static async Task<PaymentResult08> ProcessPayment08(
    SqlConnection connection,
    InvoiceToPay08 invoice08,
    decimal amount08)
{
    // Validate before opening a transaction.
    if (amount08 <= 0)
    {
        return new PaymentResult08(
            false,
            0,
            invoice08.Remaining,
            "rejected: amount must be more than 0"
        );
    }

    // Ensure connection is open.
    if (connection.State != ConnectionState.Open)
    {
        await connection.OpenAsync();
    }

    await using var transaction08 = await connection.BeginTransactionAsync();

    try
    {
        // Insert payment.
        var sqlInsertPayment08 = """
            INSERT INTO finance.Payments
            (
                InvoiceId,
                PaymentMethodId,
                Amount,
                CurrencyCode,
                PaidAtUtc,
                CreatedByUserId,
                Status
            )
            OUTPUT INSERTED.Id
            VALUES
            (
                @InvoiceId,
                @PaymentMethodId,
                @Amount,
                @CurrencyCode,
                @PaidAtUtc,
                @CreatedByUserId,
                @PaymentStatus
            );
            """;

        var paymentId08 = await connection.ExecuteScalarAsync<long>(
            sqlInsertPayment08,
            new
            {
                InvoiceId = invoice08.Id,
                PaymentMethodId = 1,
                Amount = amount08,
                CurrencyCode = invoice08.CurrencyCode,
                PaidAtUtc = DateTime.UtcNow,
                CreatedByUserId = 3,
                PaymentStatus = (byte)2
            },
            transaction08
        );

        // Update invoice.
        var sqlUpdateInvoice08 = """
            UPDATE finance.Invoices
            SET PaidAmount = PaidAmount + @Amount
            WHERE Id = @InvoiceId
              AND TotalAmount - PaidAmount >= @Amount;
            """;

        var rowsUpdated08 = await connection.ExecuteAsync(
            sqlUpdateInvoice08,
            new
            {
                InvoiceId = invoice08.Id,
                Amount = amount08
            },
            transaction08
        );

        // Rollback if update failed.
        if (rowsUpdated08 == 0)
        {
            await transaction08.RollbackAsync();

            var remainingAfterRollback08 =
                await connection.ExecuteScalarAsync<decimal>(
                    """
                    SELECT TotalAmount - PaidAmount
                    FROM finance.Invoices
                    WHERE Id = @InvoiceId;
                    """,
                    new { InvoiceId = invoice08.Id }
                );

            var paymentsCount08 =
                await connection.ExecuteScalarAsync<int>(
                    """
                    SELECT COUNT(*)
                    FROM finance.Payments
                    WHERE InvoiceId = @InvoiceId;
                    """,
                    new { InvoiceId = invoice08.Id }
                );

            return new PaymentResult08(
                false,
                0,
                remainingAfterRollback08,
                $"rolled back: payment is more than the remaining amount (payments still {paymentsCount08})"
            );
        }

        // Get remaining amount.
        var remaining08 = await connection.ExecuteScalarAsync<decimal>(
            """
            SELECT TotalAmount - PaidAmount
            FROM finance.Invoices
            WHERE Id = @InvoiceId;
            """,
            new { InvoiceId = invoice08.Id },
            transaction08
        );

        // Mark invoice as paid if fully paid.
        if (remaining08 == 0)
        {
            await connection.ExecuteAsync(
                """
                UPDATE finance.Invoices
                SET Status = @PaidStatus
                WHERE Id = @InvoiceId;
                """,
                new
                {
                    InvoiceId = invoice08.Id,
                    PaidStatus = (byte)3
                },
                transaction08
            );
        }

        // Commit transaction.
        await transaction08.CommitAsync();

        var message08 = remaining08 == 0
            ? $"payment {paymentId08} recorded, invoice {invoice08.InvoiceNumber} is fully paid"
            : $"payment {paymentId08} recorded, remaining {remaining08:N2} EGP";

        return new PaymentResult08(
            true,
            paymentId08,
            remaining08,
            message08
        );
    }
    catch
    {
        await transaction08.RollbackAsync();
        throw;
    }
}


// D09
Console.WriteLine("\n========================================");
Console.WriteLine("                 D09");
Console.WriteLine("========================================\n");

const string sql09 = """
    SELECT
        t.TermCode,
        COUNT(*) AS Enrolled,
        SUM(CASE WHEN es.Code = @CompletedCode THEN 1 ELSE 0 END) AS Completed,
        SUM(CASE WHEN es.Code = @FailedCode THEN 1 ELSE 0 END) AS Failed,
        AVG(e.FinalScore) AS AverageScore
    FROM delivery.Enrollments e
    INNER JOIN delivery.Sections s
        ON s.Id = e.SectionId
    INNER JOIN academic.Courses c
        ON c.Id = s.CourseId
    INNER JOIN delivery.AcademicTerms t
        ON t.Id = s.TermId
    INNER JOIN ref.EnrollmentStatuses es
        ON es.Id = e.EnrollmentStatusId
    WHERE c.Code = @CourseCode
    GROUP BY t.TermCode
    HAVING COUNT(*) >= @MinimumEnrollments
    ORDER BY t.TermCode;
    """;



var parameters09 = new
{
    CourseCode = "CS101",
    CompletedCode = "COMPLETED",
    FailedCode = "FAILED",
    MinimumEnrollments = 20
};

var termStats09 = await connection.QueryAsync<TermStats09>(
    sql09,
    parameters09
);

Console.WriteLine(
    $"{"Term",-20}{"Enrolled",-15}{"Completed",-15}{"Failed",-15}{"Average Score"}");

foreach (var term09 in termStats09)
{
    Console.WriteLine(
        $"{term09.TermCode,-20}" +
        $"{term09.Enrolled,-15}" +
        $"{term09.Completed,-15}" +
        $"{term09.Failed,-15}" +
        $"{(term09.AverageScore?.ToString("F2") ?? "N/A")}");
}



// D10
Console.WriteLine("\n========================================");
Console.WriteLine("                 D10");
Console.WriteLine("========================================\n");


string[] courseCodes10 =
[
    "CS999",
    "OLD101",
    "OLD102"
];

const string sql10 = """
    UPDATE academic.Courses
    SET IsActive = 0
    WHERE Code IN @Codes
      AND IsActive = 1;
    """;

// First Run
var firstRun10 = await connection.ExecuteAsync(
    sql10,
    new { Codes = courseCodes10 }
);

Console.WriteLine("Run        Output");
Console.WriteLine("----------------------------------------");
Console.WriteLine(
    $"{"first",-11}{firstRun10} {(firstRun10 == 1 ? "course" : "courses")} retired"
);

// Second Run
var secondRun10 = await connection.ExecuteAsync(
    sql10,
    new { Codes = courseCodes10 }
);

Console.WriteLine(
    $"{"second",-11}{secondRun10} {(secondRun10 == 1 ? "course" : "courses")} retired"
);