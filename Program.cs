using System.Linq;
namespace _10._2_LINQ_Assign

{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<string> cities = new List<string>();
            cities.AddRange(new string[] { "Rome", "London", "Nairobi", "California", "Zurich", "New Delhi", "Amsterdam", "Abu Dhabi", "Paris" });
        }

        
        

        public static int[] findPostiveNum(int[] nums)
        {
            return nums.Where(n => n > 0).ToArray();
        }

        public static object SalaryAgeCheck(List<employee> employees)
        {
            return employees.Where(n => n.salary > 5000 && n.age < 30).ToList();
        }

        public static string CityString(string[]cities)
        {
            Console.WriteLine(" Enter starting Character for string");
            char startingChar = Console.ReadLine()[0];
            Console.WriteLine("Enter ending Character for string");
            char endingChar = Console.ReadLine()[0];

            return string.Join(",", cities.Where(c=> c.StartsWith(startingChar) && c.EndsWith(endingChar)));
        }

        public static int numGreaterThan80(int[] nums)
        {
            List<int> numList = nums.ToList();
            return numList.Count(n => n > 80);
        }
    }
}
