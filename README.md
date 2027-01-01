# GN50-C#Advanced03

**The answers are on the `Assignment` branch.** `main` holds the project scaffolding only;
the pull request from `Assignment` into `Dev` is where the review happens.

Advanced C# Session 03 assignment: collections.

`Program.cs` holds every answer inside a `#region` block with the exercise's own text above it.
`main` carries the project scaffolding, `Dev` is the working base, and the answers are committed on
`Assignment`, one commit per question, with a pull request from `Assignment` into `Dev`.

| Region | Exercise | Collection used |
| --- | --- | --- |
| Question 1 | Student Grade Manager | `List<int>` |
| Question 2 | Leaderboard | `SortedDictionary<int, string>` |
| Question 3 | Phone Book | `Dictionary<string, string>` |
| Question 4 | Unique Email Validator | `HashSet<string>` and `HashSet<int>` |
| Question 5 | Print Queue Simulator | `Queue<string>` |
| Question 6 | Browser History (Undo) | `Stack<string>` |

Build and run:

```
dotnet run
```

The program prints the result of every step in the sheet, in order.
