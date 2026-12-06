namespace QuizApplication

module QuizEngine =

    /// Create a new quiz state from a list of questions.
    let createQuiz (questions: Question list) : QuizState =
        { Questions = questions
          CurrentIndex = 0
          Answers = Map.empty }

    /// Get the current question. Returns None for an empty quiz.
    let getCurrentQuestion (state: QuizState) : Question option =
        List.tryItem state.CurrentIndex state.Questions

    /// Move to the next question. Stops at the last question (no wrap-around).
    let nextQuestion (state: QuizState) : QuizState =
        let lastIndex = List.length state.Questions - 1

        if state.CurrentIndex < lastIndex then
            { state with CurrentIndex = state.CurrentIndex + 1 }
        else
            state

    /// Move to the previous question. Stops at the first question (no wrap-around).
    let previousQuestion (state: QuizState) : QuizState =
        if state.CurrentIndex > 0 then
            { state with CurrentIndex = state.CurrentIndex - 1 }
        else
            state