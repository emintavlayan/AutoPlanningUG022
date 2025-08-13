(**
    Module: UserInputDialog
    Purpose:
        - Shows a WinForms-based UI dialog to let user select an accelerator.
    Why:
        - Keeps user input UI logic modular.
    Notes:
        - Uses `Helper.getSelectedRadio` to extract selected item.
*)

module VMS.TPS.UserInputDialog

open System.Windows.Forms
open System.Drawing
open VMS.TPS.Helpers

let showAcceleratorSelectionDialog () : string option =
    use dialog =
        new Form(Text = "UG022")

    dialog.ClientSize <- Size(400, 400)

    let panel =
        new FlowLayoutPanel(
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            Padding = Padding(5),
            AutoScroll = true
        )

    let label =
        new Label(
            Text = "Choose an accelerator:",
            AutoSize = true,
            Margin = Padding(5, 0, 5, 5),
            Font = new Font(FontFamily.GenericSansSerif, 12.0f, FontStyle.Bold)
        )

    panel.Controls.Add(label)

    let options = [ "App04"; "App07"; "App08" ]

    let radios =
        options
        |> List.map (fun option ->
            let r =
                new RadioButton(
                    Text = option,
                    Font = new Font(FontFamily.GenericSansSerif, 12.0f)
                )

            if option = "App07" then
                r.Checked <- true

            panel.Controls.Add(r)
            r)

    let ok =
        new Button(
            Text = "OK",
            Font = new Font(FontFamily.GenericSansSerif, 12.0f, FontStyle.Bold)
        )

    ok.Click.Add(fun _ -> dialog.Close())
    panel.Controls.Add(ok)

    dialog.Controls.Add(panel)
    dialog.ShowDialog() |> ignore

    getSelectedRadio panel.Controls
