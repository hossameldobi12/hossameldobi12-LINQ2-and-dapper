using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1
{
    public class Recordes
    {

        public sealed record CourseRow(
        string Code,
        string Title,
        decimal CreditHours,
        string DepartmentName);

        public sealed record LoginUser(
        long Id,
        string FirstName,
        byte Status);


        public sealed record CourseRow03(
        string Code,
        string Title,
        decimal CreditHours);

        public sealed record Dashboard(
        int ActiveStudents,
        int OpenSections,
        int UnpaidInvoices);


        public sealed record Section05(
         long Id,
         string SectionCode,
         int CourseId);

        public sealed record Course05(
       int Id,
       string Code,
       string Title);


        public sealed record SectionSummary05(
        string SectionCode,
        string Code,
        string Title,
        int Students);

        public sealed record Course06(
        int Id,
        string Title);

        public sealed record Section06(string SectionCode)
        {
            public Course06? Course { get; set; }
        }

        public sealed record User07(
        string FirstName,
        string LastName,
        string Email);

        public sealed record StudentProfile07(string StudentNumber)
        {
            public User07? User { get; set; }
        }

        public sealed record Invoice07(string InvoiceNumber, decimal Remaining)
        {
            public StudentProfile07? Student { get; set; }
        }

        public sealed record InvoiceToPay08(
           long Id,
           string InvoiceNumber,
           string CurrencyCode,
           decimal TotalAmount,
           decimal PaidAmount,
           decimal Remaining
       );

        public sealed record PaymentResult08(
            bool Success,
            long PaymentId,
            decimal Remaining,
            string Message
        );

        public sealed record TermStats09(
        string TermCode,
        int Enrolled,
        int Completed,
        int Failed,
        decimal? AverageScore
    );


    }
}
