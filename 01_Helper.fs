(**
    Module: Helpers
    Purpose:
        - Provides small, reusable utility functions across the codebase.
    Why:
        - Reduces code duplication.
        - Centralizes common logic (e.g., safe casting, regex checks, option utilities).
*)

module VMS.TPS.Helpers


open System.Text.RegularExpressions
open System.Windows.Forms

let tryGetCourseNumber (courseId : string) : int option =
    let pattern =
        @"^c(\d{1,2})$"

    let m =
        Regex.Match(courseId, pattern, RegexOptions.IgnoreCase)

    if m.Success then
        let g =
            m.Groups.[1].Value

        match System.Int32.TryParse(g) with
        | true, n -> Some n
        | _ -> None
    else
        None

let showMessageBox text =
    MessageBox.Show(text)
    |> ignore

let getSelectedRadio (controls : Control.ControlCollection) =
    controls
    |> Seq.cast<Control>
    |> Seq.choose (function
        | :? RadioButton as r when r.Checked -> Some r.Text
        | _ -> None)
    |> Seq.tryHead
