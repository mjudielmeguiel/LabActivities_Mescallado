Imports System.Data

Public Class frmDisplay
    Private Sub frmDisplay_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Bind data and format grid
        dgvStudents.DataSource = frmRegistration.studentTable
        dgvStudents.AutoResizeColumns()
        dgvStudents.ReadOnly = True
        dgvStudents.SelectionMode = DataGridViewSelectionMode.FullRowSelect

        ' Clear labels when form opens
        ClearLabels()
    End Sub

    Private Sub dgvStudents_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvStudents.CellClick
        ' Make sure we click a valid row, not the header
        If e.RowIndex >= 0 Then
            Try
                Dim selectedRow As DataGridViewRow = dgvStudents.Rows(e.RowIndex)

                ' Assign values to labels (fixed names to match your ClearLabels)
                lblid.Text = selectedRow.Cells("Student ID").Value.ToString()
                lbllast.Text = selectedRow.Cells("Last Name").Value.ToString()
                lblfirst.Text = selectedRow.Cells("First Name").Value.ToString()
                lblmiddle.Text = selectedRow.Cells("Middle Name").Value.ToString()
                lblcourse.Text = selectedRow.Cells("Course").Value.ToString()
                lblyear.Text = selectedRow.Cells("Year Level").Value.ToString()
                lblage.Text = selectedRow.Cells("Age").Value.ToString()
                lbGender.Text = selectedRow.Cells("Gender").Value.ToString()
                lbladdress.Text = selectedRow.Cells("Address").Value.ToString()
                lblcontact.Text = selectedRow.Cells("Contact Number").Value.ToString()

            Catch ex As Exception
                MessageBox.Show("Error loading data: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If dgvStudents.SelectedRows.Count > 0 Then
            Dim confirm = MessageBox.Show("Are you sure you want to delete this record?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
            If confirm = DialogResult.Yes Then
                dgvStudents.Rows.RemoveAt(dgvStudents.SelectedRows(0).Index)
                MessageBox.Show("Record deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                ClearLabels() ' Clear labels after deletion
            End If
        Else
            MessageBox.Show("Please select a record first!", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    Private Sub ClearLabels()
        ' Reset all labels to empty
        lblid.Text = ""
        lbllast.Text = ""
        lblfirst.Text = ""
        lblmiddle.Text = ""
        lblcourse.Text = ""
        lblyear.Text = ""
        lblage.Text = ""
        lbGender.Text = ""
        lbladdress.Text = ""
        lblcontact.Text = ""
    End Sub
    Private Sub btnExit_Click(sender As Object, e As EventArgs)
        frmmenu.FormDisplayPanel.Controls.Clear()
        Me.Close()
    End Sub
End Class