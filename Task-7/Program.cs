// See https://aka.ms/new-console-template for more information

using Microsoft.EntityFrameworkCore;
using Task_7.Entity;
using Task_7.Services;

var options = new DbContextOptionsBuilder<SchoolDbContext>()
    .UseInMemoryDatabase("School")
    .Options;

using var context = new SchoolDbContext(options);
context.Database.EnsureCreated();

if (!context.Teachers.Any())
{
    var giorgi = new Pupil { FirstName = "გიორგი", LastName = "კვარაცხელია", Gender = "კაცი", Class = "9A" };
    var teacher1 = new Teacher { FirstName = "ნინო", LastName = "ბერიძე", Gender = "ქალი", Subject = "მათემატიკა", Pupils = { giorgi } };
    var teacher2 = new Teacher { FirstName = "ლაშა", LastName = "ჭანტურია", Gender = "კაცი", Subject = "ფიზიკა", Pupils = { giorgi } };

    context.Teachers.AddRange(teacher1, teacher2);
    context.SaveChanges();
}

var service = new TeacherService(context);
var teachersOfGiorgi = service.GetAllTeachersByStudent("გიორგი");

Console.WriteLine("Teachers of გიორგი:");
foreach (var t in teachersOfGiorgi)
{
    Console.WriteLine($"{t.FirstName} {t.LastName} - {t.Subject}");
} 