Public Class Form1
    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles txtName.TextChanged

    End Sub

    Private Sub btnCalculate_Click(sender As Object, e As EventArgs) Handles btnCalculate.Click

        ' 1. Validation: Student name cannot be empty
        If String.IsNullOrWhiteSpace(txtName.Text) Then
            MessageBox.Show("Student name cannot be empty.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return ' I-stop ang code dito kung walang pangalan
        End If

        ' 2. Validation: Numeric grade must be 0-100
        Dim grade As Integer
        ' Tinitingnan nito kung number ba ang nilagay, at kung nasa 0 to 100 siya
        If Not Integer.TryParse(txtGrade.Text, grade) OrElse grade < 0 OrElse grade > 100 Then
            MessageBox.Show("Please enter a valid numeric grade between 0 and 100.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return ' I-stop ang code dito kung mali ang number
        End If

        ' 3. Business Logic: Select Case para sa Letter Grade
        Dim letter As String = ""
        Dim status As String = ""

        Select Case grade
            Case 90 To 100
                letter = "A (Excellent)"
                status = "Pass"
            Case 80 To 89
                letter = "B (Good)"
                status = "Pass"
            Case 70 To 79
                letter = "C (Average)"
                status = "Pass"
            Case 60 To 69
                letter = "D (Below Average)"
                status = "Pass"
            Case Else ' Below 60
                letter = "F (Failing)"
                status = "Fail"
        End Select

        ' 4. I-display ang resulta sa Labels
        lblLetter.Text = "Letter Grade: " & letter
        lblStatus.Text = "Status: " & status

    End Sub
End Class
