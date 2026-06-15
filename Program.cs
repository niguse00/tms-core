using System.Diagnostics;

string? region = null;

string? upperRegion = region?.ToUpper();

Console.WriteLine($"Region (conditional): {upperRegion}");

string displayRegion = region ?? "Unassigned";
Console.WriteLine($"Region (coalsced): {displayRegion}");

region??= "Addis Abeba";
Console.WriteLine($"Region (assigned): {region}");

 string studentName = "Abeba";
 string studentId = "STU-001";
 int enrollmentCount = 3;
 decimal grantAmount = 1999.99m;
 DateTime enrolledAt = DateTime.UtcNow;
 string? campusRegion = null;

 Console.WriteLine($"Student: {studentName} ({studentId})");
 Console.WriteLine($"Courses: {enrollmentCount})");
 Console.WriteLine($"Grant: {grantAmount:F2}");
 Console.WriteLine($"Enrolled: {enrolledAt:yyyy-MM-dd}");
 Console.WriteLine($"Campus: {campusRegion?? "Not assigned"}");

//  double grantPerStudent = 1999.99;
// double totalAllocation = grantPerStudent * 100_000;

// Console.WriteLine($"Total allocated (double): {totalAllocation:R}");


decimal grantPerStudent = 1999.99m;
decimal totalAllocation = grantPerStudent * 100_000;

Console.WriteLine($"Total allocated (decimal): {totalAllocation}");
Console.WriteLine($"Total allocated (formatted): {totalAllocation:F2}");

var enrollment = new EnrollmentRecord("STU-001","CS-401",DateTime.UtcNow);

Console.WriteLine(enrollment);

var corrected = enrollment with {CourseCode= "CS-402"};
Console.WriteLine(enrollment);



var duplicate = new EnrollmentRecord("STU-001","CS-401",enrollment.EnrolledAt);
Console.WriteLine($"Same data? {enrollment == duplicate}");

var course = new Course { Code = "CS-401", Title = "Advanced C#", Capacity = 30};
Console.WriteLine($"Course: {course.Title} (Capacity: {course.Capacity})");

try
{
    course.Capacity = -5;
}
catch (ArgumentOutOfRangeException ex)
{
    Console.WriteLine($"Caught: {ex.Message}");
}

try
{
    course.Title= "";
}
catch(ArgumentException ex)
{
    Console.WriteLine($"Caught:{ex.Message}");
}

var s = new Student {Id= "S1", Name= "Abeba", Age = 20, GPA = 3.8m};
Console.WriteLine($"Student: {s.Name}, GPA: {s.GPA}");

// var s1 = new Student { Id = "S2", Name = "", Age = 20, GPA= 3.0m };
// Console.WriteLine($"Student: {s1.Name}, Age: {s1.Age}, GPA: {s1.GPA}");

// var s2 = new Student { Id = "S3", Name = "Test", Age = 12, GPA = 3.0m };
// Console.WriteLine($"Student: {s2.Name}, Age: {s2.Age}, GPA: {s2.GPA}");

// var s3 = new Student { Id = "S4", Name = "Test", Age = 20, GPA = 5.0m };
// Console.WriteLine($"Student: {s3.Name}, Age: {s3.Age}, GPA: {s3.GPA}");


void PrintGradeReport(IEnumerable<IGradable> assessments)
{
Console.WriteLine("--- Grade Report---");
foreach (var item in assessments)
{
Console.WriteLine($"{item.Title}: {item.CalculateGrade():F2}%");
}



}

IGradable[] cohortAssessments = [
new Quiz { Title = "C# Basics", CorrectAnswers = 18, TotalQuestions = 20 },
new LabAssignment { Title = "Registration API", FunctionalityScore = 90m, CodeQualityScore =
85m}
];
PrintGradeReport(cohortAssessments);


var service = new EnrollmentService();



var validStudent = new Student { Id = "S1", Name = "Abeba", Age = 20, GPA = 3.8m };
var validStudent2 = new Student { Id = "S2", Name = "Bekele", Age = 22, GPA = 2.2m };

var validCourse = new Course { Code = "CS-401", Title = "Advanced C#", Capacity = 30 };
var result = service.ProcessRegistration(validStudent, validCourse);
var result2 = service.ProcessRegistration(validStudent2, validCourse);
Console.WriteLine($"Enrolled: {result.StudentId} in {result.CourseCode}");


try
{
    service.ProcessRegistration(null, validCourse);
}

catch (ArgumentNullException ex)
{
Console.WriteLine($"Guard caught: {ex.ParamName}");
}
// Test 3: Full course should throw
var fullCourse = new Course { Code = "CS-402", Title = "Full Course", Capacity = 1 };
fullCourse.EnrolledCount = 1;
try
{
    service.ProcessRegistration(validStudent, fullCourse);
}

catch (InvalidOperationException ex)
{
Console.WriteLine($"Business rule: {ex.Message}");
}

List<Student> students = [
    new Student { Id = "S1", Name= "Abeba", Age = 22, GPA= 3.8m },
    new Student { Id = "S2", Name= "Kidane", Age = 21, GPA = 2.4m},
    new Student { Id = "S3", Name= "Dawit", Age = 20, GPA= 3.1m },
    new Student { Id = "S4", Name= "Sara", Age = 23, GPA = 3.9m },
    new Student { Id = "S5", Name= "Frehiwot", Age = 19, GPA = 2.0m},
    new Student { Id = "S6", Name= "Yonas", Age = 24, GPA= 3.5m },
    new Student { Id = "S7", Name= "Meron", Age = 22, GPA =1.8m},
    new Student { Id = "S8", Name= "Tesfaye", Age = 21, GPA = 2.9m}
];

var leaderboard = students
.Where(s => s.GPA >= 3.5m).ToList();

Console.WriteLine(leaderboard.Count());

foreach (var item in leaderboard)
{
   Console.WriteLine($"{item.Name}: {item.GPA}");
}

var rank = students
.Where(s => s.GPA < 3.5m)
.OrderByDescending(s => s.GPA).ToList();

foreach (var i in rank)
{
    Console.WriteLine($"{i.Name}: {i.GPA}");
}

var averageGpa = students.Average(s => s.GPA);
Console.WriteLine($"\nClass Average GPA:{averageGpa:f2}");

var standingGroups = students
.GroupBy(s => s.GPA switch
{
    >= 3.5m => "Honers",
    >= 2.5m => "Good Standing",
    >= 2.0m => "Probation",
    _ => "Academic"
});

Console.WriteLine("\n--Academic standing Report--");

foreach (var group in standingGroups)
{
    Console.WriteLine($"\n{group.Key} ({group.Count()}):");
    foreach (var i in group)
    {
        Console.WriteLine($" {i.Name} GPA: {i.GPA}");
    }
}

string[] backendsCourses = ["C#", "ASP .NET Core"];
string[] frondtendCourses = ["TypeScript", "Angular"];
string[] allCourses = [..backendsCourses, ..frondtendCourses];

Console.WriteLine($"\nFull curriculum: {string.Join(", ", allCourses)}");

// simulate 5 database calls, each taking 300ms

// The wrong way: Blockin with Thread.sleep

var sw = Stopwatch.StartNew();
for (int i = 0; i < 5; i++)
{
    Thread.Sleep(300);
}
Console.WriteLine($"Blocking sequential: {sw.ElapsedMilliseconds}ms");

//ASYNC but still sequential: Thread released, but calls are one at a time

sw.Restart();
for(int i = 0; i < 5; i++)
{
    await Task.Delay(300);
}
Console.WriteLine($"Async sequential: {sw.ElapsedMilliseconds}ms");

//The right way: Async parallel all 5 start simultaneously

sw.Restart();
var tasks = Enumerable.Range(0,5).Select(_=> Task.Delay(300));
await Task.WhenAll(tasks);
Console.WriteLine($"Async parallel: {sw.ElapsedMilliseconds}ms");

async Task<Student> FetchStudentAsync(string id)
{
    Console.WriteLine($"Fetching {id}...");
    await Task.Delay(300);
    return new Student
    {
        Id = id,
        Name = $"Student {id}",
        Age = 20,
        GPA = id switch
        {
            "S1" => 3.8m,
            "S2" => 2.4m,
            "S3" => 3.5m,
            "S4" => 1.9m,
            "S5" => 3.2m,
            _ =>2.5m
        }
        
    };
}

async Task<Course> FetchCourseAsync(string code)
{
    Console.WriteLine($" Fetching course {code}...");
    await Task.Delay(200);

    return new Course
    {
        Code = code,
        Title = $"Course-{code}",
        Capacity = code switch
        {
            "CRS-101" => 2,
            "CRS-201" => 30,
            "CRS-301" => 15,
            _ =>25
        }
    };
}

string[] studentIds = ["S1", "S2", "S3", "S4", "S5"];
string[] courseCodes = ["CRS-101", "CRS-201", "CRS-301"];

var studentTasks = studentIds.Select(id => FetchStudentAsync(id));
var courseTasks = courseCodes.Select(code => FetchCourseAsync(code));

Student[] student = await Task.WhenAll(studentTasks);
Course[] courses = await Task.WhenAll(courseTasks);

Console.WriteLine($"\nLoaded {student.Length} students and {courses.Length} courses in {sw.ElapsedMilliseconds}ms");
foreach (var i in student)
{
Console.WriteLine($" {i.Name} GPA: {i.GPA}");
}

var enrollCourse = new Course { Code = "CRS-101", Title = "C# Mastery", Capacity = 2 };
var enrollService = new EnrollmentService();

var enrollments = new List<EnrollmentRecord>();
var failures = new List<string>();

sw.Restart();

foreach (var stude in student)
{
    try
    {
        var record = enrollService.ProcessRegistration(stude, enrollCourse);
        enrollCourse.EnrolledCount++;
        enrollments.Add(record);
        Console.WriteLine($" Enrolled:{stude.Name}");
    }
    catch (InvalidOperationException ex)
    {
        failures.Add($"{stude.Name}: {ex.Message}");
        Console.WriteLine($" Reject: {stude.Name} {ex.Message}");
    }
}

async Task SendConfirmationAsync(Student student)
{
try
{
    await Task.Delay(100); // Simulate sending email
    Console.WriteLine($" Email sent to {student.Name}");
}


catch (Exception ex)
{
// Log the failure do NOT re-throw.
// This is intentional fire-and-forget.
Console.WriteLine($" Email failed for {student.Name}: {ex.Message}");
}
}

sw.Stop();
// Calculate class average GPA from loaded students
decimal classAverage = student.Length > 0
? students.Average(s => s.GPA)
: 0m;
// Print the final report
Console.WriteLine("\n========== ENROLLMENT SUMMARY ==========");
Console.WriteLine($"Total students loaded:{student.Length}");
Console.WriteLine($"Successful enrollments: {enrollments.Count}");
Console.WriteLine($"Failed enrollments:{failures.Count}");
Console.WriteLine($"Class average GPA: {classAverage:F2}");
Console.WriteLine($"Total elapsed time: {sw.ElapsedMilliseconds}ms");
if (failures.Count > 0) 
{

Console.WriteLine("\n--- Failure Details---");
foreach (var failure in failures)
{
Console.WriteLine($" {failure}");
}
}
Console.WriteLine("========================================");

try
{
    var overflowCourse = new Course { Code = "CRS-999", Title = "Overflow Test", Capacity = 1 };
    enrollService.ProcessRegistration(
    new Student { Id = "S99", Name = "Test", Age = 20, GPA = 3.0m },
    overflowCourse
);
}


catch (CapacityReachedException ex)
{
    Console.WriteLine($"\nDomain exception caught:");
    Console.WriteLine($" Course: {ex.CourseCode}");
    Console.WriteLine($" Message: {ex.Message}");
}

