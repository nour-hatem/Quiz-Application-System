namespace QuizApplication

open System

type ResultSummary =
    {
        ScoreText: string
        Percentage: float
        PercentageText: string
        CorrectText: string
        IncorrectText: string
        UnansweredText: string
        StatusText: string
    }

module Results =

    let calculatePercentage (result: QuizResult) : float =
        if result.TotalPoints <= 0 then
            0.0
        else
            (float result.EarnedPoints / float result.TotalPoints) * 100.0

    let getStatusMessage (percentage: float) : string =
        if percentage >= 85.0 then "Excellent! Outstanding performance."
        elif percentage >= 75.0 then "Very Good! Keep up the great work."
        elif percentage >= 60.0 then "Passed! Good effort."
        else "Needs Improvement. Try again!"

    let createSummary (result: QuizResult) : ResultSummary =
        let pct = calculatePercentage result
        {
            ScoreText = sprintf "Score: %d / %d" result.EarnedPoints result.TotalPoints
            Percentage = pct
            PercentageText = sprintf "Percentage: %.1f%%" pct
            CorrectText = sprintf "Correct Answers: %d" result.CorrectCount
            IncorrectText = sprintf "Incorrect Answers: %d" result.IncorrectCount
            UnansweredText = sprintf "Unanswered Questions: %d" result.UnansweredCount
            StatusText = getStatusMessage pct
        }