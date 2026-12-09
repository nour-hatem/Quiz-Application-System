namespace QuizApplication.UI

open System.Drawing
open System.Windows.Forms
open QuizApplication

type MainForm() as this =
    inherit Form()

    let titleLabel = new Label()
    let welcomePanel = new Panel()
    let welcomeText = new Label()
    let startButton = new Button()
    let quizPanel = new Panel()
    let progressLabel = new Label()
    let categoryLabel = new Label()
    let questionLabel = new Label()
    let answerGroup = new GroupBox()
    let confidenceGroup = new GroupBox()
    let previousButton = new Button()
    let nextButton = new Button()
    let finishButton = new Button()
    let confidenceButtons =
        [ Low, new RadioButton(Text = "Low", AutoSize = true)
          Medium, new RadioButton(Text = "Medium", AutoSize = true)
          High, new RadioButton(Text = "High", AutoSize = true) ]

    let mutable quizState = QuizEngine.createQuiz []
    let mutable answerButtons: (int * RadioButton) list = []
    let mutable writtenInput: TextBox option = None

    let selectedConfidence () =
        confidenceButtons
        |> List.tryPick (fun (level, button) -> if button.Checked then Some level else None)

    let selectedAnswer (question: Question) =
        match question.Kind with
        | MultipleChoice _ ->
            answerButtons
            |> List.tryPick (fun (optionId, button) -> if button.Checked then Some(SelectedOption optionId) else None)
        | Written _ ->
            writtenInput
            |> Option.bind (fun input -> if input.Text.Length > 0 then Some(WrittenText input.Text) else None)

    let saveCurrentAnswer () =
        match QuizEngine.getCurrentQuestion quizState with
        | None -> true
        | Some question ->
            match selectedAnswer question with
            | None ->
                quizState <- AnswerManager.removeAnswer question.Id quizState
                true
            | Some answer ->
                match selectedConfidence () with
                | None ->
                    MessageBox.Show(
                        this,
                        "Choose how confident you are before continuing.",
                        "Confidence required",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    )
                    |> ignore
                    false
                | Some confidence ->
                    quizState <- AnswerManager.saveAnswer question.Id answer confidence quizState
                    true

    let renderQuestion () =
        match QuizEngine.getCurrentQuestion quizState with
        | None -> ()
        | Some question ->
            progressLabel.Text <- sprintf "Question %d of %d" (quizState.CurrentIndex + 1) quizState.Questions.Length
            categoryLabel.Text <- question.Category |> Option.defaultValue "General"
            questionLabel.Text <- question.Text
            answerGroup.Controls.Clear()
            answerButtons <- []
            writtenInput <- None
            confidenceButtons |> List.iter (fun (_, button) -> button.Checked <- false)

            match question.Kind with
            | MultipleChoice(options, _) ->
                let saved = AnswerManager.getAnswer question.Id quizState
                let savedOption =
                    saved
                    |> Option.bind (fun submission ->
                        match submission.Answer with
                        | SelectedOption optionId -> Some optionId
                        | WrittenText _ -> None)

                answerButtons <-
                    options
                    |> List.mapi (fun index option ->
                        let button = new RadioButton()
                        button.Text <- option.Text
                        button.AutoSize <- true
                        button.Location <- Point(12, 28 + (index * 34))
                        button.Checked <- (savedOption = Some option.Id)
                        answerGroup.Controls.Add(button)
                        option.Id, button)
            | Written _ ->
                let input = new TextBox()
                input.Multiline <- true
                input.ScrollBars <- ScrollBars.Vertical
                input.Font <- new Font("Segoe UI", 11.0f)
                input.Bounds <- Rectangle(14, 28, 790, 92)
                input.Text <-
                    AnswerManager.getAnswer question.Id quizState
                    |> Option.bind (fun submission ->
                        match submission.Answer with
                        | WrittenText value -> Some value
                        | SelectedOption _ -> None)
                    |> Option.defaultValue ""
                answerGroup.Controls.Add(input)
                writtenInput <- Some input

            AnswerManager.getAnswer question.Id quizState
            |> Option.iter (fun submission ->
                confidenceButtons
                |> List.iter (fun (level, button) -> button.Checked <- (level = submission.Confidence)))

            previousButton.Enabled <- quizState.CurrentIndex > 0
            nextButton.Enabled <- quizState.CurrentIndex < quizState.Questions.Length - 1

    let beginQuiz () =
        quizState <- QuizEngine.createQuiz (QuestionBank.getAllQuestions ())
        welcomePanel.Visible <- false
        quizPanel.Visible <- true
        renderQuestion ()

    let showResults () =
        if saveCurrentAnswer () then
            let unanswered = AnswerManager.getUnansweredQuestions quizState
            if unanswered.Length > 0 then
                let choice =
                    MessageBox.Show(
                        this,
                        sprintf "You have %d unanswered question(s). Finish the quiz anyway?" unanswered.Length,
                        "Finish quiz",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question
                    )
                if choice = DialogResult.No then ()
                else
                    let result = Scoring.calculateResult quizState
                    let report = Results.analyzeConfidence quizState
                    use resultsForm = new ResultsForm(result, report)
                    resultsForm.ShowDialog(this) |> ignore
            else
                let result = Scoring.calculateResult quizState
                let report = Results.analyzeConfidence quizState
                use resultsForm = new ResultsForm(result, report)
                resultsForm.ShowDialog(this) |> ignore

    do
        this.Text <- "F# Quiz Application"
        this.StartPosition <- FormStartPosition.CenterScreen
        this.ClientSize <- Size(900, 690)
        this.MinimumSize <- Size(820, 650)
        this.Font <- new Font("Segoe UI", 10.0f)
        this.BackColor <- Color.White

        titleLabel.Text <- "F# Quiz Application"
        titleLabel.Font <- new Font("Segoe UI", 22.0f, FontStyle.Bold)
        titleLabel.ForeColor <- Color.FromArgb(30, 64, 175)
        titleLabel.AutoSize <- true
        titleLabel.Location <- Point(30, 22)

        welcomePanel.Bounds <- Rectangle(30, 100, 820, 500)
        welcomeText.Text <- "Answer multiple-choice and written questions. Save your progress as you move between questions, and rate your confidence in each answer."
        welcomeText.Bounds <- Rectangle(20, 30, 760, 90)
        welcomeText.Font <- new Font("Segoe UI", 13.0f)
        startButton.Text <- "Start quiz"
        startButton.Bounds <- Rectangle(20, 145, 170, 48)
        startButton.BackColor <- Color.FromArgb(30, 64, 175)
        startButton.ForeColor <- Color.White
        startButton.FlatStyle <- FlatStyle.Flat
        startButton.Click.Add(fun _ -> beginQuiz ())
        welcomePanel.Controls.AddRange([| welcomeText :> Control; startButton :> Control |])

        quizPanel.Bounds <- Rectangle(30, 90, 830, 560)
        quizPanel.Visible <- false
        progressLabel.Bounds <- Rectangle(0, 0, 220, 28)
        progressLabel.Font <- new Font("Segoe UI", 11.0f, FontStyle.Bold)
        progressLabel.ForeColor <- Color.FromArgb(55, 65, 81)
        categoryLabel.Bounds <- Rectangle(620, 0, 200, 28)
        categoryLabel.TextAlign <- ContentAlignment.MiddleRight
        categoryLabel.ForeColor <- Color.FromArgb(107, 114, 128)
        questionLabel.Bounds <- Rectangle(0, 38, 820, 70)
        questionLabel.Font <- new Font("Segoe UI", 14.0f, FontStyle.Bold)
        questionLabel.AutoEllipsis <- true

        answerGroup.Text <- "Your answer"
        answerGroup.Bounds <- Rectangle(0, 120, 820, 180)
        confidenceGroup.Text <- "How confident are you? (required when answering)"
        confidenceGroup.Bounds <- Rectangle(0, 315, 820, 82)
        confidenceButtons
        |> List.iteri (fun index (_, button) ->
            button.Location <- Point(18 + (index * 150), 34)
            confidenceGroup.Controls.Add(button))

        previousButton.Text <- "Previous"
        previousButton.Bounds <- Rectangle(0, 425, 125, 42)
        previousButton.Click.Add(fun _ ->
            if saveCurrentAnswer () then
                quizState <- QuizEngine.previousQuestion quizState
                renderQuestion ())

        nextButton.Text <- "Next"
        nextButton.Bounds <- Rectangle(140, 425, 125, 42)
        nextButton.Click.Add(fun _ ->
            if saveCurrentAnswer () then
                quizState <- QuizEngine.nextQuestion quizState
                renderQuestion ())

        finishButton.Text <- "Finish quiz"
        finishButton.Bounds <- Rectangle(665, 425, 155, 42)
        finishButton.BackColor <- Color.FromArgb(22, 163, 74)
        finishButton.ForeColor <- Color.White
        finishButton.FlatStyle <- FlatStyle.Flat
        finishButton.Click.Add(fun _ -> showResults ())

        quizPanel.Controls.AddRange([|
            progressLabel :> Control
            categoryLabel :> Control
            questionLabel :> Control
            answerGroup :> Control
            confidenceGroup :> Control
            previousButton :> Control
            nextButton :> Control
            finishButton :> Control
        |])
        this.Controls.AddRange([| titleLabel :> Control; welcomePanel :> Control; quizPanel :> Control |])
