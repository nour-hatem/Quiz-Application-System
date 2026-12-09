namespace QuizApplication.UI

open System.Drawing
open System.Windows.Forms
open QuizApplication

type ResultsForm(result: QuizResult, confidenceReport: ConfidenceReport) as this =
    inherit Form()

    let summary = Results.createSummary result
    let titleLabel = new Label()
    let statusLabel = new Label()
    let scoreLabel = new Label()
    let percentageLabel = new Label()
    let correctLabel = new Label()
    let incorrectLabel = new Label()
    let unansweredLabel = new Label()
    let confidenceHeading = new Label()
    let confidenceText = new TextBox()
    let closeButton = new Button()

    let formatCategoryStats (categoryStats: CategoryConfidenceStats) =
        let categoryName = categoryStats.Category |> Option.defaultValue "Uncategorized"
        let stats = categoryStats.Stats
        sprintf
            "%s: high confidence %d correct / %d incorrect; medium %d / %d; low %d / %d"
            categoryName
            stats.HighConfidenceCorrectCount
            stats.HighConfidenceIncorrectCount
            stats.MediumConfidenceCorrectCount
            stats.MediumConfidenceIncorrectCount
            stats.LowConfidenceCorrectCount
            stats.LowConfidenceIncorrectCount

    do
        this.Text <- "Quiz Results"
        this.ClientSize <- Size(720, 650)
        this.MinimumSize <- Size(720, 650)
        this.StartPosition <- FormStartPosition.CenterParent
        this.FormBorderStyle <- FormBorderStyle.FixedDialog
        this.MaximizeBox <- false
        this.MinimizeBox <- false
        this.BackColor <- Color.White
        this.Font <- new Font("Segoe UI", 10.0f)

        titleLabel.Text <- "Quiz completed!"
        titleLabel.Font <- new Font("Segoe UI", 19.0f, FontStyle.Bold)
        titleLabel.ForeColor <- Color.FromArgb(30, 64, 175)
        titleLabel.Bounds <- Rectangle(30, 20, 650, 42)

        statusLabel.Text <- summary.StatusText
        statusLabel.Font <- new Font("Segoe UI", 11.0f, FontStyle.Italic)
        statusLabel.ForeColor <-
            if summary.Percentage >= 60.0 then Color.FromArgb(22, 163, 74)
            else Color.FromArgb(220, 38, 38)
        statusLabel.Bounds <- Rectangle(30, 65, 650, 28)

        scoreLabel.Text <- summary.ScoreText
        scoreLabel.Font <- new Font("Segoe UI", 14.0f, FontStyle.Bold)
        scoreLabel.Bounds <- Rectangle(50, 112, 600, 32)

        percentageLabel.Text <- summary.PercentageText
        percentageLabel.Font <- new Font("Segoe UI", 12.0f, FontStyle.Bold)
        percentageLabel.ForeColor <- Color.FromArgb(37, 99, 235)
        percentageLabel.Bounds <- Rectangle(50, 148, 600, 28)

        correctLabel.Text <- summary.CorrectText
        correctLabel.ForeColor <- Color.FromArgb(22, 163, 74)
        correctLabel.Bounds <- Rectangle(50, 190, 600, 25)

        incorrectLabel.Text <- summary.IncorrectText
        incorrectLabel.ForeColor <- Color.FromArgb(220, 38, 38)
        incorrectLabel.Bounds <- Rectangle(50, 220, 600, 25)

        unansweredLabel.Text <- summary.UnansweredText
        unansweredLabel.ForeColor <- Color.FromArgb(107, 114, 128)
        unansweredLabel.Bounds <- Rectangle(50, 250, 600, 25)

        confidenceHeading.Text <- "Confidence insights"
        confidenceHeading.Font <- new Font("Segoe UI", 13.0f, FontStyle.Bold)
        confidenceHeading.ForeColor <- Color.FromArgb(30, 64, 175)
        confidenceHeading.Bounds <- Rectangle(30, 290, 650, 30)

        let overall = confidenceReport.Overall
        let overallText =
            sprintf
                "Overall — High: %d correct, %d incorrect | Medium: %d correct, %d incorrect | Low: %d correct, %d incorrect"
                overall.HighConfidenceCorrectCount
                overall.HighConfidenceIncorrectCount
                overall.MediumConfidenceCorrectCount
                overall.MediumConfidenceIncorrectCount
                overall.LowConfidenceCorrectCount
                overall.LowConfidenceIncorrectCount

        let categoryText =
            confidenceReport.ByCategory
            |> List.map formatCategoryStats
            |> String.concat "\r\n"

        confidenceText.Text <-
            overallText
            + "\r\n\r\nHigh-confidence incorrect answers may point to misconceptions. Low-confidence correct answers may have been guesses.\r\n\r\nBy category:\r\n"
            + categoryText
        confidenceText.Multiline <- true
        confidenceText.ReadOnly <- true
        confidenceText.ScrollBars <- ScrollBars.Vertical
        confidenceText.WordWrap <- true
        confidenceText.BackColor <- Color.FromArgb(249, 250, 251)
        confidenceText.Bounds <- Rectangle(30, 325, 650, 245)

        closeButton.Text <- "Close"
        closeButton.Bounds <- Rectangle(270, 590, 170, 42)
        closeButton.BackColor <- Color.FromArgb(30, 64, 175)
        closeButton.ForeColor <- Color.White
        closeButton.FlatStyle <- FlatStyle.Flat
        closeButton.Click.Add(fun _ -> this.Close())

        this.Controls.AddRange([|
            titleLabel :> Control
            statusLabel :> Control
            scoreLabel :> Control
            percentageLabel :> Control
            correctLabel :> Control
            incorrectLabel :> Control
            unansweredLabel :> Control
            confidenceHeading :> Control
            confidenceText :> Control
            closeButton :> Control
        |])
