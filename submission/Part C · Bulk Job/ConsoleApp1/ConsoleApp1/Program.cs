
using ClosedXML.Excel;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using RepoDb;
using System.Data;
using static ConsoleApp1.Records;

var configrations = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsetting.json")
    .Build();

var connectionString = configrations.GetConnectionString("DefaultConnection")
    ?? throw new Exception("Connection string was not found.");

GlobalConfiguration.Setup().UseSqlServer();

using var connection = new SqlConnection(connectionString);





// Step 1: Read Excel
var filePath = Path.Combine(
    AppContext.BaseDirectory,
    "student-updates.xlsx"
);

using var workbook = new XLWorkbook(filePath);
var worksheet = workbook.Worksheet("Students");

var studentUpdates = new List<StudentUpdate>();

foreach (var row in worksheet.RowsUsed().Skip(1))
{
    var studentNumber = row.Cell(1).GetString();

    decimal? currentGpa = null;
    var hasInvalidGpa = false;

    if (!row.Cell(2).IsEmpty())
    {
        if (row.Cell(2).TryGetValue<decimal>(out var gpa))
            currentGpa = gpa;
        else
            hasInvalidGpa = true;
    }

    string? emergencyPhone = row.Cell(3).IsEmpty()
        ? null
        : row.Cell(3).GetString();

    studentUpdates.Add(
        new StudentUpdate(
            row.RowNumber(),
            studentNumber,
            currentGpa,
            emergencyPhone,
            hasInvalidGpa
        )
    );
}

Console.WriteLine($"Rows read: {studentUpdates.Count}");





// Step 2: Load Existing Student Numbers and Current GPA
const string sql = """
    SELECT StudentNumber, CurrentGpa
    FROM [identity].[StudentProfiles];
    """;

var currentStudentProfiles = (await connection.QueryAsync<StudentProfileGpa>(sql)).ToList();

var existingStudentNumbers = currentStudentProfiles
    .Select(profile => profile.StudentNumber.Trim())
    .ToHashSet(StringComparer.OrdinalIgnoreCase);

var currentGpas = currentStudentProfiles
    .ToDictionary(
        profile => profile.StudentNumber.Trim(),
        profile => profile.CurrentGpa,
        StringComparer.OrdinalIgnoreCase
    );

Console.WriteLine($"Existing students: {existingStudentNumbers.Count}");




// Step 3: Clean & Validate
var validStudentUpdates = new List<StudentUpdate>();
var rejectedCount = 0;

foreach (var studentUpdate in studentUpdates)
{
    var studentNumber = studentUpdate.StudentNumber.Trim();

    if (!existingStudentNumbers.Contains(studentNumber))
    {
        rejectedCount++;

        Console.WriteLine($"Row {studentUpdate.ExcelRowNumber}: Unknown student number");
        continue;
    }

    if (studentUpdate.HasInvalidGpa ||
        (studentUpdate.CurrentGpa is decimal gpa &&
         (gpa < 0 || gpa > 4)))
    {
        rejectedCount++;

        Console.WriteLine( $"Row {studentUpdate.ExcelRowNumber}: Invalid GPA");

        continue;
    }

    validStudentUpdates.Add(studentUpdate with { StudentNumber = studentNumber });
}

Console.WriteLine($"Valid rows: {validStudentUpdates.Count}");
Console.WriteLine($"Rejected rows: {rejectedCount}");




// Step 4: Remove Duplicates
var uniqueStudentUpdates = new Dictionary<string, StudentUpdate>(
    StringComparer.OrdinalIgnoreCase
);

foreach (var studentUpdate in validStudentUpdates)
{
    
    uniqueStudentUpdates[studentUpdate.StudentNumber] = studentUpdate;
}

var duplicatesRemoved = validStudentUpdates.Count - uniqueStudentUpdates.Count;

Console.WriteLine($"Duplicates removed: {duplicatesRemoved}");
Console.WriteLine($"Rows after duplicates: {uniqueStudentUpdates.Count}");





// Step 5: Prepare Bulk Update Data
var bulkUpdates = uniqueStudentUpdates.Values
    .Select(studentUpdate => new StudentProfileUpdate(
        studentUpdate.StudentNumber,
        studentUpdate.CurrentGpa
            ?? currentGpas[studentUpdate.StudentNumber],
        studentUpdate.EmergencyContactPhone
    ))
    .ToList();

Console.WriteLine($"Sent to bulk update: {bulkUpdates.Count}");






// Step 6: Convert Bulk Updates to DataTable
var bulkUpdateTable = new DataTable();

bulkUpdateTable.Columns.Add("StudentNumber", typeof(string));
bulkUpdateTable.Columns.Add("CurrentGpa", typeof(decimal));
bulkUpdateTable.Columns.Add("EmergencyContactPhone", typeof(string));

foreach (var update in bulkUpdates)
{
    bulkUpdateTable.Rows.Add(
        update.StudentNumber,
        update.CurrentGpa.HasValue
            ? update.CurrentGpa.Value
            : DBNull.Value,
        update.EmergencyContactPhone is not null
            ? update.EmergencyContactPhone
            : DBNull.Value
    );
}





// Step 7: Execute One Bulk Update inside Transaction
await connection.OpenAsync();

await using var transaction =
    (SqlTransaction)await connection.BeginTransactionAsync();

try
{
    var updatedRows = await connection.BulkUpdateAsync(
        "[identity].[StudentProfiles]",
        bulkUpdateTable,
        qualifiers: Field.From("StudentNumber"),
        transaction: transaction
    );

    await transaction.CommitAsync();

    Console.WriteLine("\n========== B01 Summary ==========");
    Console.WriteLine($"Rows in file: {studentUpdates.Count}");
    Console.WriteLine($"Rejected: {rejectedCount}");
    Console.WriteLine($"Duplicates removed: {duplicatesRemoved}");
    Console.WriteLine($"Sent to database: {bulkUpdates.Count}");
    Console.WriteLine($"Updated in database: {updatedRows}");
}
catch
{
    await transaction.RollbackAsync();
    throw;
}
