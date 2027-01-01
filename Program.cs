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
        #region Question 2
        // Exercise 2: Leaderboard
        // Create a leaderboard that automatically sorts players by score.
        // 1. Add: 500="Ahmed", 200="Sara", 800="Ali", 350="Mona"
        // 2. Print all entries (they should be sorted by score automatically)
        // 3. Access the first key and first value
        // 4. Check if score 500 exists
        // 5. Safely get the player with score 999
        // 6. Remove the player with score 200 and print the updated list
        {
            // SortedDictionary keeps the keys ordered on every insert, so no manual sort.
            var leaderboard = new SortedDictionary<int, string>();
            leaderboard.Add(500, "Ahmed");
            leaderboard.Add(200, "Sara");
            leaderboard.Add(800, "Ali");
            leaderboard.Add(350, "Mona");

            // 2. Print all entries in score order.
            Console.WriteLine("Leaderboard (sorted by score):");
            foreach (KeyValuePair<int, string> entry in leaderboard)
            {
                Console.WriteLine($"  {entry.Key} = {entry.Value}");
            }

            // 3. First key and first value (the lowest score, because the keys are sorted).
            Console.WriteLine($"First key: {leaderboard.Keys.First()}, first value: {leaderboard.Values.First()}");

            // 4. Does score 500 exist?
            Console.WriteLine($"Score 500 exists: {leaderboard.ContainsKey(500)}");

            // 5. Safely get a score that does not exist: TryGetValue never throws.
            if (leaderboard.TryGetValue(999, out string? player999))
            {
                Console.WriteLine($"Score 999 belongs to: {player999}");
            }
            else
            {
                Console.WriteLine("Score 999 belongs to: nobody (TryGetValue returned false)");
            }

            // 6. Remove score 200 and print the updated list.
            bool removed = leaderboard.Remove(200);
            Console.WriteLine($"Removed score 200: {removed}");
            Console.WriteLine("Leaderboard after removal:");
            foreach (KeyValuePair<int, string> entry in leaderboard)
            {
                Console.WriteLine($"  {entry.Key} = {entry.Value}");
            }
            Console.WriteLine();
        }
        #endregion
        #region Question 3
        // Exercise 3: Phone Book
        // Build a phone book application.
        // 1. Create a collection with 4 contacts (name -> phone number)
        // 2. Add a new contact using [] syntax (add or update)
        // 3. Try adding a duplicate using .Add() - catch the exception and print the error
        // 4. Try adding a duplicate using .TryAdd() - print whether it succeeded
        // 5. Search for a contact that doesn't exist
        // 6. Get a contact with a fallback of "Not Found"
        // 7. Print all Keys on one line, then all Values on another line
        {
            // 1. Dictionary: unique keys, O(1) lookup by name.
            var phoneBook = new Dictionary<string, string>
            {
                ["Ahmed"] = "01000000001",
                ["Sara"] = "01000000002",
                ["Ali"] = "01000000003",
                ["Mona"] = "01000000004"
            };

            // 2. [] syntax adds when the key is new, and updates when it already exists.
            phoneBook["Youssef"] = "01000000005";
            Console.WriteLine($"Added Youssef with []: {phoneBook["Youssef"]}");
            phoneBook["Ahmed"] = "01111111111";
            Console.WriteLine($"Updated Ahmed with []: {phoneBook["Ahmed"]}");

            // 3. .Add() throws when the key already exists.
            try
            {
                phoneBook.Add("Sara", "01099999999");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Add duplicate with .Add() threw: {ex.Message}");
            }

            // 4. .TryAdd() reports failure instead of throwing.
            bool added = phoneBook.TryAdd("Sara", "01099999999");
            Console.WriteLine($"TryAdd duplicate with .TryAdd() succeeded: {added}");

            // 5. Search for a contact that does not exist.
            string missing = "Nour";
            Console.WriteLine($"Search for \"{missing}\" with ContainsKey: {phoneBook.ContainsKey(missing)}");
            Console.WriteLine($"Search for \"{missing}\" with TryGetValue: {phoneBook.TryGetValue(missing, out string? found)} -> {found ?? "null"}");

            // 6. Get a contact with a fallback value.
            Console.WriteLine($"GetValueOrDefault(\"{missing}\") = {phoneBook.GetValueOrDefault(missing, "Not Found")}");

            // 7. All keys on one line, then all values on another line.
            Console.WriteLine($"Keys: {string.Join(", ", phoneBook.Keys)}");
            Console.WriteLine($"Values: {string.Join(", ", phoneBook.Values)}");
            Console.WriteLine();
        }
        #endregion
        #region Question 4
        // Exercise 4: Unique Email Validator
        // Use a collection to manage unique email addresses.
        // 1. Create a HashSet<string> with a case-insensitive comparer
        // 2. Add: "ahmed@test.com", "AHMED@test.com", "sara@test.com", "Sara@Test.Com"
        // 3. Print Count - how many are actually stored? Explain why.
        // 4. Create two sets: Set A = {1,2,3,4,5} and Set B = {4,5,6,7,8}
        // 5. Print the result of: UnionWith, IntersectWith, ExceptWith
        // 6. Use IsSubsetOf to check if {1,2} is a subset of Set A
        {
            // 1. The comparer decides what "duplicate" means: here case does not count.
            var emails = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            // 2. Add the four addresses.
            emails.Add("ahmed@test.com");
            emails.Add("AHMED@test.com");
            emails.Add("sara@test.com");
            emails.Add("Sara@Test.Com");

            // 3. Count is 2: "AHMED@test.com" is the same string as "ahmed@test.com" to
            //    OrdinalIgnoreCase, and "Sara@Test.Com" is the same as "sara@test.com".
            //    The second Add of each pair returned false and stored nothing.
            Console.WriteLine($"Stored emails count: {emails.Count}");
            Console.WriteLine($"Stored emails: {string.Join(", ", emails)}");

            // 4. Two sets of numbers.
            var setA = new HashSet<int> { 1, 2, 3, 4, 5 };
            var setB = new HashSet<int> { 4, 5, 6, 7, 8 };

            // 5. Each set operation changes the set it is called on, so work on copies.
            var union = new HashSet<int>(setA);
            union.UnionWith(setB);
            Console.WriteLine($"UnionWith    A | B = {{ {string.Join(", ", union.OrderBy(n => n))} }}");

            var intersection = new HashSet<int>(setA);
            intersection.IntersectWith(setB);
            Console.WriteLine($"IntersectWith A & B = {{ {string.Join(", ", intersection.OrderBy(n => n))} }}");

            var difference = new HashSet<int>(setA);
            difference.ExceptWith(setB);
            Console.WriteLine($"ExceptWith   A - B = {{ {string.Join(", ", difference.OrderBy(n => n))} }}");

            // 6. Is {1,2} inside Set A?
            var smallSet = new HashSet<int> { 1, 2 };
            Console.WriteLine($"{{ 1, 2 }} is a subset of Set A: {smallSet.IsSubsetOf(setA)}");
            Console.WriteLine();
        }
        #endregion
        #region Question 5
        // Exercise 5: Print Queue Simulator
        // Create a Queue<string> and enqueue 5 documents:
        // "Report.pdf", "Invoice.pdf", "Letter.docx", "Resume.pdf", "Photo.jpg"
        // 1. Print the queue contents and Count
        // 2. Use Peek to see which document will print next (without removing)
        // 3. Process the queue: Dequeue each document and print "Printing: [name]"
        // 4. Try TryDequeue on the now-empty queue - what happens?
        {
            // Queue<T> is FIFO: the first document in is the first one printed.
            var printQueue = new Queue<string>();
            printQueue.Enqueue("Report.pdf");
            printQueue.Enqueue("Invoice.pdf");
            printQueue.Enqueue("Letter.docx");
            printQueue.Enqueue("Resume.pdf");
            printQueue.Enqueue("Photo.jpg");

            // 1. Contents and count.
            Console.WriteLine($"Queue: {string.Join(", ", printQueue)}");
            Console.WriteLine($"Count: {printQueue.Count}");

            // 2. Peek looks at the front without removing it.
            Console.WriteLine($"Next to print (Peek): {printQueue.Peek()}");
            Console.WriteLine($"Count after Peek: {printQueue.Count}");

            // 3. Process the whole queue in order.
            while (printQueue.Count > 0)
            {
                Console.WriteLine($"Printing: {printQueue.Dequeue()}");
            }

            // 4. TryDequeue on an empty queue returns false and gives null instead of throwing.
            bool dequeued = printQueue.TryDequeue(out string? document);
            Console.WriteLine($"TryDequeue on the empty queue: {dequeued}, document = {document ?? "null"}");
            Console.WriteLine($"Count after TryDequeue: {printQueue.Count}");
            Console.WriteLine();
        }
        #endregion
        #region Question 6
        // Exercise 6: Browser History (Undo)
        // Create a Stack<string> for browser history
        // 1. Push 5 URLs: "google.com", "github.com", "stackoverflow.com",
        //    "youtube.com", "claude.ai"
        // 2. Use Peek to see the current page (top of stack)
        // 3. Press "back" 3 times using Pop - print each page you leave
        // 4. Print the current page after going back
        // 5. Try TryPop on an empty stack - what happens?
        {
            // Stack<T> is LIFO: the last page pushed is the current page.
            var history = new Stack<string>();
            history.Push("google.com");
            history.Push("github.com");
            history.Push("stackoverflow.com");
            history.Push("youtube.com");
            history.Push("claude.ai");

            // 2. The top of the stack is the page on screen.
            Console.WriteLine($"Current page (Peek): {history.Peek()}");
            Console.WriteLine($"Pages in history: {history.Count}");

            // 3. Go back three times.
            for (int i = 1; i <= 3; i++)
            {
                Console.WriteLine($"Back {i}: left {history.Pop()}");
            }

            // 4. The page we landed on.
            Console.WriteLine($"Current page after going back: {history.Peek()}");

            // 5. TryPop on an empty stack: drain it first, then try one more.
            while (history.Count > 0)
            {
                history.Pop();
            }

            bool popped = history.TryPop(out string? page);
            Console.WriteLine($"TryPop on the empty stack: {popped}, page = {page ?? "null"}");
            Console.WriteLine();
        }
        #endregion
    }
}
