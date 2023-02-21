Public Class frmMain
    Private Sub browse_Click(sender As Object, e As EventArgs) Handles browse.Click
        ' Call ShowDialog.
        Dim result As DialogResult = ofd.ShowDialog()

        ' Test result.
        If result = Windows.Forms.DialogResult.OK Then
            path.Text = ofd.FileName
            pic.ImageLocation = path.Text
            results1.Clear()
            results2.Clear()
        End If
    End Sub

    Private Sub convert_Click(sender As Object, e As EventArgs) Handles convert.Click
        If path.Text <> "" Then
            Dim bmp As New Drawing.Bitmap(pic.Image)

            Dim x As Integer
            Dim y As Integer
            results1.Text = "export let dataArray: string[] = ["
            results2.Text = "export let dataArray2: string[] = ["
            For y = 0 To bmp.Height - 1
                If y < bmp.Height / 2 Then
                    results1.AppendText("""")
                    For x = 0 To bmp.Width - 1
                        results1.AppendText("<mark=" & (ToHex(bmp.GetPixel(x, y))) & ">" & If(chkTab.Checked, vbTab, "*"))
                    Next x
                    results1.AppendText(""",")
                    results1.AppendText(Environment.NewLine)
                Else
                    results2.AppendText("""")
                    For x = 0 To bmp.Width - 1
                        results2.AppendText("<mark=" & (ToHex(bmp.GetPixel(x, y))) & ">" & If(chkTab.Checked, vbTab, "*"))
                    Next x
                    results2.AppendText(""",")
                    results2.AppendText(Environment.NewLine)
                End If
            Next y
            results1.AppendText("]")
            results2.AppendText("]")
        End If
    End Sub

    Private Function ToHex(color As System.Drawing.Color) As String
        Return "#" & color.R.ToString("X2") & color.G.ToString("X2") & color.B.ToString("X2") & color.A.ToString("X2")
    End Function

    Private Sub pbColor_Click(sender As Object, e As EventArgs) Handles pbColor.Click
        Dim result = cd.ShowDialog

        If result.OK Then
            pbColor.BackColor = cd.Color
        End If
    End Sub

    Private Sub Generate_Click(sender As Object, e As EventArgs) Handles Generate.Click
        Dim x As Integer
        Dim y As Integer
        Dim c As Color
        Dim IO As Boolean = False
        results1.Text = "export let dataArray: string[] = ["
        results2.Text = "export let dataArray2: string[] = ["
        For y = 0 To 57
            If y < 57 / 2 Then
                results1.AppendText("""")
                For x = 0 To 57
                    IO = Not IO
                    If IO Then
                        c = Color.Transparent
                    Else
                        c = pbColor.BackColor
                    End If
                    results1.AppendText("<mark=" & (ToHex(c)) & ">" & If(chkTab.Checked, vbTab, "*"))
                Next x
                results1.AppendText(""",")
                results1.AppendText(Environment.NewLine)
            Else
                results2.AppendText("""")
                For x = 0 To 57
                    IO = Not IO
                    If IO Then
                        c = Color.Transparent
                    Else
                        c = pbColor.BackColor
                    End If
                    results2.AppendText("<mark=" & (ToHex(c)) & ">" & If(chkTab.Checked, vbTab, "*"))
                Next x
                results2.AppendText(""",")
                results2.AppendText(Environment.NewLine)
            End If
        Next y
        results1.AppendText("]")
        results2.AppendText("]")

    End Sub
End Class
