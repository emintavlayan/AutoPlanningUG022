(**
    Entry Point: Main
    Purpose:
        - Top-level execution logic for the UG022 auto planning script.
    Why:
        - Orchestrates data flow across modules in a readable and linear way.
*)

namespace VMS.TPS

open System.Windows.Forms
open VMS.TPS.Common.Model.API
open VMS.TPS.PlanBuilder
open VMS.TPS.Common.Model.Types
open VMS.TPS.Helpers
open VMS.TPS.UserInputDialog

[<assembly : ESAPIScript(IsWriteable = true)>]
do ()

[<System.Runtime.CompilerServices.CompilerGeneratedAttribute>]
type Script() =
    member __.Execute(context : ScriptContext) =

        // UI
        let accelerator =
            showAcceleratorSelectionDialog ()

        match accelerator with
        | None ->
            MessageBox.Show("No accelerator selected.")
            |> ignore
        | Some selectedAccelerator ->

            // Course ID check
            let courseId =
                context.Course.Id

            match tryGetCourseNumber courseId with
            | None ->
                MessageBox.Show($"Invalid Course ID: {courseId}")
                |> ignore
            | Some courseNumber ->

                // Abort if plans already exist
                if
                    context.Course.PlanSetups
                    |> Seq.exists (fun _ -> true)
                then
                    MessageBox.Show($"Plans already exist in course {courseId}")
                    |> ignore
                else

                    // Configure accelerator/collimator
                    let appName, collAngle =
                        match selectedAccelerator with
                        | "App04" -> "Accelerator04", 90.0
                        | "App08" -> "Accelerator08", 90.0
                        | _ -> "Accelerator07", 270.0

                    let setup = {
                        AcceleratorId = appName
                        CollimatorAngle = collAngle
                        Iso = VVector(0.0, 0.0, 0.0)
                    }

                    context.Patient.BeginModifications()

                    let phantom =
                        createPhantomStructureSet context.Patient

                    let planH, planV =
                        addPlansWithBeams context phantom setup

                    configureReferencePoints context courseNumber planH planV
