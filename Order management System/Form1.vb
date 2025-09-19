Public Class Form1

    Dim pricePerItem As Decimal
    Dim total As Decimal ' <-- add this here

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ComboBox1.Items.AddRange({"Espresso", "Latte", "Cappuccino", "Americano", "Mocha"})
        ComboBox1.SelectedIndex = 0

        NumericUpDown1.Minimum = 1
        NumericUpDown1.Value = 1
    End Sub

    Private Sub UpdatePrice()
        Dim quantity As Integer = NumericUpDown1.Value
        Dim subtotal As Decimal = pricePerItem * quantity
        Dim discount As Decimal = 0

        If CheckBox1.Checked Then
            discount = subtotal * 0.1 ' 10% discount
        End If

        total = subtotal - discount ' update the class-level total here

        Label1.Text = "Subtotal: ₱" & subtotal.ToString("F2")
        Label2.Text = "Discount: ₱" & discount.ToString("F2")
        Label3.Text = "Total: ₱" & total.ToString("F2")
    End Sub

    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox1.SelectedIndexChanged
        Select Case ComboBox1.SelectedItem.ToString()
            Case "Espresso" : pricePerItem = 120
            Case "Latte" : pricePerItem = 150
            Case "Cappuccino" : pricePerItem = 160
            Case "Americano" : pricePerItem = 130
            Case "Mocha" : pricePerItem = 170
        End Select

        UpdatePrice()
    End Sub

    Private Sub NumericUpDown1_ValueChanged(sender As Object, e As EventArgs) Handles NumericUpDown1.ValueChanged
        UpdatePrice()
    End Sub

    Private Sub CheckBox1_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox1.CheckedChanged
        UpdatePrice()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim name As String = TextBox1.Text

        If String.IsNullOrWhiteSpace(name) Then
            MessageBox.Show("Please enter your name.", "Missing Information")
        Else
            MessageBox.Show("Order submitted for " & name & "! Total amount: ₱" & total.ToString("F2"), "Order Summary")
        End If
    End Sub

End Class
