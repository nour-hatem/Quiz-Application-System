namespace QuizApplication

module AnswerManager =

    // Save or update an answer and its confidence for a specific question.
    let saveAnswer (questionId: int) (answer: UserAnswer) (confidence: ConfidenceLevel) (state: QuizState) : QuizState =
        let submission =
            { Answer = answer
              Confidence = confidence }

        { state with Answers = Map.add questionId submission state.Answers }

    // Get the answer and confidence for a specific question.
    let getAnswer (questionId: int) (state: QuizState) : AnswerSubmission option =
        Map.tryFind questionId state.Answers

    // Remove a saved answer when the user clears the current response.
    let removeAnswer (questionId: int) (state: QuizState) : QuizState =
        { state with Answers = Map.remove questionId state.Answers }

    // Get all questions that have not been answered.
    let getUnansweredQuestions (state: QuizState) : Question list =
        state.Questions
        |> List.filter (fun question -> not (Map.containsKey question.Id state.Answers))
