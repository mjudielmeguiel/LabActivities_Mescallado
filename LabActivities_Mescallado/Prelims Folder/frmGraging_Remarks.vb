Public Class frmGraging_Remarks
    Private Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click
        lblfgrade.Text = (Val(txtpre.Text) + Val(txtmid.Text) + Val(txtpref.Text) + Val(txtfinals.Text)) / 4

        'condition

        If Val(lblfgrade.Text) >= 75 Then
            lblremarks.Text = "PASSED!!!"
            lblremarks.ForeColor = Color.Green

        Else
            lblremarks.Text = "FAILED!!"
            lblremarks.ForeColor = Color.Red
        End If
    End Sub
End Class