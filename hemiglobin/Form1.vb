Public Class Form1

    Private SavedImage As Drawing.Image
    Private WithEvents GenerateTimer As New System.Windows.Forms.Timer()
    Private elapsed As Integer = 0

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        SavedImage = PictureBox1.Image
        PictureBox1.Image = Nothing
        Button1.Enabled = False
    End Sub

    Private Sub CheckAllSelected()
        If (RadioButton1.Checked OrElse RadioButton2.Checked) AndAlso
           (RadioButton3.Checked OrElse RadioButton4.Checked) AndAlso
           (RadioButton5.Checked OrElse RadioButton6.Checked) Then
            Button1.Enabled = True
        Else
            Button1.Enabled = False
        End If
    End Sub

    Private Sub RadioButton1_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton1.CheckedChanged
        CheckAllSelected()
    End Sub

    Private Sub RadioButton2_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton2.CheckedChanged
        CheckAllSelected()
    End Sub

    Private Sub RadioButton3_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton3.CheckedChanged
        CheckAllSelected()
    End Sub

    Private Sub RadioButton4_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton4.CheckedChanged
        CheckAllSelected()
    End Sub

    Private Sub RadioButton5_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton5.CheckedChanged
        CheckAllSelected()
    End Sub

    Private Sub RadioButton6_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton6.CheckedChanged
        CheckAllSelected()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Button1.Enabled = False
        PictureBox1.Image = Nothing
        ProgressBar1.Value = 0
        elapsed = 0
        GenerateTimer.Interval = 200
        GenerateTimer.Start()
    End Sub

    Private Sub GenerateTimer_Tick(sender As Object, e As EventArgs) Handles GenerateTimer.Tick
        elapsed += 200
        Dim pct As Integer = CInt((elapsed / 20000) * 100)
        If pct >= 100 Then
            pct = 100
            GenerateTimer.Stop()
            PictureBox1.Image = SavedImage
            Button1.Enabled = True
            elapsed = 0
        End If
        ProgressBar1.Value = pct
    End Sub

    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
    End Sub

    Private Sub ProgressBar1_Click(sender As Object, e As EventArgs) Handles ProgressBar1.Click
    End Sub

End Class