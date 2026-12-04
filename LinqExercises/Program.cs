namespace LinqExercises
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var roles = new List<Role>
            {
                new Role { RoleId = 1, RoleDescription = "Leader" },
                new Role { RoleId = 2, RoleDescription = "BA" },
                new Role { RoleId = 3, RoleDescription = "QA" },
                new Role { RoleId = 4, RoleDescription = "PM" },
                new Role { RoleId = 5, RoleDescription = "Architect" },
            };

            var people = new List<Person>
            {
                new Person { PersonId = 1, FirstName = "FirstName1", LastName = "LastName1", Age = 16, RoleId = 1},
                new Person { PersonId = 2, FirstName = "FirstName2", LastName = "LastName2", Age = 31, RoleId = 1},
                new Person { PersonId = 3, FirstName = "FirstName3", LastName = "LastName3", Age = 32, RoleId = 3},
                new Person { PersonId = 4, FirstName = "FirstName4", LastName = "LastName4", Age = 15, RoleId = 4},
                new Person { PersonId = 5, FirstName = "FirstName5", LastName = "LastName5", Age = 34, RoleId = 5},
            };

            //Get all the people with age > 18
            var result1 = people.Where(p => p.Age > 18).ToList();

            DisplayList(result1);

            //Get all the person`s name 
            var result2 = people.Select(p => $"{p.FirstName} {p.LastName}").ToList();

            foreach (var p in result2)
                Console.WriteLine(p);

            Console.WriteLine("- - - - - - - - - ");
            // Get all people with RoleId = 1
            var result3 = people.Where(p => p.RoleId == 1).ToList();

            DisplayList(result3);

            //Get the first two youngest people (take)
            var result4 = people.OrderBy(p => p.Age).Take(2).ToList();

            DisplayList(result4);

            //Get all but most two youngest people (skip)
            var result5 = people.OrderBy(p => p.Age).Skip(2).ToList();

            DisplayList(result5);

            //Get all people with their role 
            var result6 = people.Join(roles, p => p.RoleId, r => r.RoleId, (p, r)
                => new { p.FirstName, p.Age, r.RoleDescription }).ToList();

            foreach (var p in result6)
                Console.WriteLine(p);

            Console.WriteLine("- - - - - - - - - ");

        }

        static void DisplayList(List<Person> people)
        {
            foreach (var p in people)
                Console.WriteLine($"{p.PersonId} - {p.FirstName} {p.LastName}");

            Console.WriteLine("- - - - - - - - - ");
        }

    }
}
