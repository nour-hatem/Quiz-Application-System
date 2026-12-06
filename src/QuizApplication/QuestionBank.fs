namespace QuizApplication

open System

module QuestionBank =
    let private multipleChoiceQuestion (id: int) (text: string) (category: string) (points: int) (correctOptionId: int) (optionTexts: string list) : Question =
        {
            Id = id
            Text = text
            Kind =
                MultipleChoice(
                    optionTexts |> List.mapi (fun index optionText -> { Id = index + 1; Text = optionText }),
                    correctOptionId
                )
            Points = points
            Category = Some category
        }

    let private writtenQuestion (id: int) (text: string) (category: string) (points: int) (expectedAnswer: string) : Question =
        {
            Id = id
            Text = text
            Kind = Written expectedAnswer
            Points = points
            Category = Some category
        }
    let private questions =
        [
            {
                Id = 1
                Text = "Which F# keyword declares an immutable binding by default?"
                Kind =
                    MultipleChoice(
                        [
                            { Id = 1; Text = "let" }
                            { Id = 2; Text = "mutable" }
                            { Id = 3; Text = "ref" }
                            { Id = 4; Text = "var" }
                        ],
                        1
                    )
                Points = 1
                Category = Some "F# Basics"
            }
            {
                Id = 2
                Text = "Which F# type represents a value that may be present or absent?"
                Kind =
                    MultipleChoice(
                        [
                            { Id = 1; Text = "Option" }
                            { Id = 2; Text = "Array" }
                            { Id = 3; Text = "Unit" }
                        ],
                        1
                    )
                Points = 1
                Category = Some "F# Basics"
            }
            {
                Id = 3
                Text = "What does immutability mean?"
                Kind = Written "A value cannot be changed after it is created."
                Points = 2
                Category = Some "Functional Programming"
            }
            {
                Id = 4
                Text = "Which language is used to build this quiz application?"
                Kind =
                    MultipleChoice(
                        [
                            { Id = 1; Text = "F#" }
                            { Id = 2; Text = "C#" }
                            { Id = 3; Text = "Java" }
                        ],
                        1
                    )
                Points = 1
                Category = None
            }
            multipleChoiceQuestion 5 "Which keyword allows a function to call itself in F#?" "F# Basics" 1 2 [ "let"; "let rec"; "do"; "type" ]
            multipleChoiceQuestion 6 "Which F# collection is immutable by default?" "Collections" 1 1 [ "list"; "ResizeArray"; "Dictionary"; "StringBuilder" ]
            writtenQuestion 7 "What does List.map do to a list?" "Collections" 2 "It transforms every element by applying a function."
            multipleChoiceQuestion 8 "What does List.filter return?" "Collections" 1 3 [ "Every element twice"; "The first element only"; "Elements that satisfy a predicate"; "A sorted list" ]
            multipleChoiceQuestion 9 "Which operator pipes a value into a function?" "Functional Programming" 1 2 [ "<-"; "|>"; "::"; "&&" ]
            multipleChoiceQuestion 10 "Which expression creates an anonymous function?" "Functions" 1 3 [ "let function"; "fun = x"; "fun x -> x + 1"; "rec x" ]
            writtenQuestion 11 "What does the None case of an option value represent?" "Types" 2 "It represents the absence of a value."
            multipleChoiceQuestion 12 "Which construct lets you handle different cases of a value?" "Pattern Matching" 1 2 [ "for ... do"; "match ... with"; "while ... do"; "try ... finally" ]
            multipleChoiceQuestion 13 "Which F# type groups values under named fields?" "Types" 1 3 [ "List"; "Tuple"; "Record"; "Option" ]
            writtenQuestion 14 "What is a discriminated union?" "Types" 2 "A type that can be one of several named cases."
            multipleChoiceQuestion 15 "What does List.fold use while processing a collection?" "Collections" 1 1 [ "An accumulator"; "A window"; "A database"; "A random seed" ]
            multipleChoiceQuestion 16 "Which function returns the first matching item as an option?" "Collections" 1 4 [ "List.map"; "List.length"; "List.filter"; "List.tryFind" ]
            multipleChoiceQuestion 17 "Which keyword marks a recursive function binding?" "Functions" 1 2 [ "mutable"; "rec"; "inline"; "abstract" ]
            writtenQuestion 18 "What kind of values does an F# Map store?" "Collections" 2 "Key-value pairs."
            multipleChoiceQuestion 19 "What does Some value mean for an option?" "Types" 1 2 [ "The value is missing"; "A value is present"; "The value is an error"; "The value is mutable" ]
            multipleChoiceQuestion 20 "What is the F# type notation for a list of integers?" "Types" 1 1 [ "int list"; "list<int>"; "int[] list"; "List(int)" ]
            multipleChoiceQuestion 21 "Which function returns the number of items in a list?" "Collections" 1 3 [ "List.head"; "List.rev"; "List.length"; "List.choose" ]
            multipleChoiceQuestion 22 "What does `let mutable count = 0` allow?" "F# Basics" 1 4 [ "It creates a constant string"; "It creates a list"; "It makes a function recursive"; "It allows the binding to be reassigned" ]
            writtenQuestion 23 "What is a pure function?" "Functional Programming" 2 "A function whose output depends only on its inputs and has no side effects."
            multipleChoiceQuestion 24 "Which function combines list items into one accumulated result?" "Collections" 1 2 [ "List.map"; "List.fold"; "List.filter"; "List.item" ]
        ]

    let getAllQuestions () = questions

    let getQuestionById questionId =
        questions
        |> List.tryFind (fun question -> question.Id = questionId)

    let getQuestionsByCategory category =
        questions
        |> List.filter (fun question ->
            question.Category
            |> Option.exists (fun questionCategory ->
                String.Equals(questionCategory, category, StringComparison.OrdinalIgnoreCase)))
