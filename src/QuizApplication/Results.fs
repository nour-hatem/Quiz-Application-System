namespace QuizApplication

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

type ConfidenceStats =
    {
        HighConfidenceCorrectCount: int
        HighConfidenceIncorrectCount: int
        MediumConfidenceCorrectCount: int
        MediumConfidenceIncorrectCount: int
        LowConfidenceCorrectCount: int
        LowConfidenceIncorrectCount: int
    }

type CategoryConfidenceStats =
    {
        Category: string option
        Stats: ConfidenceStats
    }

type ConfidenceReport =
    {
        Overall: ConfidenceStats
        ByCategory: CategoryConfidenceStats list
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

    let private emptyConfidenceStats =
        { HighConfidenceCorrectCount = 0
          HighConfidenceIncorrectCount = 0
          MediumConfidenceCorrectCount = 0
          MediumConfidenceIncorrectCount = 0
          LowConfidenceCorrectCount = 0
          LowConfidenceIncorrectCount = 0 }

    let private addConfidenceResult confidence isCorrect stats =
        match confidence, isCorrect with
        | High, true -> { stats with HighConfidenceCorrectCount = stats.HighConfidenceCorrectCount + 1 }
        | High, false -> { stats with HighConfidenceIncorrectCount = stats.HighConfidenceIncorrectCount + 1 }
        | Medium, true -> { stats with MediumConfidenceCorrectCount = stats.MediumConfidenceCorrectCount + 1 }
        | Medium, false -> { stats with MediumConfidenceIncorrectCount = stats.MediumConfidenceIncorrectCount + 1 }
        | Low, true -> { stats with LowConfidenceCorrectCount = stats.LowConfidenceCorrectCount + 1 }
        | Low, false -> { stats with LowConfidenceIncorrectCount = stats.LowConfidenceIncorrectCount + 1 }

    let analyzeConfidence (state: QuizState) : ConfidenceReport =
        let initialByCategory: Map<string option, ConfidenceStats> = Map.empty

        let overall, byCategory =
            state.Questions
            |> List.fold
                (fun (overallStats, categoryStats) question ->
                    match Map.tryFind question.Id state.Answers with
                    | None -> overallStats, categoryStats
                    | Some submission ->
                        let correct = Scoring.isCorrect question submission.Answer
                        let updatedOverall = addConfidenceResult submission.Confidence correct overallStats
                        let categoryCurrent =
                            categoryStats
                            |> Map.tryFind question.Category
                            |> Option.defaultValue emptyConfidenceStats
                        let categoryUpdated = addConfidenceResult submission.Confidence correct categoryCurrent
                        updatedOverall, Map.add question.Category categoryUpdated categoryStats)
                (emptyConfidenceStats, initialByCategory)

        let byCategoryList =
            byCategory
            |> Map.toList
            |> List.map (fun (category, stats) ->
                { Category = category
                  Stats = stats })

        { Overall = overall
          ByCategory = byCategoryList }
