using CourseRegistrationSystem_LLD.Models;
using CourseRegistrationSystem_LLD.Repositories;
using CourseRegistrationSystem_LLD.Services;

var repo = new InMemoryCourseRepository();
var courseService = new CourseService(repo);
var registrationService = new RegistrationService(repo);

var course = courseService.CreateCourse("Distributed Systems", 2);

var s1 = new Student("Alice");
var s2 = new Student("Bob");
var s3 = new Student("Charlie");

registrationService.Register(s1, course.Id);
registrationService.Register(s2, course.Id);

try
{
    registrationService.Register(s3, course.Id);
}
catch (Exception ex)
{
    Console.WriteLine(ex.Message);
}

registrationService.Drop(s1, course.Id);
Console.WriteLine("Charlie should now be enrolled from waitlist.");
