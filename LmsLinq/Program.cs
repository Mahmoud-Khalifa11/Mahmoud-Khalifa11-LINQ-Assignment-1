using LmsLinq;
using LmsLinq.Data;
using LmsLinq.Models;

// Pure C# (.NET 10) in-memory LMS — practice LINQ against real-shaped data.
var db = LmsDb.CreateSeeded(seed: 42);


// Q01
var today = new DateTime(2026, 3, 15);

// Method syntax
var inactive = db.StudentList
    .Where(student => student.AdmissionDate.Year == 2025
        && (student.User.LastLoginAtUtc == null || student.User.LastLoginAtUtc < today.AddDays(-30)))
    .OrderBy(student => student.User.LastLoginAtUtc);

// Query syntax
var inactiveQuery =
    from student in db.StudentList
    where student.AdmissionDate.Year == 2025
        && (student.User.LastLoginAtUtc == null || student.User.LastLoginAtUtc < today.AddDays(-30))
    orderby student.User.LastLoginAtUtc
    select student;

//Console.WriteLine("Q01 - method syntax");
//foreach (var student in inactive)
//    Console.WriteLine($"{student.StudentNumber} {student.User.FirstName} {student.User.LastName} " +
//        $"last login: {student.User.LastLoginAtUtc?.ToString("yyyy-MM-dd") ?? "never"}");

//Console.WriteLine("Q01 - query syntax");
//foreach (var student in inactiveQuery)
//    Console.WriteLine($"{student.StudentNumber} {student.User.FirstName} {student.User.LastName} " +
//        $"last login: {student.User.LastLoginAtUtc?.ToString("yyyy-MM-dd") ?? "never"}");

//Console.WriteLine($"Same result: {inactive.SequenceEqual(inactiveQuery)}");

//----------------------------------------------------------------------------------------------------------------//
//----------------------------------------------------------------------------------------------------------------//

// Q02
// Method syntax
var moduleLessons = db.CourseList
    .Where(course => course.Code == "CS101")
    .SelectMany(course => course.Modules)
    .Where(module => module.SortOrder == 1)
    .SelectMany(module => module.Lessons)
    .OrderBy(lesson => lesson.SortOrder);

// Query syntax
var moduleLessonsQuery =
    from course in db.CourseList
    where course.Code == "CS101"
    from module in course.Modules
    where module.SortOrder == 1
    from lesson in module.Lessons
    orderby lesson.SortOrder
    select lesson;

//Console.WriteLine("Q02 - method syntax");
//foreach (var lesson in moduleLessons)
//    Console.WriteLine($"{lesson.SortOrder}. {lesson.Title} ({lesson.EstimatedMinutes ?? 0} min)");
//Console.WriteLine($"Total: {moduleLessons.Sum(lesson => lesson.EstimatedMinutes ?? 0)} min");

//Console.WriteLine("Q02 - query syntax");
//foreach (var lesson in moduleLessonsQuery)
//    Console.WriteLine($"{lesson.SortOrder}. {lesson.Title} ({lesson.EstimatedMinutes ?? 0} min)");
//Console.WriteLine($"Total: {moduleLessonsQuery.Sum(lesson => lesson.EstimatedMinutes ?? 0)} min");

//----------------------------------------------------------------------------------------------------------------//
//----------------------------------------------------------------------------------------------------------------//

// Q03
var emptySections = db.SectionList
    .Where(section => section.Term.TermCode == "2026-SPRING"
        && !section.Enrollments.Any());

//Console.WriteLine("Q03");
//foreach (var section in emptySections)
//    Console.WriteLine($"{section.SectionCode} {section.Course.Title} (capacity {section.Capacity})");

//----------------------------------------------------------------------------------------------------------------//
//----------------------------------------------------------------------------------------------------------------//

// Q04
var seniorInstructors = db.InstructorList
    .Where(instructor => instructor.Department.Code == "SE")
    .OrderBy(instructor => instructor.HireDate)
    .Take(5);

//Console.WriteLine("Q04");
//foreach (var instructor in seniorInstructors)
//    Console.WriteLine($"{instructor.HireDate:yyyy-MM-dd} {instructor.User.FirstName} {instructor.User.LastName}, {instructor.AcademicTitle}");
//----------------------------------------------------------------------------------------------------------------//
//----------------------------------------------------------------------------------------------------------------//

// Q05
var weekOrder = "SMTWRF";

var myWeek = db.EnrollmentList
    .Where(enrollment => enrollment.Student.StudentNumber == "S202500108"
        && enrollment.Section.Term.TermCode == "2026-SPRING"
        && enrollment.EnrollmentStatus.Code == "ENROLLED")
    .SelectMany(enrollment => enrollment.Section.MeetingSlots)
    .OrderBy(slot => weekOrder.IndexOf(slot.DayCode))
    .ThenBy(slot => slot.StartTime);

//Console.WriteLine("Q05");
//foreach (var slot in myWeek)
//    Console.WriteLine($"{slot.DayCode} {slot.StartTime:HH\\:mm}-{slot.EndTime:HH\\:mm} " +
//        $"{slot.Section.Course.Code} {slot.Section.Course.Title}  {slot.Section.Location}");

//----------------------------------------------------------------------------------------------------------------//
//----------------------------------------------------------------------------------------------------------------//

// Q06
var dashboard = db.SectionList
    .Where(section => section.Term.TermCode == "2026-SPRING"
        && section.Instructors.Any(assignment => assignment.Instructor.EmployeeNumber == "EMP-2015-1000"))
    .Select(section => new
    {
        section.SectionCode,
        section.Capacity,
        Enrolled = section.Enrollments.Count(enrollment => enrollment.EnrollmentStatus.Code == "ENROLLED"),
        Waitlist = section.Enrollments.Count(enrollment => enrollment.EnrollmentStatus.Code == "WAITLIST")
    })
    .Select(row => new { row.SectionCode, row.Capacity, row.Enrolled, row.Waitlist, Fill = row.Enrolled * 100 / row.Capacity })
    .OrderByDescending(row => row.Fill);

//Console.WriteLine("Q06");
//foreach (var row in dashboard)
//    Console.WriteLine($"{row.SectionCode} {row.Enrolled}/{row.Capacity} ({row.Fill}%) waitlist {row.Waitlist}");

//----------------------------------------------------------------------------------------------------------------//
//----------------------------------------------------------------------------------------------------------------//

// Q07
var collectedByMethod = db.PaymentMethodList
    .Select(method => new
    {
        method.Name,
        Total = method.Payments.Sum(payment => payment.Amount),
        Largest = method.Payments.Select(payment => payment.Amount).DefaultIfEmpty(0).Max()
    })
    .OrderByDescending(row => row.Total);

//Console.WriteLine("Q07");
//foreach (var row in collectedByMethod)
//    { 
//        Console.WriteLine($"{row.Name} {row.Total:N0} EGP largest {row.Largest:N0}");
//    }
//----------------------------------------------------------------------------------------------------------------//
//----------------------------------------------------------------------------------------------------------------//
// Q08
var freeInstructors = db.InstructorList
    .Where(instructor => !instructor.SectionAssignments
        .Any(assignment => assignment.Section.Term.TermCode == "2026-SPRING"));

//Console.WriteLine("Q08");
//foreach (var instructor in freeInstructors)
//        {
//            Console.WriteLine($"{instructor.Department.Code} {instructor.User.FirstName} {instructor.User.LastName} ({instructor.AcademicTitle})");
//        }

//----------------------------------------------------------------------------------------------------------------//
//----------------------------------------------------------------------------------------------------------------//
// Q09
var keyword = "data";

var searchResults = db.CourseList
    .Where(course => course.Title.Contains(keyword, StringComparison.OrdinalIgnoreCase))
    .Cast<object>()
    .Concat(db.ProgramList.Where(program => program.Name.Contains(keyword, StringComparison.OrdinalIgnoreCase)))
    .Concat(db.DepartmentList.Where(department => department.Name.Contains(keyword, StringComparison.OrdinalIgnoreCase)));

var coursesTab = searchResults.OfType<Course>();

//Console.WriteLine($"{searchResults.Count()} results; Courses tab:");
//foreach (var course in coursesTab)
//{
//    Console.WriteLine($"{course.Code} {course.Title}");
//}

//----------------------------------------------------------------------------------------------------------------//
//----------------------------------------------------------------------------------------------------------------//
// Q10
var promotions = db.SectionList
    .Where(section => section.Term.TermCode == "2026-SPRING"
        && section.Enrollments.Count(enrollment => enrollment.EnrollmentStatus.Code == "ENROLLED") < section.Capacity
        && section.Enrollments.Any(enrollment => enrollment.EnrollmentStatus.Code == "WAITLIST"))
    .Select(section => new
    {
        section.SectionCode,
        Next = section.Enrollments
            .Where(enrollment => enrollment.EnrollmentStatus.Code == "WAITLIST")
            .OrderBy(enrollment => enrollment.WaitlistPosition)
            .First()
    });

//Console.WriteLine("Q10");
//foreach (var row in promotions)
//{
//    Console.WriteLine($"{row.SectionCode}: promote {row.Next.Student.StudentNumber} (waitlist #{row.Next.WaitlistPosition})");
//}

//----------------------------------------------------------------------------------------------------------------//
//----------------------------------------------------------------------------------------------------------------//

// Q11
var pageNumber = 2;
var pageSize = 10;

var rosterPage = db.EnrollmentList
    .Where(enrollment => enrollment.Section.SectionCode == "CS101-T6-S1"
        && enrollment.EnrollmentStatus.Code == "ENROLLED")
    .OrderBy(enrollment => enrollment.Student.User.LastName)
    .ThenBy(enrollment => enrollment.Student.User.FirstName)
    .Skip((pageNumber - 1) * pageSize)
    .Take(pageSize)
    .Select(enrollment => $"{enrollment.Student.User.LastName}, {enrollment.Student.User.FirstName}");

//Console.WriteLine("Q11");
//Console.WriteLine(string.Join(" | ", rosterPage));

//----------------------------------------------------------------------------------------------------------------//
//----------------------------------------------------------------------------------------------------------------//
// Q12
var invoiceSummary = db.InvoiceList
    .Where(invoice => invoice.InvoiceNumber == "INV-2026-SPRING-S202100014")
    .Select(invoice => new
    {
        invoice.Items,
        Total = invoice.Items.Sum(item => item.LineAmount ?? 0),
        Paid = invoice.Payments.Sum(payment => payment.Amount)
    })
    .FirstOrDefault();

Console.WriteLine("Q12");
if (invoiceSummary is null)
{
    Console.WriteLine("Invoice not found");
}
else
{
    foreach (var item in invoiceSummary.Items)
    {
         Console.WriteLine($"{item.Description} {item.LineAmount}");
    }    
    //Console.WriteLine($"Total {invoiceSummary.Total} Paid {invoiceSummary.Paid} Remaining {invoiceSummary.Total - invoiceSummary.Paid}");
}
//----------------------------------------------------------------------------------------------------------------//
//----------------------------------------------------------------------------------------------------------------//

// Q14
var advisee = db.StudentList.First(student => student.StudentNumber == "S202400059");
var advisedProgram = advisee.Memberships.First(membership => membership.IsActive).Program;

var passedCourseIds = advisee.Enrollments
    .Where(enrollment => enrollment.FinalScore >= enrollment.Section.Course.PassingScore)
    .Select(enrollment => enrollment.Section.CourseId)
    .Distinct()
    .ToList();

var nextCourses = advisedProgram.ProgramCourses
    .Select(programCourse => programCourse.Course)
    .Where(course => course.IsActive
        && !passedCourseIds.Contains(course.Id)
        && course.Prerequisites.All(prerequisite => advisee.Enrollments.Any(enrollment =>
            enrollment.Section.CourseId == prerequisite.PrerequisiteCourseId
            && enrollment.FinalScore >= prerequisite.MinimumGradePercent)))
    .OrderBy(course => course.Code)
    .Select(course => course.Code);

//Console.WriteLine("Q14");
//Console.WriteLine($"{advisedProgram.Code}, passed {passedCourseIds.Count} courses");
//Console.WriteLine(string.Join(", ", nextCourses));

//----------------------------------------------------------------------------------------------------------------//
//----------------------------------------------------------------------------------------------------------------//

// Q15
var probationAbsences = db.StudentList
    .Where(student => student.CurrentGpa < 2.0m)
    .SelectMany(student => student.Enrollments
            .Where(enrollment => enrollment.Section.Term.TermCode == "2026-SPRING"
                && enrollment.EnrollmentStatus.Code == "ENROLLED"
                && enrollment.AttendanceRecords.Any(record => record.AttendanceStatus.Code == "ABSENT")),
        (student, enrollment) => $"{student.StudentNumber} {student.CurrentGpa:0.00} {enrollment.Section.Course.Code}");

Console.WriteLine("Q15");
foreach (var line in probationAbsences)
        {
            //Console.WriteLine(line);
        }

//----------------------------------------------------------------------------------------------------------------//
//----------------------------------------------------------------------------------------------------------------//
// Q16
var perfectAttendance = db.EnrollmentList
    .Where(enrollment => enrollment.Section.Term.TermCode == "2025-SPRING"
        && enrollment.AttendanceRecords.Any()
        && enrollment.AttendanceRecords.All(record => record.AttendanceStatus.CountsAsPresent
            && record.MinutesLate == 0))
    .Select(enrollment => $"{enrollment.Student.StudentNumber} {enrollment.Section.Course.Code} " +
        $"({enrollment.AttendanceRecords.Count} sessions)");

Console.WriteLine("Q16");
foreach (var line in perfectAttendance)
{ 
    //Console.WriteLine(line);
}
//----------------------------------------------------------------------------------------------------------------//
//----------------------------------------------------------------------------------------------------------------//

// Q17
var atRiskStudents = db.StudentList
    .Where(student => student.CurrentGpa < 2.0m
        && student.Enrollments.Any(enrollment => enrollment.Section.Term.TermCode == "2026-SPRING"
            && enrollment.EnrollmentStatus.Code == "ENROLLED"))
    .Select(student => new
    {
        student.StudentNumber,
        student.CurrentGpa,
        Owes = student.Invoices.Sum(invoice => invoice.TotalAmount - invoice.PaidAmount)
    })
    .Where(row => row.Owes > 0)
    .OrderBy(row => row.CurrentGpa)
    .ThenByDescending(row => row.Owes);

Console.WriteLine("Q17");
foreach (var row in atRiskStudents)
{    
    //Console.WriteLine($"{row.StudentNumber} GPA {row.CurrentGpa:0.00} owes {row.Owes}");
}

//----------------------------------------------------------------------------------------------------------------//
//----------------------------------------------------------------------------------------------------------------//
// Q18
var hardestCourses = db.CourseList
    .Select(course => new
    {
        course.Code,
        Scores = course.Sections
            .Where(section => section.Term.TermCode == "2025-SPRING")
            .SelectMany(section => section.Enrollments)
            .Where(enrollment => enrollment.FinalScore != null)
            .Select(enrollment => enrollment.FinalScore ?? 0)
            .ToList()
    })
    .Where(row => row.Scores.Any())
    .Select(row => new { row.Code, Average = row.Scores.Average(), Lowest = row.Scores.Min(), Highest = row.Scores.Max() })
    .OrderBy(row => row.Average)
    .Take(5);

//Console.WriteLine("Q18");
//foreach (var row in hardestCourses)
//{ 
//    Console.WriteLine($"{row.Code} avg {row.Average:0.00} min {row.Lowest:0.00} max {row.Highest:0.00}");
//}
//----------------------------------------------------------------------------------------------------------------//
//----------------------------------------------------------------------------------------------------------------//

// Q19
var transcript = db.EnrollmentList
    .Where(enrollment => enrollment.Student.StudentNumber == "S202300178"
        && enrollment.FinalGrade != null)
    .OrderBy(enrollment => enrollment.Section.Term.StartDate)
    .ThenBy(enrollment => enrollment.Section.Course.Code);

var creditsEarned = transcript
    .Where(enrollment => enrollment.FinalScore >= enrollment.Section.Course.PassingScore)
    .Sum(enrollment => enrollment.Section.Course.CreditHours);

var lastTerm = transcript.LastOrDefault()?.Section.Term.TermCode ?? "none";

//Console.WriteLine("Q19");
//foreach (var enrollment in transcript)
//{ 
//    Console.WriteLine($"{enrollment.Section.Term.TermCode} {enrollment.Section.Course.Code} " +
//        $"{enrollment.FinalGrade} {enrollment.Section.Course.CreditHours}h");
//}

//Console.WriteLine($"Credits earned: {creditsEarned} | Last term: {lastTerm}");

// Q20
var needExtraSection = db.CourseList
    .Select(course => new
    {
        course.Code,
        Sections = course.Sections.Where(section => section.Term.TermCode == "2026-SPRING").ToList()
    })
    .Where(row => row.Sections.Any()
        && row.Sections.All(section => section.Enrollments
            .Count(enrollment => enrollment.EnrollmentStatus.Code == "ENROLLED") * 100 >= section.Capacity * 80)
        && row.Sections.Any(section => section.Enrollments
            .Any(enrollment => enrollment.EnrollmentStatus.Code == "WAITLIST")));

Console.WriteLine("Q20");
foreach (var row in needExtraSection)
{
    Console.WriteLine($"{row.Code}: {row.Sections.Count} sections");
}





























Console.ReadLine();