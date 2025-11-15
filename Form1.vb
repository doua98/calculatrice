Public Class Form1
    Dim s1 As Decimal
    Dim op As String = ""
    Dim activeTextbox As TextBox

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.KeyPreview = True
        Txta.Focus()
        activeTextbox = Txta
    End Sub
    Private Sub Txta_Click(sender As Object, e As EventArgs) Handles Txta.Click
        activeTextbox = Txta
    End Sub
    Private Sub Btn1_Click(sender As Object, e As EventArgs) Handles Btn1.Click
        activeTextbox.Text &= "1"
        activeTextbox.SelectionStart = activeTextbox.Text.Length
        activeTextbox.Focus()
    End Sub

    Private Sub Btn2_Click(sender As Object, e As EventArgs) Handles Btn2.Click
        activeTextbox.Text &= "2"
        activeTextbox.SelectionStart = activeTextbox.Text.Length
        activeTextbox.Focus()
    End Sub

    Private Sub Btn3_Click(sender As Object, e As EventArgs) Handles Btn3.Click
        activeTextbox.Text &= "3"
        activeTextbox.SelectionStart = activeTextbox.Text.Length
        activeTextbox.Focus()
    End Sub

    Private Sub Btn4_Click(sender As Object, e As EventArgs) Handles Btn4.Click
        activeTextbox.Text &= "4"
        activeTextbox.SelectionStart = activeTextbox.Text.Length
        activeTextbox.Focus()
    End Sub

    Private Sub Btn5_Click(sender As Object, e As EventArgs) Handles Btn5.Click
        activeTextbox.Text &= "5"
        activeTextbox.SelectionStart = activeTextbox.Text.Length
        activeTextbox.Focus()
    End Sub

    Private Sub Btn6_Click(sender As Object, e As EventArgs) Handles Btn6.Click
        activeTextbox.Text &= "6"
        activeTextbox.SelectionStart = activeTextbox.Text.Length
        activeTextbox.Focus()
    End Sub

    Private Sub Btn7_Click(sender As Object, e As EventArgs) Handles Btn7.Click
        activeTextbox.Text &= "7"
        activeTextbox.SelectionStart = activeTextbox.Text.Length
        activeTextbox.Focus()
    End Sub

    Private Sub Btn8_Click(sender As Object, e As EventArgs) Handles Btn8.Click
        activeTextbox.Text &= "8"
        activeTextbox.SelectionStart = activeTextbox.Text.Length
        activeTextbox.Focus()
    End Sub

    Private Sub Btn9_Click(sender As Object, e As EventArgs) Handles Btn9.Click
        activeTextbox.Text &= "9"
        activeTextbox.SelectionStart = activeTextbox.Text.Length
        activeTextbox.Focus()
    End Sub

    Private Sub Btn0_Click(sender As Object, e As EventArgs) Handles Btn0.Click
        activeTextbox.Text &= "0"
        activeTextbox.SelectionStart = activeTextbox.Text.Length
        activeTextbox.Focus()
    End Sub
    Private Sub Btn_Del_Click(Sender As Object, e As EventArgs) Handles Btn_Del.Click
        If activeTextbox.Text.Length > 0 Then
            activeTextbox.Text = activeTextbox.Text.Remove(activeTextbox.Text.Length - 1, 1)
            activeTextbox.SelectionStart = activeTextbox.Text.Length
        End If
        activeTextbox.Focus()
    End Sub
    Private Sub Btn_Plus_Click(Sender As Object, e As EventArgs) Handles Btn_Plus.Click
        If Txta.Text = "" Then MessageBox.Show("Entrer un nombre", "Erreur") : Return
        If Not Decimal.TryParse(Txta.Text, s1) Then MessageBox.Show("Nombre invalide", "Erreur") : Return
        op = "+"
        Txta.Text = ""
    End Sub

    Private Sub Btn_Fois_Click(Sender As Object, e As EventArgs) Handles Btn_Fois.Click
        If Txta.Text = "" Then MessageBox.Show("Entrer un nombre", "Erreur") : Return
        If Not Decimal.TryParse(Txta.Text, s1) Then MessageBox.Show("Nombre invalide", "Erreur") : Return
        op = "*"
        Txta.Text = ""
    End Sub

    Private Sub Btn_Div_Click(Sender As Object, e As EventArgs) Handles Btn_Div.Click
        If Txta.Text = "" Then MessageBox.Show("Entrer un nombre", "Erreur") : Return
        If Not Decimal.TryParse(Txta.Text, s1) Then MessageBox.Show("Nombre invalide", "Erreur") : Return
        op = "/"
        Txta.Text = ""
    End Sub

    Private Sub Btn_Moins_Click(sender As Object, e As EventArgs) Handles Btn_Moins.Click
        If Txta.Text = "" Then MessageBox.Show("Entrer un nombre", "Erreur") : Return
        If Not Decimal.TryParse(Txta.Text, s1) Then MessageBox.Show("Nombre invalide", "Erreur") : Return
        op = "-"
        Txta.Text = ""
    End Sub
    Private Sub Btn_Equal_Click(sender As Object, e As EventArgs) Handles Btn_Equal.Click
        If op = "" Then
            MessageBox.Show("Veuillez sélectionner une opération", "Erreur")
            Return
        End If
        If Txta.Text = "" Then
            MessageBox.Show("Entrez le deuxième nombre.", "Erreur")
            Return
        End If
        Dim s2 As Decimal
        If Not Decimal.TryParse(Txta.Text, s2) Then
            MessageBox.Show("Nombre invalide.", "Erreur")
            Return
        End If
        If op = "/" AndAlso s2 = 0 Then
            MessageBox.Show("Division par zéro impossible.", "Erreur")
            Return
        End If
        Dim result As Decimal
        Select Case op
            Case "+"
                result = s1 + s2
            Case "-"
                result = s1 - s2
            Case "*"
                result = s1 * s2
            Case "/"
                result = s1 / s2
            Case Else
                MessageBox.Show("Opération inconnue.", "Erreur")
                Return
        End Select
        Txta.Text = s1.ToString() & " " & op & " " & s2.ToString() & " =" & vbCrLf & result.ToString()
        op = ""
        activeTextbox = Txta
        Txta.SelectionStart = Txta.Text.Length
        Txta.Focus()
    End Sub
    Private Sub Btn_reset_Click(Sender As Object, e As EventArgs) Handles Btn_reset.Click
        Txta.Text = ""
        op = ""
        s1 = 0
        activeTextbox = Txta
        Txta.Focus()
    End Sub
End Class