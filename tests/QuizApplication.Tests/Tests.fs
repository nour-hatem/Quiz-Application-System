module Tests

open Xunit
open QuizApplication

let private sampleMcqQuestion =
    {
        Id = 1
        Text = "Which keyword binds a value in F#?"
        Kind =
            MultipleChoice(
                [
                    { Id = 1; Text = "let" }
                    { Id = 2; Text = "var" }
                ],
                1
            )
        Points = 2
        Category = Some "F# Basics"
    }

let private sampleWrittenQuestion =
    {
        Id = 2
        Text = "What does immutability mean?"
        Kind = Written "Cannot be changed"
        Points = 3
        Category = Some "Functional Programming"
    }

let private sampleUncategorizedQuestion =
    {
        Id = 3
        Text = "Which language is this?"
        Kind =
            MultipleChoice(
                [
                    { Id = 1; Text = "F#" }
                    { Id = 2; Text = "C#" }
                ],
                1
            )
        Points = 1
        Category = None
    }

let private sampleQuestions =
    [ sampleMcqQuestion; sampleWrittenQuestion; sampleUncategorizedQuestion ]

// --- 1. Empty Quiz & Navigation Boundaries ---

[<Fact>]
let ``Empty quiz returns None for current question and stays safe on navigation`` () =
    let state = QuizEngine.createQuiz []

    Assert.Equal(None, QuizEngine.getCurrentQuestion state)
    Assert.Equal(0, (QuizEngine.nextQuestion state).CurrentIndex)
    Assert.Equal(0, (QuizEngine.previousQuestion state).CurrentIndex)
    Assert.Equal(None, state |> QuizEngine.nextQuestion |> QuizEngine.getCurrentQuestion)

[<Fact>]
let ``Navigation stops at first and last question without wrapping`` () =
    let initial = QuizEngine.createQuiz sampleQuestions

    // Previous at index 0 should stay at 0
    let stayedAtStart = QuizEngine.previousQuestion initial
    Assert.Equal(0, stayedAtStart.CurrentIndex)
    Assert.Equal(Some sampleMcqQuestion, QuizEngine.getCurrentQuestion stayedAtStart)

    // Move to last question (index 2)
    let atEnd =
        initial
        |> QuizEngine.nextQuestion
        |> QuizEngine.nextQuestion

    Assert.Equal(2, atEnd.CurrentIndex)
    Assert.Equal(Some sampleUncategorizedQuestion, QuizEngine.getCurrentQuestion atEnd)

    // Next at last question should stay at index 2 (no wrap-around)
    let stayedAtEnd = QuizEngine.nextQuestion atEnd
    Assert.Equal(2, stayedAtEnd.CurrentIndex)

// --- 2. Answer Manager (Save, Update, Unanswered) ---

[<Fact>]
let ``Saving an answer stores it and updating overwrites the old answer`` () =
    let state = QuizEngine.createQuiz sampleQuestions

    let afterFirstSave =
        AnswerManager.saveAnswer 1 (SelectedOption 2) Low state

    Assert.Equal(
        Some { Answer = SelectedOption 2; Confidence = Low },
        AnswerManager.getAnswer 1 afterFirstSave
    )

    let afterUpdate =
        AnswerManager.saveAnswer 1 (SelectedOption 1) High afterFirstSave

    Assert.Equal(
        Some { Answer = SelectedOption 1; Confidence = High },
        AnswerManager.getAnswer 1 afterUpdate
    )

[<Fact>]
let ``getUnansweredQuestions returns only questions without saved answers`` () =
    let state =
        QuizEngine.createQuiz sampleQuestions
        |> AnswerManager.saveAnswer 1 (SelectedOption 1) High

    let unanswered = AnswerManager.getUnansweredQuestions state
    let unansweredIds = unanswered |> List.map (fun q -> q.Id)

    Assert.Equal<int list>([ 2; 3 ], unansweredIds)

[<Fact>]
let ``Removing a saved answer makes its question unanswered`` () =
    let state =
        QuizEngine.createQuiz sampleQuestions
        |> AnswerManager.saveAnswer 1 (SelectedOption 1) High
        |> AnswerManager.removeAnswer 1

    Assert.Equal(None, AnswerManager.getAnswer 1 state)
    Assert.Contains(sampleMcqQuestion, AnswerManager.getUnansweredQuestions state)

// --- 3. Scoring (MCQ by ID, Written exact match, Unanswered) ---

[<Fact>]
let ``MCQ is evaluated strictly by option ID`` () =
    Assert.True(Scoring.isCorrect sampleMcqQuestion (SelectedOption 1))
    Assert.False(Scoring.isCorrect sampleMcqQuestion (SelectedOption 2))
    Assert.False(Scoring.isCorrect sampleMcqQuestion (WrittenText "let"))

[<Fact>]
let ``Written answer requires exact match including case and whitespace`` () =
    Assert.True(Scoring.isCorrect sampleWrittenQuestion (WrittenText "Cannot be changed"))
    Assert.False(Scoring.isCorrect sampleWrittenQuestion (WrittenText "cannot be changed"))
    Assert.False(Scoring.isCorrect sampleWrittenQuestion (WrittenText " Cannot be changed "))
    Assert.False(Scoring.isCorrect sampleWrittenQuestion (SelectedOption 1))

[<Fact>]
let ``calculateResult counts earned points, correct, incorrect, and unanswered`` () =
    let state =
        QuizEngine.createQuiz sampleQuestions
        |> AnswerManager.saveAnswer 1 (SelectedOption 1) High          // Correct (+2 pts)
        |> AnswerManager.saveAnswer 2 (WrittenText "wrong answer") Low // Incorrect (0 pts)
        // Question 3 left unanswered (1 pt)

    let result = Scoring.calculateResult state

    Assert.Equal(2, result.EarnedPoints)
    Assert.Equal(6, result.TotalPoints)
    Assert.Equal(1, result.CorrectCount)
    Assert.Equal(1, result.IncorrectCount)
    Assert.Equal(1, result.UnansweredCount)

// --- 4. Category Filtering (including uncategorized question) ---

[<Fact>]
let ``getQuestionsByCategory filters by category case-insensitively and excludes None`` () =
    let allQuestions = QuestionBank.getAllQuestions ()
    let hasUncategorized = allQuestions |> List.exists (fun q -> q.Category.IsNone)
    Assert.True(hasUncategorized)

    let basics = QuestionBank.getQuestionsByCategory "f# basics"
    Assert.NotEmpty(basics)
    Assert.All(basics, fun q -> Assert.Equal(Some "F# Basics", q.Category))
    Assert.DoesNotContain(basics, fun q -> q.Id = 4) // Question 4 has Category = None

    let nonExistent = QuestionBank.getQuestionsByCategory "NonExistentCategory"
    Assert.Empty(nonExistent)
// --- 5. Extra Coverage: QuestionBank, Empty Scoring & Results ---

[<Fact>]
let ``getQuestionById returns Some for existing ID and None for missing ID`` () =
    let found = QuestionBank.getQuestionById 1
    let missing = QuestionBank.getQuestionById 9999

    Assert.True(found.IsSome)
    Assert.Equal(1, found.Value.Id)
    Assert.Equal(None, missing)

[<Fact>]
let ``calculateResult on an empty quiz returns all zeros`` () =
    let state = QuizEngine.createQuiz []
    let result = Scoring.calculateResult state

    Assert.Equal(0, result.EarnedPoints)
    Assert.Equal(0, result.TotalPoints)
    Assert.Equal(0, result.CorrectCount)
    Assert.Equal(0, result.IncorrectCount)
    Assert.Equal(0, result.UnansweredCount)

[<Fact>]
let ``Results.calculatePercentage handles zero total points and normal scores`` () =
    let emptyResult =
        { EarnedPoints = 0; TotalPoints = 0; CorrectCount = 0; IncorrectCount = 0; UnansweredCount = 0 }
    let halfResult =
        { EarnedPoints = 3; TotalPoints = 6; CorrectCount = 1; IncorrectCount = 1; UnansweredCount = 0 }

    Assert.Equal(0.0, Results.calculatePercentage emptyResult)
    Assert.Equal(50.0, Results.calculatePercentage halfResult)

[<Fact>]
let ``Results.getStatusMessage returns expected message for each threshold`` () =
    Assert.Equal("Excellent! Outstanding performance.", Results.getStatusMessage 85.0)
    Assert.Equal("Very Good! Keep up the great work.", Results.getStatusMessage 75.0)
    Assert.Equal("Passed! Good effort.", Results.getStatusMessage 60.0)
    Assert.Equal("Needs Improvement. Try again!", Results.getStatusMessage 59.9)

[<Fact>]
let ``Results.analyzeConfidence tracks overall and per-category confidence stats`` () =
    let state =
        QuizEngine.createQuiz sampleQuestions
        |> AnswerManager.saveAnswer 1 (SelectedOption 1) High          // Correct, F# Basics
        |> AnswerManager.saveAnswer 2 (WrittenText "wrong") Low        // Incorrect, Functional Programming
        // Question 3 left unanswered

    let report = Results.analyzeConfidence state

    Assert.Equal(1, report.Overall.HighConfidenceCorrectCount)
    Assert.Equal(1, report.Overall.LowConfidenceIncorrectCount)
    Assert.Equal(0, report.Overall.MediumConfidenceCorrectCount)
    Assert.Equal(2, report.ByCategory.Length)

    let basics = report.ByCategory |> List.find (fun item -> item.Category = Some "F# Basics")
    Assert.Equal(1, basics.Stats.HighConfidenceCorrectCount)

[<Fact>]
let ``Changing confidence does not change the quiz score`` () =
    let initial = QuizEngine.createQuiz sampleQuestions
    let lowConfidence = initial |> AnswerManager.saveAnswer 1 (SelectedOption 1) Low
    let highConfidence = initial |> AnswerManager.saveAnswer 1 (SelectedOption 1) High

    Assert.Equal(Scoring.calculateResult lowConfidence, Scoring.calculateResult highConfidence)
