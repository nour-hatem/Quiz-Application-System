namespace QuizApplication.UI

open System
open System.Drawing
open System.Windows.Forms
open QuizApplication

type ResultsForm(result: QuizResult) as this =
    inherit Form()

    let summary = Results.createSummary result

    let titleLabel = new Label()
    let statusLabel = new Label()
    let scoreLabel = new Label()
    let percentageLabel = new Label()
    let correctLabel = new Label()
    let incorrectLabel = new Label()
    let unansweredLabel = new Label()
    let closeButton = new Button()

    do
        // Form settings
        this.Text <- "Quiz Results"
        this.Size <- Size(420, 380)
        this.StartPosition <- FormStartPosition.CenterScreen
        this.FormBorderStyle <- FormBorderStyle.FixedDialog
        this.MaximizeBox <- false
        this.MinimizeBox <- false
        this.BackColor <- Color.White

        // Title Label
        titleLabel.Text <- "Quiz Completed!"
        titleLabel.Font <- new Font("Segoe UI", 16.0f, FontStyle.Bold)
        titleLabel.ForeColor <- Color.FromArgb(30, 64, 175)
        titleLabel.AutoSize <- false
        titleLabel.TextAlign <- ContentAlignment.MiddleCenter
        titleLabel.Bounds <- Rectangle(20, 20, 365, 35)

        // Status Label
        statusLabel.Text <- summary.StatusText
        statusLabel.Font <- new Font("Segoe UI", 10.5f, FontStyle.Italic)
        statusLabel.ForeColor <-
            if summary.Percentage >= 60.0 then Color.FromArgb(22, 163, 74)
            else Color.FromArgb(220, 38, 38)
        statusLabel.AutoSize <- false
        statusLabel.TextAlign <- ContentAlignment.MiddleCenter
        statusLabel.Bounds <- Rectangle(20, 60, 365, 25)

        // Score Label
        scoreLabel.Text <- summary.ScoreText
        scoreLabel.Font <- new Font("Segoe UI", 13.0f, FontStyle.Bold)
        scoreLabel.ForeColor <- Color.Black
        scoreLabel.Bounds <- Rectangle(50, 105, 320, 30)

        // Percentage Label
        percentageLabel.Text <- summary.PercentageText
        percentageLabel.Font <- new Font("Segoe UI", 12.0f, FontStyle.Bold)
        percentageLabel.ForeColor <- Color.FromArgb(37, 99, 235)
        percentageLabel.Bounds <- Rectangle(50, 140, 320, 28)

        // Correct Answers Label
        correctLabel.Text <- summary.CorrectText
        correctLabel.Font <- new Font("Segoe UI", 11.0f, FontStyle.Regular)
        correctLabel.ForeColor <- Color.FromArgb(22, 163, 74)
        correctLabel.Bounds <- Rectangle(50, 180, 320, 25)

        // Incorrect Answers Label
        incorrectLabel.Text <- summary.IncorrectText
        incorrectLabel.Font <- new Font("Segoe UI", 11.0f, FontStyle.Regular)
        incorrectLabel.ForeColor <- Color.FromArgb(220, 38, 38)
        incorrectLabel.Bounds <- Rectangle(50, 210, 320, 25)

        // Unanswered Questions Label
        unansweredLabel.Text <- summary.UnansweredText
        unansweredLabel.Font <- new Font("Segoe UI", 11.0f, FontStyle.Regular)
        unansweredLabel.ForeColor <- Color.FromArgb(107, 114, 128)
        unansweredLabel.Bounds <- Rectangle(50, 240, 320, 25)

        // Close Button
        closeButton.Text <- "Close"
        closeButton.Font <- new Font("Segoe UI", 10.5f, FontStyle.Bold)
        closeButton.BackColor <- Color.FromArgb(30, 64, 175)
        closeButton.ForeColor <- Color.White
        closeButton.FlatStyle <- FlatStyle.Flat
        closeButton.Bounds <- Rectangle(145, 285, 115, 38)
        closeButton.Click.Add(fun _ -> this.Close())

        // Add controls to form
        this.Controls.AddRange([|
            titleLabel :> Control
            statusLabel :> Control
            scoreLabel :> Control
            percentageLabel :> Control
            correctLabel :> Control
            incorrectLabel :> Control
            unansweredLabel :> Control
            closeButton :> Control
        |])