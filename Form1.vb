Public Class Form1
    Dim x As Double
    Dim y As String


    Private Sub btn1_Click(sender As Object, e As EventArgs) Handles btn1.Click
        txtresultat.Text = txtresultat.Text & "1"
        Lbl1.Text = txtresultat.Text



    End Sub

    Private Sub btn2_Click(sender As Object, e As EventArgs) Handles btn2.Click
        txtresultat.Text = txtresultat.Text + "2"
        Lbl1.Text = Lbl1.Text + txtresultat.Text

    End Sub

    Private Sub btn3_Click(sender As Object, e As EventArgs) Handles btn3.Click
        txtresultat.Text = txtresultat.Text + "3"
        Lbl1.Text = Lbl1.Text + txtresultat.Text
    End Sub
    Private Sub btn4_Click(sender As Object, e As EventArgs) Handles btn4.Click
        txtresultat.Text = txtresultat.Text + "4"
        Lbl1.Text = txtresultat.Text

    End Sub

    Private Sub btn5_Click(sender As Object, e As EventArgs) Handles btn5.Click
        txtresultat.Text = txtresultat.Text + "5"
        Lbl1.Text = txtresultat.Text

    End Sub

    Private Sub btn6_Click(sender As Object, e As EventArgs) Handles btn6.Click
        txtresultat.Text = txtresultat.Text + "6"
        Lbl1.Text = txtresultat.Text

    End Sub

    Private Sub btn7_Click(sender As Object, e As EventArgs) Handles btn7.Click
        txtresultat.Text = txtresultat.Text + "7"
        Lbl1.Text = txtresultat.Text

    End Sub

    Private Sub btn8_Click(sender As Object, e As EventArgs) Handles btn8.Click
        txtresultat.Text = txtresultat.Text + "8"
        Lbl1.Text = txtresultat.Text

    End Sub

    Private Sub btn9_Click(sender As Object, e As EventArgs) Handles btn9.Click
        txtresultat.Text = txtresultat.Text + "9"
        Lbl1.Text = txtresultat.Text

    End Sub

    Private Sub btn0_Click(sender As Object, e As EventArgs) Handles btn0.Click
        txtresultat.Text = txtresultat.Text + "0"
        Lbl1.Text = txtresultat.Text
    End Sub

    Private Sub btndiv_Click(sender As Object, e As EventArgs) Handles btndiv.Click
        x = Val(txtresultat.Text)

        txtresultat.Text = ""
        y = "/"
        Lb1.Text = "/"




    End Sub

    Private Sub btnmulti_Click(sender As Object, e As EventArgs) Handles btnmulti.Click
        x = Val(txtresultat.Text)
        txtresultat.Text = ""
        y = "*"
        Lb1.Text = "*"

    End Sub

    Private Sub btnsous_Click(sender As Object, e As EventArgs) Handles btnsous.Click
        x = Val(txtresultat.Text)
        txtresultat.Text = ""
        y = "-"
        Lb1.Text = "-"

    End Sub



    Private Sub btnpt_Click(sender As Object, e As EventArgs) Handles btnpt.Click

        txtresultat.Text = txtresultat.Text & "."

    End Sub
    Private Sub btnplus_Click(sender As Object, e As EventArgs) Handles btnplus.Click
        x = Val(txtresultat.Text)
        txtresultat.Text = ""
        Lbl1.Text = txtresultat.Text
        y = "+"

    End Sub


    Private Sub btnc_Click(sender As Object, e As EventArgs) Handles btnc.Click
        txtresultat.Clear()
    End Sub
    Private Sub btneagale(sender As Object, e As EventArgs) Handles btnegale.Click
        txtresultat.Text = txtresultat.Text + "="

        If y = "+" Then
            If txtresultat.Text <> "" Then
                txtresultat.Text = Val(txtresultat.Text) + x
            Else
                txtresultat.Text = x
            End If


        ElseIf y = "-" Then

            If txtresultat.Text <> "" Then
                txtresultat.Text = x - Val(txtresultat.Text)
            Else
                txtresultat.Text = x
            End If


        ElseIf y = "*" Then

            If txtresultat.Text <> "" Then
                txtresultat.Text = Val(txtresultat.Text) * x
            Else
                txtresultat.Text = x
            End If


        ElseIf y = "/" Then

            If txtresultat.Text <> "" Then
                txtresultat.Text = x / Val(txtresultat.Text)
            Else
                txtresultat.Text = x
            End If
        End If


    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class

