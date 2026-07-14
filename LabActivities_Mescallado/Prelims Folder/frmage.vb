Public Class frmage
    Private Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click

        If Val(txtage.Text) >= 18 Then
            MsgBox("You are Adult!", MsgBoxStyle.Information)
        Else
            MsgBox("You are Minor", MsgBoxStyle.Exclamation)
        End If
    End Sub

    Private Sub frmage_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class