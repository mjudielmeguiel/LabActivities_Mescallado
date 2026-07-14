Imports System.Data

Public Class frmRegistration
    ' Shared DataTable to store student records
    Public Shared studentTable As New DataTable()
    Private columnsInitialized As Boolean = False

    Private Sub frmRegistration_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Initialize columns ONLY if they haven't been added yet
        If studentTable.Columns.Count = 0 Then
            studentTable.Columns.Add("Student ID")
            studentTable.Columns.Add("Last Name")
            studentTable.Columns.Add("First Name")
            studentTable.Columns.Add("Middle Name")
            studentTable.Columns.Add("Course")
            studentTable.Columns.Add("Year Level")
            studentTable.Columns.Add("Age")
            studentTable.Columns.Add("Gender")
            studentTable.Columns.Add("Address")
            studentTable.Columns.Add("Contact Number")
        End If

        ' --- ADD ITEMS TO COMBOBOXES & SET TO NO SELECTION ---
        ' Course options
        cboCourse.Items.AddRange({
                "BS Information Technology",
                "BS Computer Science",
                "BS Business Administration",
                "BS Accountancy",
                "BS Education",
                "BS Criminology"
            })
        cboCourse.SelectedIndex = -1

        ' Year Level options
        cboYearLevel.Items.AddRange({
                "1st Year",
                "2nd Year",
                "3rd Year",
                "4th Year",
                "5th Year"
            })
        cboYearLevel.SelectedIndex = -1

        ' --- PLACEHOLDER TEXTS ---
        txtStudentID.Text = "Enter Student ID"
        txtStudentID.ForeColor = Color.Gray

        txtlast.Text = "Enter Last Name"
        txtlast.ForeColor = Color.Gray

        txtfirst.Text = "Enter First Name"
        txtfirst.ForeColor = Color.Gray

        txtmid.Text = "Enter Middle Name"
        txtmid.ForeColor = Color.Gray

        txtage.Text = "Enter Age"
        txtage.ForeColor = Color.Gray

        rchaddress.Text = "Enter Complete Address"
        rchaddress.ForeColor = Color.Gray

        txtContactNumber.Text = "Enter Contact Number"
        txtContactNumber.ForeColor = Color.Gray
    End Sub

    ' --- REMOVE PLACEHOLDER WHEN CLICKED ---
    Private Sub txtStudentID_Enter(sender As Object, e As EventArgs) Handles txtStudentID.Enter
        If txtStudentID.Text = "Enter Student ID" Then
            txtStudentID.Text = ""
            txtStudentID.ForeColor = Color.Black
        End If
    End Sub

    Private Sub txtlast_Enter(sender As Object, e As EventArgs) Handles txtlast.Enter
        If txtlast.Text = "Enter Last Name" Then
            txtlast.Text = ""
            txtlast.ForeColor = Color.Black
        End If
    End Sub

    Private Sub txtfirst_Enter(sender As Object, e As EventArgs) Handles txtfirst.Enter
        If txtfirst.Text = "Enter First Name" Then
            txtfirst.Text = ""
            txtfirst.ForeColor = Color.Black
        End If
    End Sub

    Private Sub txtmid_Enter(sender As Object, e As EventArgs) Handles txtmid.Enter
        If txtmid.Text = "Enter Middle Name" Then
            txtmid.Text = ""
            txtmid.ForeColor = Color.Black
        End If
    End Sub

    Private Sub txtage_Enter(sender As Object, e As EventArgs) Handles txtage.Enter
        If txtage.Text = "Enter Age" Then
            txtage.Text = ""
            txtage.ForeColor = Color.Black
        End If
    End Sub

    Private Sub rchaddress_Enter(sender As Object, e As EventArgs) Handles rchaddress.Enter
        If rchaddress.Text = "Enter Complete Address" Then
            rchaddress.Text = ""
            rchaddress.ForeColor = Color.Black
        End If
    End Sub

    Private Sub txtContactNumber_Enter(sender As Object, e As EventArgs) Handles txtContactNumber.Enter
        If txtContactNumber.Text = "Enter Contact Number" Then
            txtContactNumber.Text = ""
            txtContactNumber.ForeColor = Color.Black
        End If
    End Sub

    ' --- RESTORE PLACEHOLDER IF LEFT EMPTY ---
    Private Sub txtStudentID_Leave(sender As Object, e As EventArgs) Handles txtStudentID.Leave
        If String.IsNullOrWhiteSpace(txtStudentID.Text) Then
            txtStudentID.Text = "Enter Student ID"
            txtStudentID.ForeColor = Color.Gray
        End If
    End Sub

    Private Sub txtlast_Leave(sender As Object, e As EventArgs) Handles txtlast.Leave
        If String.IsNullOrWhiteSpace(txtlast.Text) Then
            txtlast.Text = "Enter Last Name"
            txtlast.ForeColor = Color.Gray
        End If
    End Sub

    Private Sub txtfirst_Leave(sender As Object, e As EventArgs) Handles txtfirst.Leave
        If String.IsNullOrWhiteSpace(txtfirst.Text) Then
            txtfirst.Text = "Enter First Name"
            txtfirst.ForeColor = Color.Gray
        End If
    End Sub

    Private Sub txtmid_Leave(sender As Object, e As EventArgs) Handles txtmid.Leave
        If String.IsNullOrWhiteSpace(txtmid.Text) Then
            txtmid.Text = "Enter Middle Name"
            txtmid.ForeColor = Color.Gray
        End If
    End Sub

    Private Sub txtage_Leave(sender As Object, e As EventArgs) Handles txtage.Leave
        If String.IsNullOrWhiteSpace(txtage.Text) Then
            txtage.Text = "Enter Age"
            txtage.ForeColor = Color.Gray
        End If
    End Sub

    Private Sub rchaddress_Leave(sender As Object, e As EventArgs) Handles rchaddress.Leave
        If String.IsNullOrWhiteSpace(rchaddress.Text) Then
            rchaddress.Text = "Enter Complete Address"
            rchaddress.ForeColor = Color.Gray
        End If
    End Sub

    Private Sub txtContactNumber_Leave(sender As Object, e As EventArgs) Handles txtContactNumber.Leave
        If String.IsNullOrWhiteSpace(txtContactNumber.Text) Then
            txtContactNumber.Text = "Enter Contact Number"
            txtContactNumber.ForeColor = Color.Gray
        End If
    End Sub

    Private Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click
        ' --- VALIDATION ---
        ' Required fields check (ignore placeholder text)
        If txtStudentID.Text = "Enter Student ID" OrElse String.IsNullOrWhiteSpace(txtStudentID.Text) Then
            MessageBox.Show("Please enter Student ID.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            txtStudentID.Focus()
            Return
        End If

        If txtlast.Text = "Enter Last Name" OrElse String.IsNullOrWhiteSpace(txtlast.Text) Then
            MessageBox.Show("Please enter Last Name.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            txtlast.Focus()
            Return
        End If

        If txtfirst.Text = "Enter First Name" OrElse String.IsNullOrWhiteSpace(txtfirst.Text) Then
            MessageBox.Show("Please enter First Name.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            txtfirst.Focus()
            Return
        End If

        ' Check if Course is selected
        If cboCourse.SelectedIndex = -1 Then
            MessageBox.Show("Please select Course.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            cboCourse.Focus()
            Return
        End If

        ' Check if Year Level is selected
        If cboYearLevel.SelectedIndex = -1 Then
            MessageBox.Show("Please select Year Level.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            cboYearLevel.Focus()
            Return
        End If

        If txtage.Text = "Enter Age" OrElse String.IsNullOrWhiteSpace(txtage.Text) Then
            MessageBox.Show("Please enter Age.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            txtage.Focus()
            Return
        End If

        ' Age must be numeric
        If Not IsNumeric(txtage.Text) Then
            MessageBox.Show("Age must be numeric.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            txtage.Clear()
            txtage.Focus()
            Return
        End If

        If txtContactNumber.Text = "Enter Contact Number" OrElse String.IsNullOrWhiteSpace(txtContactNumber.Text) Then
            MessageBox.Show("Please enter Contact Number.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            txtContactNumber.Focus()
            Return
        End If

        ' Contact Number must be numeric
        If Not IsNumeric(txtContactNumber.Text) Then
            MessageBox.Show("Contact Number must contain numbers only.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            txtContactNumber.Clear()
            txtContactNumber.Focus()
            Return
        End If

        ' --- GENDER VALIDATION (RADIOBUTTON VERSION) ---
        If Not rdoMale.Checked AndAlso Not rdofemale.Checked Then
            MessageBox.Show("Please select Gender.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        ' --- GET GENDER VALUE ---
        Dim selectedGender As String = ""
        If rdoMale.Checked Then
            selectedGender = "Male"
        ElseIf rdofemale.Checked Then
            selectedGender = "Female"
        End If

        ' --- ADD RECORD TO DATATABLE ---
        Dim newRow As DataRow = studentTable.NewRow()
        newRow("Student ID") = txtStudentID.Text.Trim()
        newRow("Last Name") = txtlast.Text.Trim()
        newRow("First Name") = txtfirst.Text.Trim()
        newRow("Middle Name") = txtmid.Text.Trim()
        newRow("Course") = cboCourse.Text.Trim()
        newRow("Year Level") = cboYearLevel.Text.Trim()
        newRow("Age") = txtage.Text.Trim()
        newRow("Gender") = selectedGender
        newRow("Address") = rchaddress.Text.Trim()
        newRow("Contact Number") = txtContactNumber.Text.Trim()

        studentTable.Rows.Add(newRow)

        Call ClearFields()
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnclear.Click
        Call ClearFields()
    End Sub

    Private Sub ClearFields()
        ' Reset to placeholder texts
        txtStudentID.Text = "Enter Student ID"
        txtStudentID.ForeColor = Color.Gray

        txtlast.Text = "Enter Last Name"
        txtlast.ForeColor = Color.Gray

        txtfirst.Text = "Enter First Name"
        txtfirst.ForeColor = Color.Gray

        txtmid.Text = "Enter Middle Name"
        txtmid.ForeColor = Color.Gray

        cboCourse.SelectedIndex = -1
        cboYearLevel.SelectedIndex = -1

        txtage.Text = "Enter Age"
        txtage.ForeColor = Color.Gray

        rchaddress.Text = "Enter Complete Address"
        rchaddress.ForeColor = Color.Gray

        txtContactNumber.Text = "Enter Contact Number"
        txtContactNumber.ForeColor = Color.Gray

        ' Reset radio buttons
        rdoMale.Checked = False
        rdofemale.Checked = False

        txtStudentID.Focus()
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        If MessageBox.Show("Are you sure you want to exit?", "Confirm Exit", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            Me.Close()
        End If
    End Sub
End Class