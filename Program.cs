using System.Text;

namespace GN50_C_Advanced03;

// Shape required by the instructor's recording: one repository per assignment, each answer
// inside a #region Question N block with the exercise text from the sheet above it.
// Collections used: List<T>, SortedDictionary<TKey,TValue>, Dictionary<TKey,TValue>,
// HashSet<T>, Queue<T>, Stack<T>.
internal class Program
{
    static void Main(string[] args)
    {
        #region Question 1
        // Exercise 1: Student Grade Manager
        // Create a program that manages student grades using one of the collections.
        // 1. Create a collection with these grades: 85, 92, 78, 95, 88, 70, 100, 65
        // 2. Print the collection, Count, first and last grade
        // 3. Sort the grades ascending, then print
        // 4. Get the first grade above 90
        // 5. Get all grades below 75 (failing grades)
        // 6. Remove all failing grades (below 75)
        // 7. Check if any grade equals 100
        // 8. Create a List<string> where each grade becomes "Grade: X"
        {
            // 1. A List<int> keeps the order, allows duplicates, and gives Sort/RemoveAll.
            var grades = new List<int> { 85, 92, 78, 95, 88, 70, 100, 65 };

            // 2. Print the collection, Count, first and last grade.
            Console.WriteLine($"Grades: {string.Join(", ", grades)}");
            Console.WriteLine($"Count: {grades.Count}");
            Console.WriteLine($"First: {grades[0]}, Last: {grades[^1]}");

            // 3. Sort ascending in place, then print.
            grades.Sort();
            Console.WriteLine($"Sorted ascending: {string.Join(", ", grades)}");

            // 4. First grade above 90 (Find stops at the first match).
            int firstAbove90 = grades.Find(g => g > 90);
            Console.WriteLine($"First grade above 90: {firstAbove90}");

            // 5. All grades below 75 (failing grades).
            List<int> failing = grades.Where(g => g < 75).ToList();
            Console.WriteLine($"Failing grades (below 75): {string.Join(", ", failing)}");

            // 6. Remove every failing grade from the list itself.
            int removed = grades.RemoveAll(g => g < 75);
            Console.WriteLine($"Removed {removed} failing grade(s). Remaining: {string.Join(", ", grades)}");

            // 7. Does any remaining grade equal 100?
            Console.WriteLine($"Any grade equals 100: {grades.Any(g => g == 100)}");

            // 8. Project every grade into a label.
            List<string> labels = grades.Select(g => $"Grade: {g}").ToList();
            Console.WriteLine($"Labels: {string.Join(" | ", labels)}");
            Console.WriteLine();
        }
        #endregion
    }
}
