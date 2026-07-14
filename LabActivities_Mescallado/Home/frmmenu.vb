Public Class frmmenu
    Private Sub RegistrationToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles RegistrationToolStripMenuItem.Click
        Dim Reg As New frmRegistration
        Reg.Show()
    End Sub

    Private Sub AgeEvaluatorToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles AgeEvaluatorToolStripMenuItem.Click
        Dim Age As New frmage
        Age.Show()
    End Sub

    Private Sub GradingCalculToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles GradingCalculToolStripMenuItem.Click
        Dim Grades As New frmGraging_Remarks
        Grades.Show()
    End Sub

    Private Sub OrderFormToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles OrderFormToolStripMenuItem.Click
        Dim order As New frmOrderForm
        order.Show()
    End Sub

    Private Sub ListViewControlToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ListViewControlToolStripMenuItem.Click
        FormDisplayPanel.Controls.Clear()
        Dim Display As New frmDisplay
        Display.TopLevel = False
        Display.FormBorderStyle = FormBorderStyle.None
        Display.Dock = DockStyle.Fill
        FormDisplayPanel.Controls.Add(Display)
        Display.Show()
    End Sub

    Private Sub EXITToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles EXITToolStripMenuItem.Click
        If MessageBox.Show("Are you sure you want to exit the application?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            Application.Exit()
        End If
    End Sub

    Private Sub MIDTERMSToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles MIDTERMSToolStripMenuItem.Click
        MsgBox("See you in the next semester!", MsgBoxStyle.Information, "Midterm")
    End Sub

    Private Sub PREFINALSToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles PREFINALSToolStripMenuItem.Click
        MsgBox("See you in the next semester!", MsgBoxStyle.Information, "Prefinals")
    End Sub

    Private Sub FINALSToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles FINALSToolStripMenuItem.Click
        MsgBox("See you in the next semester!", MsgBoxStyle.Information, "Finals")
    End Sub

    Private Sub Datetime_Tick(sender As Object, e As EventArgs) Handles Datetime.Tick
        ststimer.Text = "Date and Time : " & Now.ToString("MMMM dd, yyyy hh:mm:ss tt")
    End Sub
End Class