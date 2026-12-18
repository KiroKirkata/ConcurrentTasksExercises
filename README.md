# ConcurrentTasksExercises

Async & Await – Running Tasks Together. 20 exercises in one .NET 8 console project.

Every exercise is in its own file, in its own namespace (`Exercise01` ... `Exercise20`) with its own `Main` method.

## How to run an exercise

**Visual Studio:** right-click the project → Properties → Application → General → Startup object → pick `ExerciseXX.Program`.

**Command line:** change `<StartupObject>` in `ConcurrentTasksExercises/ConcurrentTasksExercises.csproj` and run:

```
dotnet run --project ConcurrentTasksExercises
```

## Exercises

| # | Exercise | Topic |
|---|----------|-------|
| 1 | Two Coffees | Task.WhenAll |
| 2 | Make It Concurrent: Breakfast | Sequential → Task.WhenAll |
| 3 | Fix the Bug: Still Slow | Start first, await later |
| 4 | Dice for Three Players | Task&lt;int&gt;, int[] from WhenAll |
| 5 | Make It Concurrent: Weather in Three Cities | Sequential → Task.WhenAll |
| 6 | Make It Concurrent: Grading in a Loop | List&lt;Task&lt;int&gt;&gt;, WhenAll |
| 7 | Three Posts at Once | HttpClient, JSON, WhenAll |
| 8 | School Week Files | File.*Async, WhenAll |
| 9 | Fastest Pizza | Task.WhenAny |
| 10 | Fix the Bug: WhenAny Returns a Task | Compile error CS0029 |
| 11 | Timeout | WhenAny + Task.Delay |
| 12 | Download with a Timeout | HttpClient, WhenAny |
| 13 | Ticket Check | throw, try/catch + await |
| 14 | Fix the Bug: Lost Exception | Forgotten await in try |
| 15 | One Fails, the Others Finish | WhenAll + exception, IsFaulted |
| 16 | Which Posts Exist? | GetAsync, List&lt;Task&lt;…&gt;&gt;, status codes |
| 17 | Fix the Bug: await Inside lock | CS1996, SemaphoreSlim(1, 1) |
| 18 | Fitting Room | SemaphoreSlim(2) – limit |
| 19 | Fix the Bug: Forgotten Release | WaitAsync without Release |
| 20 | Safe Log File | File.AppendAllTextAsync, SemaphoreSlim(1, 1) |

Exercises 7, 12 and 16 need internet (https://jsonplaceholder.typicode.com).
