List<Student> students = new List<Student>
{
    new Student { StudentId = 1, Name = "Alice", DateOfBirth = new DateTime(2000, 5, 15) },
    new Student { StudentId = 2, Name = "Bob", DateOfBirth = new DateTime(1999, 8, 25) },
    new Student { StudentId = 3, Name = "Charlie", DateOfBirth = new DateTime(2001, 3, 10) }
};


List<Course> courses = new List<Course>
{
    new Course { CourseId = 101, Title = "Mathematics", Credits = 4 },
    new Course { CourseId = 102, Title = "Computer Science", Credits = 3 },
    new Course { CourseId = 103, Title = "Physics", Credits = 4 }
};


List<Enrollement> enrollments = new List<Enrollement>
{
    new Enrollement { EnrollmentId = 1, StudentId = 1, CourseId = 101, EnrollmentDate = new DateTime(2023, 1, 15) },
    new Enrollement { EnrollmentId = 2, StudentId = 1, CourseId = 102, EnrollmentDate = new DateTime(2023, 1, 20) },
    new Enrollement { EnrollmentId = 3, StudentId = 2, CourseId = 101, EnrollmentDate = new DateTime(2023, 1, 18) },
    new Enrollement { EnrollmentId = 4, StudentId = 3, CourseId = 103, EnrollmentDate = new DateTime(2023, 1, 22) },
    new Enrollement { EnrollmentId = 5, StudentId = 3, CourseId = 101, EnrollmentDate = new DateTime(2023, 1, 25) },
    new Enrollement { EnrollmentId = 6, StudentId = 3, CourseId = 102, EnrollmentDate = new DateTime(2023, 1, 30) }
};

//Task1
// var mathstudents = from e in enrollments join s in students on e.StudentId equals s.StudentId
//     join c in courses on e.CourseId equals c.CourseId where c.Title == "Mathematics"
//     select new
//     {
//         StudentName = s.Name,
//         CourseName = c.Title
//     };
//
// foreach (var st in mathstudents)
// {
//     Console.WriteLine(st.StudentName+ "  " + st.CourseName);
// }

//Task2
// var charlie = from e in enrollments
//     join s in students on e.StudentId equals s.StudentId
//     join c in courses on e.CourseId equals c.CourseId
//     where s.Name == "Charlie"
//     select new
//     {
//         StudentName = s.Name,
//         CourseName = c.Title
//     };
//
// foreach (var st in charlie)
// {
//     Console.WriteLine(st.StudentName+ "  " + st.CourseName);
// }
//Task3
var result =
    from s in students
    from e in enrollments
    where e.StudentId == s.StudentId
    group e by s into g
    where g.Select(e => e.CourseId).Distinct().Count() > 1
    select g.Key;
//Task4
// int GetAge(DateTime dob)
// {
//     var today = DateTime.Today;
//     var age = today.Year - dob.Year;
//     if (dob.Date > today.AddYears(-age)) age--; // adjust if birthday not reached yet
//     return age;
// }
// string GetAgeRange(int age)
// {
//     if (age < 18) return "<18";
//     if (age <= 25) return "18-25";
//     return ">25";
// }
//
// var grouped = from e in enrollments
//     join c in courses on e.CourseId equals c.CourseId
//     join s in students on e.StudentId equals s.StudentId
//     let age = GetAge(s.DateOfBirth)
//     let ageRange = GetAgeRange(age)
//     group new { students = s, courses = c, Age = age } by new { ageRange, c.Title }
//     into g
//     select new
//     {
//         AgeRange = g.Key.ageRange,
//         Course = g.Key.Title,
//         AverageAge = g.Average(x => x.Age),
//         Students = g.Select(s => s.students.Name).Distinct().ToList()
//     };

//Task5                      
// var filtered = from e in enrollments
//      join c in courses on e.CourseId equals c.CourseId
//      join s in students on e.StudentId equals s.StudentId
//      where e.EnrollmentDate >= new DateTime(2023,01,20)
//      && c.Credits >=4
//      select new
//      {
//          StudentName= s.Name,
//          CourseName = c.Title,
//          CourseCredits = c.Credits,
//          EnrollementDate = e.EnrollmentDate
//      };
// foreach (var f in filtered)
// {
//     Console.WriteLine($"{f.StudentName}  {f.CourseName}  {f.CourseCredits}  {f.EnrollementDate}");
// }

//Task6
// var credits = from e in enrollments
//       join c in courses on e.CourseId equals c.CourseId
//       join s in students on e.StudentId equals s.StudentId
//       group new {students = s, courses = c } by new {s.Name} into g
//       
//       select new
//       {
//           StudentName = g.Key.Name,
//           TotalCredits = g.Sum(x=>x.courses.Credits)
//       };
// foreach (var cr in credits)
// {
//     Console.WriteLine($"{cr.StudentName}  {cr.TotalCredits}");
// }

//Task7
// var numofstudents = from e in enrollments
//        join c in courses on e.CourseId equals c.CourseId
//        join s in students on e.StudentId equals s.StudentId
//        group new {courses = c, students = s }by new{c.Title} into g
//        select new
//        {
//            CourseName = g.Key.Title,
//            NumberOfStudents = g.Count()
//        };
// foreach (var cr in numofstudents)
// {
//     Console.WriteLine($"{cr.CourseName}  {cr.NumberOfStudents}");
// }
//Task8

var notBob = from c in courses
    where !(from e in enrollments
        join s in students on e.StudentId equals s.StudentId
        where s.Name == "Bob"
        select e.CourseId).Contains(c.CourseId)
    select c.Title;
foreach (var c in notBob)
{
    Console.WriteLine($"{c}");
}