(**
    Module: PlanBuilder
    Purpose:
        - Encapsulates logic for phantom structure creation and static beam setup.
    Why:
        - Keeps `Main.fs` clean and focused on orchestration,
        - Avoids repetition and isolates plan creation behavior for reuse and testing.
    Notes:
        - Only `acceleratorId` is passed in from the caller.
        - Everything else is derived from the `ScriptContext`.
*)

module VMS.TPS.PlanBuilder

open System.Windows.Forms
open VMS.TPS.Common.Model.API
open VMS.TPS.Common.Model.Types

type BeamSetupParams = {
    AcceleratorId : string
    CollimatorAngle : float
    Iso : VVector
}

/// Creates phantom image and structure set
let createPhantomStructureSet (patient : Patient) =
    patient.AddEmptyPhantom(
        "ug022",
        PatientOrientation.HeadFirstSupine,
        100,
        100,
        100.0,
        100.0,
        100,
        1.0
    )

/// Adds 2 plans for Right(H) and Left(V) (in danish :)) with static beams
let addPlansWithBeams
    (context : ScriptContext)
    (structureSet : StructureSet)
    (setup : BeamSetupParams)
    : ExternalPlanSetup * ExternalPlanSetup
    =

    let planH =
        context.Course.AddExternalPlanSetup(structureSet)

    planH.Id <- "UG022 0-10 H"

    let planV =
        context.Course.AddExternalPlanSetup(structureSet)

    planV.Id <- "UG022 0-10 V"

    let beamParams =
        ExternalBeamMachineParameters(
            setup.AcceleratorId,
            "9E",
            1000,
            "STATIC",
            null
        )

    let fieldSize =
        VRect(10.0, 10.0, 10.0, 10.0)

    let beamH =
        planH.AddStaticBeam(
            beamParams,
            fieldSize,
            setup.CollimatorAngle,
            330.0,
            0.0,
            setup.Iso
        )

    let beamV =
        planV.AddStaticBeam(
            beamParams,
            fieldSize,
            setup.CollimatorAngle,
            30.0,
            0.0,
            setup.Iso
        )

    beamH.Id <- "1 H"
    beamH.Name <- "1 H"
    beamV.Id <- "2 V"
    beamV.Name <- "2 V"

    let patientId =
        context.Patient.Id

    beamH.SetupNote <- patientId
    beamV.SetupNote <- patientId

    (planH, planV)

/// Sets prescription and creates unique reference points for both plans
let configureReferencePoints
    (context : ScriptContext)
    (courseNumber : int)
    (planH : ExternalPlanSetup)
    (planV : ExternalPlanSetup)
    : unit
    =

    let dose =
        DoseValue(10.0, "Gy")

    planH.SetPrescription(1, dose, 1.0)
    planV.SetPrescription(1, dose, 1.0)

    let refHId =
        sprintf "%d UG022 H" courseNumber

    let refVId =
        sprintf "%d UG022 V" courseNumber

    let exists =
        context.Patient.ReferencePoints
        |> Seq.exists (fun r -> r.Id = refHId || r.Id = refVId)

    if exists then
        MessageBox.Show("Reference Points already present!")
        |> ignore
    else
        let refH =
            planH.PrimaryReferencePoint

        refH.Id <- refHId
        refH.TotalDoseLimit <- dose
        refH.DailyDoseLimit <- dose
        refH.SessionDoseLimit <- dose

        let refV =
            planV.PrimaryReferencePoint

        refV.Id <- refVId
        refV.TotalDoseLimit <- dose
        refV.DailyDoseLimit <- dose
        refV.SessionDoseLimit <- dose
