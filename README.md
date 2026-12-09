# Quiz Application (F#)

A PL-3 team project: a Windows Forms quiz application with 24 multiple-choice and written questions, saved answers, question navigation, scoring, and confidence-aware results.

## Requirements

- .NET 10 SDK
- Windows (the app uses Windows Forms)

## Build and run

Run these commands from the repository folder on Windows:

```powershell
dotnet test .\QuizApplication.sln
dotnet run --project .\src\QuizApplication\QuizApplication.fsproj
```

The quiz lets you save answers while navigating, requires a confidence rating for each answered question, and summarizes scores and confidence patterns by category. Unanswered questions are counted separately.

## Team workflow

The shared model contract is recorded in `docs/TEAM_CONTRACT.md`. All modules should follow it. Each member should use a feature branch and open a pull request to `main`.

F# source files must be listed in dependency order in the `.fsproj` file. Shared types come first; modules that use them come later; `Program.fs` stays last.

The current UI and automated test suite are integrated into `main`.
