//using LinQ;

//List<Book> books = new List<Book>()
//        {
//            new Book("The Alchemist", "Paulo Coelho", 1988),
//            new Book("Clean Code", "Robert Martin", 2008),
//            new Book("The Martian", "Andy Weir", 2011),
//            new Book("Atomic Habits", "James Clear", 2018),
//            new Book("Zero to One", "Peter Thiel", 2014)
//        };

//var after2010 = books.Where(b => b.Year > 2010);

//Console.WriteLine("after 2010:");
//foreach (var b in after2010)
//    Console.WriteLine($"{b.Title} - {b.Year}");
//Console.WriteLine();


//var orderedByAuthor = books.OrderBy(b => b.Author);

//Console.WriteLine("order by author:");
//foreach (var b in orderedByAuthor)
//    Console.WriteLine($"{b.Author} - {b.Title}");
//Console.WriteLine();


//var groupedByYear = books.GroupBy(b => b.Year);

//Console.WriteLine("by year:");
//foreach (var group in groupedByYear)
//{
//    Console.WriteLine($"Year: {group.Key}");
//    foreach (var b in group)
//        Console.WriteLine($"   {b.Title}");
//}
//Console.WriteLine();


//var titles = books.Select(b => b.Title);

//Console.WriteLine("title:");
//foreach (var t in titles)
//    Console.WriteLine(t);


//--------------------------------------------------------------------------//


//using LinQ;

//User[] users = new User[]
//        {
//            new User { Name = "Luka", Age = 16 },
//            new User { Name = "Nika", Age = 21 },
//            new User { Name = "Ana", Age = 30 },
//            new User { Name = "Gio", Age = 17 },
//            new User { Name = "Mariam", Age = 25 }
//        };

//var result = users
//                .Where(u => u.Age > 18)      
//                .OrderBy(u => u.Age)         
//                .Select(u => u.Name);         

//foreach (var name in result)
//{
//    Console.WriteLine(name);
//}


//-----------------------------------------------------------------//

//using LinQ;

//List<Student> students = new List<Student>()
//        {
//            new Student { Name = "Luka",   Age = 20, Grade = 95, City = "Tbilisi" },
//            new Student { Name = "Nika",   Age = 17, Grade = 88, City = "Batumi" },
//            new Student { Name = "Ana",    Age = 19, Grade = 92, City = "Tbilisi" },
//            new Student { Name = "Gio",    Age = 21, Grade = 85, City = "Kutaisi" },
//            new Student { Name = "Mariam", Age = 22, Grade = 91, City = "Batumi" },
//            new Student { Name = "Dato",   Age = 16, Grade = 78, City = "Tbilisi" },
//            new Student { Name = "Saba",   Age = 23, Grade = 99, City = "Kutaisi" },
//            new Student { Name = "Lizi",   Age = 18, Grade = 83, City = "Rustavi" },
//            new Student { Name = "Elene",  Age = 20, Grade = 87, City = "Rustavi" },
//            new Student { Name = "Irakli", Age = 24, Grade = 94, City = "Tbilisi" }
//        };

//var sortByAgeDesc = students.OrderByDescending(s => s.Age);
//Console.WriteLine("by age (<):");
//foreach (var s in sortByAgeDesc)
//    Console.WriteLine($"{s.Name} - {s.Age}");
//Console.WriteLine();

//var groupedByCity = students.GroupBy(s => s.City);
//Console.WriteLine("by city:");
//foreach (var group in groupedByCity)
//{
//    Console.WriteLine($"City: {group.Key}");
//    foreach (var s in group)
//        Console.WriteLine($"   {s.Name} ({s.Grade})");
//}
//Console.WriteLine();


//var distinctGrades = students.Select(s => s.Grade).Distinct();
//Console.WriteLine("Grades:");
//foreach (var g in distinctGrades)
//    Console.WriteLine(g);
//Console.WriteLine();


//bool allAdults = students.All(s => s.Age >= 18);
//Console.WriteLine("all 18+?");
//Console.WriteLine(allAdults ? "Yes" : "No");
//Console.WriteLine();


//var top3 = students
//            .OrderByDescending(s => s.Grade)
//            .Take(3);

//Console.WriteLine("Top 3:");
//foreach (var s in top3)
//    Console.WriteLine($"{s.Name} - {s.Grade}");
    

