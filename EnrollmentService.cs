public class EnrollmentService
{
    public EnrollmentRecord ProcessRegistration(Student? student, Course? course)
    {
        if (student is null)
            throw new ArgumentNullException(nameof(student));
        if (course is null)
            throw new ArgumentNullException(nameof(course));
        if (course.EnrolledCount >= course.Capacity)
            throw new CapacityReachedException(course.Code);
        
       string Standing  = student.GPA switch
        {
            >= 3.5m => "Honers",
            >= 2.5m => "Good Standing",
            >= 2.0m => "Probation",
            _ => "Academic Warning"
        };

        Console.WriteLine($"{student.Name} is in {Standing}");

        return new EnrollmentRecord (student.Id, course.Code, DateTime.Now);
    }
}