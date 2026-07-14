Public Class frmOrderForm
    Private Sub frmOrderForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cboItem.Items.AddRange({
            "LAPTOP",
            "ASUS X55C",
            "LENOVO THINKPAD EDGE E430",
            "REDMI NOTE 13 PRO 5G"
        })
        cboItem.SelectedIndex = -1

        cboDiscount.Items.AddRange({
            "Senior Citizen (20%)",
            "PWD (15%)",
            "Student (10%)",
            "No Discount"
        })
        cboDiscount.SelectedIndex = -1

        Call ClearAll()
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        If MsgBox("Alis kana?", vbQuestion + vbYesNo) = vbYes Then
            MsgBox("thank you for using System", MsgBoxStyle.Information)
            Me.Close()
        End If
    End Sub

    Private Sub cboItem_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboItem.SelectedIndexChanged
        If cboItem.Text = "LAPTOP" Then
            txtprice.Text = 200.75
        ElseIf cboItem.Text = "ASUS X55C" Then
            txtprice.Text = 599.5
        ElseIf cboItem.Text = "LENOVO THINKPAD EDGE E430" Then
            txtprice.Text = 35.75
        ElseIf cboItem.Text = "REDMI NOTE 13 PRO 5G" Then
            txtprice.Text = 1500.0
        End If
    End Sub

    Private Sub txtQty_TextChanged(sender As Object, e As EventArgs) Handles txtqty.TextChanged
        If Not IsNumeric(txtqty.Text) Then
            If txtqty.Text <> "" Then
                MessageBox.Show("Mali kana Boi!")
                txtqty.Focus()
                txtqty.Clear()
                txtSubtot.Clear()
            End If
        Else
            Dim SUBTOT As Double
            SUBTOT = Val(txtprice.Text) * Val(txtqty.Text)
            txtSubtot.Text = Format(SUBTOT, "0.00")

            ' Auto-calculate Grand Total if discount is selected
            If cboDiscount.SelectedIndex <> -1 Then
                CalculateGrandTotal()
            End If
        End If
    End Sub

    Private Sub cboDiscount_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboDiscount.SelectedIndexChanged
        If String.IsNullOrEmpty(txtSubtot.Text) Or txtSubtot.Text = "0.00" Then
            MessageBox.Show("Please enter Quantity first!")
            cboDiscount.SelectedIndex = -1
            Return
        End If
        CalculateGrandTotal()
    End Sub

    Private Sub CalculateGrandTotal()
        Dim subtotal As Double = Val(txtSubtot.Text)
        Dim discountRate As Double = 0
        Dim grandTotal As Double

        If cboDiscount.Text = "Senior Citizen (20%)" Then
            discountRate = 0.2
        ElseIf cboDiscount.Text = "PWD (15%)" Then
            discountRate = 0.15
        ElseIf cboDiscount.Text = "Student (10%)" Then
            discountRate = 0.1
        Else ' No Discount
            discountRate = 0
        End If

        grandTotal = subtotal - (subtotal * discountRate)
        txtGrandTotal.Text = Format(grandTotal, "0.00")
    End Sub

    Private Sub txtAmountPaid_TextChanged(sender As Object, e As EventArgs) Handles txtAmountPaid.TextChanged
        If Not IsNumeric(txtAmountPaid.Text) Then
            If txtAmountPaid.Text <> "" Then
                MessageBox.Show("Amount must be numeric!")
                txtAmountPaid.Clear()
                txtAmountPaid.Focus()
            End If
        Else
            If String.IsNullOrEmpty(txtGrandTotal.Text) Then
                MessageBox.Show("Please calculate Grand Total first!")
                Return
            End If

            Dim amountPaid As Double = Val(txtAmountPaid.Text)
            Dim grandTotal As Double = Val(txtGrandTotal.Text)
            Dim exchange As Double = amountPaid - grandTotal

            If exchange < 0 Then
                MessageBox.Show("Amount Paid is insufficient!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txtAmountExchange.Text = "0.00"
            Else
                txtAmountExchange.Text = Format(exchange, "0.00")
            End If
        End If
    End Sub

    Private Sub btnCompute_Click(sender As Object, e As EventArgs) Handles btnCompute.Click
        If String.IsNullOrEmpty(txtCustomer.Text) Then
            MessageBox.Show("Please enter Customer Name!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            txtCustomer.Focus()
            Return
        End If

        If cboItem.SelectedIndex = -1 Then
            MessageBox.Show("Please select an Item!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            cboItem.Focus()
            Return
        End If

        If String.IsNullOrEmpty(txtqty.Text) Then
            MessageBox.Show("Please enter Quantity!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            txtqty.Focus()
            Return
        End If

        If cboDiscount.SelectedIndex = -1 Then
            MessageBox.Show("Please select Discount Type!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            cboDiscount.Focus()
            Return
        End If

        If String.IsNullOrEmpty(txtAmountPaid.Text) Then
            MessageBox.Show("Please enter Amount Paid!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            txtAmountPaid.Focus()
            Return
        End If

        MessageBox.Show("Order Processed Successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Private Sub btnClearAll_Click(sender As Object, e As EventArgs) Handles btnClearAll.Click
        Call ClearAll()
    End Sub

    Private Sub ClearAll()
        txtCustomer.Clear()
        cboItem.SelectedIndex = -1
        txtprice.Clear()
        txtqty.Clear()
        txtSubtot.Clear()
        cboDiscount.SelectedIndex = -1
        txtGrandTotal.Clear()
        txtAmountPaid.Clear()
        txtAmountExchange.Clear()
        txtCustomer.Focus()
    End Sub

    Private Sub btnCompute_Click_1(sender As Object, e As EventArgs) Handles btnCompute.Click

        Dim Display As New frmOrder_Display

        Display.lblCustomer.Text = txtCustomer.Text
        Display.lblItem.Text = cboItem.Text
        Display.lblPrice.Text = txtprice.Text
        Display.lblQty.Text = txtqty.Text
        Display.lblSubtot.Text = txtSubtot.Text
        Display.lblDiscount.Text = cboDiscount.Text
        Display.lblGrandTotal.Text = txtGrandTotal.Text
        Display.lblAmountPaid.Text = txtAmountPaid.Text
        Display.lblAmountExchange.Text = txtAmountExchange.Text

        Display.Show()

    End Sub
End Class