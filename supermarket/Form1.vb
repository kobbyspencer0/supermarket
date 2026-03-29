Public Class Form1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
    End Sub

    Private Sub btnadd_Click(sender As Object, e As EventArgs) Handles btnadd.Click
        Dim item As String = txtname.Text
        Dim price As Double = Val(txtprice.Text)
        Dim quantity As Integer = Val(txtquantity.Text)

        Dim total As Double = price * quantity
        dgvCart.Rows.Add(item, price, quantity, total)
        txtname.Clear()
        txtprice.Clear()
        txtquantity.Clear()

    End Sub

    Private Sub btnRemove_Click(sender As Object, e As EventArgs) Handles btnRemove.Click
        If dgvCart.SelectedRows.Count > 0 Then
            dgvCart.Rows.Remove(dgvCart.SelectedRows(0))
        End If
    End Sub

    Private Sub btnTotal_Click(sender As Object, e As EventArgs) Handles btnTotal.Click
        Dim sum As Double = 0
        For Each row As DataGridViewRow In dgvCart.Rows
            If Not row.IsNewRow Then
                sum += Val(row.Cells(3).Value)
            End If
        Next
        lblTotal.Text = "Total: GHS 0.00" & sum.ToString("0.00")
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        dgvCart.Rows.Clear()
        lblTotal.Text = "Total: GHS 0.00"
    End Sub
End Class
