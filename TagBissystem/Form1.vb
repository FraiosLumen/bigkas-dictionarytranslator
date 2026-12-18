Imports System.Data.OleDb
Imports System.IO

Public Class Form1

    ' Sample dictionary (fallback when the word isn't in the database)
    Private ReadOnly tagalogToBisaya As New Dictionary(Of String, String) From {
        {"maganda", "gwapa"},
        {"umaga", "buntag"},
        {"tanghali", "udto"},
        {"gabi", "gabii"},
        {"araw", "adlaw"},
        {"bahay", "balay"},
        {"bituin", "bitoon"},
        {"totoo", "matuod"},
        {"tugtog", "duyog"},
        {"hangin", "huyuhoy"},
        {"oras", "tukma"},
        {"ang ganda mo", "I see the galaxies when I look in your eyes"}
    }

    ' Reversed dictionary for Bisaya → Tagalog
    Private ReadOnly bisayaToTagalog As New Dictionary(Of String, String)

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cmbFrom.Items.Add("Tagalog")
        cmbFrom.Items.Add("Bisaya")
        cmbTo.Items.Add("Tagalog")
        cmbTo.Items.Add("Bisaya")

        cmbFrom.SelectedIndex = 0
        cmbTo.SelectedIndex = 1 ' Default: Tagalog → Bisaya

        txtInput.Text = "Enter text"
        txtOutput.Text = "Translation"
        txtInput.ForeColor = Color.Gray
        txtOutput.ForeColor = Color.Gray

        ' Build reversed dictionary
        For Each kvp In tagalogToBisaya
            bisayaToTagalog(kvp.Value) = kvp.Key
        Next
    End Sub

    Private Sub txtInput_GotFocus(sender As Object, e As EventArgs) Handles txtInput.GotFocus
        If txtInput.Text = "Enter text" Then
            txtInput.Text = ""
            txtInput.ForeColor = Color.Black
        End If
    End Sub

    Private Sub txtInput_LostFocus(sender As Object, e As EventArgs) Handles txtInput.LostFocus
        If txtInput.Text = "" Then
            txtInput.Text = "Enter text"
            txtInput.ForeColor = Color.Gray
        End If
    End Sub

    Private Sub txtInput_TextChanged(sender As Object, e As EventArgs) Handles txtInput.TextChanged
        txtOutput.ForeColor = Color.Gray
        txtOutput.Text = "Translation"

        Dim inputWord = txtInput.Text.Trim().ToLower()
        If String.IsNullOrWhiteSpace(inputWord) OrElse inputWord = "enter text" Then Exit Sub

        If cmbFrom.SelectedItem Is Nothing OrElse cmbTo.SelectedItem Is Nothing Then Exit Sub
        Dim fromLang = cmbFrom.SelectedItem.ToString()
        Dim toLang = cmbTo.SelectedItem.ToString()

        ' Prevent same-language translation
        If fromLang = toLang Then
            txtOutput.ForeColor = Color.Red
            txtOutput.Text = "Select different languages."
            Exit Sub
        End If

        ' Database check only applies for Tagalog → Bisaya
        Dim found As Boolean = False
        If fromLang = "Tagalog" AndAlso toLang = "Bisaya" Then
            If Not File.Exists(DbPath) Then
                txtOutput.ForeColor = Color.Red
                txtOutput.Text = "Database file not found."
                Exit Sub
            End If

            Try
                Using conn As New OleDbConnection(ConnStr)
                    conn.Open()
                    Dim query As String = "SELECT [BisayaWords] FROM [Words] WHERE LCASE([TagalogWords]) = ?"
                    Using cmd As New OleDbCommand(query, conn)
                        cmd.Parameters.AddWithValue("?", inputWord)
                        Using reader As OleDbDataReader = cmd.ExecuteReader()
                            If reader.Read() Then
                                txtOutput.ForeColor = Color.Black
                                txtOutput.Text = reader("BisayaWords").ToString()
                                found = True
                            End If
                        End Using
                    End Using
                End Using
            Catch ex As Exception
                MessageBox.Show("Database error: " & ex.Message)
                Exit Sub
            End Try
        End If

        ' Dictionary fallback
        If Not found Then
            If fromLang = "Tagalog" AndAlso toLang = "Bisaya" Then
                If tagalogToBisaya.ContainsKey(inputWord) Then
                    txtOutput.ForeColor = Color.Black
                    txtOutput.Text = tagalogToBisaya(inputWord)
                Else
                    txtOutput.ForeColor = Color.Red
                    txtOutput.Text = "Translation not found."
                End If
            ElseIf fromLang = "Bisaya" AndAlso toLang = "Tagalog" Then
                If bisayaToTagalog.ContainsKey(inputWord) Then
                    txtOutput.ForeColor = Color.Black
                    txtOutput.Text = bisayaToTagalog(inputWord)
                Else
                    txtOutput.ForeColor = Color.Red
                    txtOutput.Text = "Translation not found."
                End If
            Else
                txtOutput.ForeColor = Color.Red
                txtOutput.Text = "Unsupported direction."
            End If
        End If
    End Sub

    Private Sub PictureBox1_Click_1(sender As Object, e As EventArgs) Handles PictureBox1.Click
        ' Logo is loaded from the app folder instead of a hardcoded user path
        Dim imgPath As String = Path.Combine(Application.StartupPath, "Resources", "1.png")
        If File.Exists(imgPath) Then
            Try
                PictureBox1.Image = Image.FromFile(imgPath)
            Catch ex As Exception
                MessageBox.Show("Failed to load logo image.")
            End Try
        Else
            MessageBox.Show("Logo image not found.")
        End If
    End Sub

    Private Sub lnkDictionary_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles lnkDictionary.LinkClicked
        Dim form2 As New Form2()
        form2.Show()
    End Sub

    Private Sub btnSwap_Click(sender As Object, e As EventArgs) Handles btnSwap.Click
        ' Swap the selected languages
        Dim tempLang = cmbFrom.SelectedItem
        cmbFrom.SelectedItem = cmbTo.SelectedItem
        cmbTo.SelectedItem = tempLang

        ' Swap the input and output text
        Dim tempText = txtInput.Text
        txtInput.Text = txtOutput.Text
        txtOutput.Text = tempText

        ' Adjust placeholder color if needed
        If txtInput.Text = "Translation" Then
            txtInput.ForeColor = Color.Gray
        Else
            txtInput.ForeColor = Color.Black
        End If

        If txtOutput.Text = "Enter text" OrElse String.IsNullOrWhiteSpace(txtOutput.Text) Then
            txtOutput.ForeColor = Color.Gray
        Else
            txtOutput.ForeColor = Color.Black
        End If

        ' Re-trigger translation (only if new input is valid)
        If Not String.IsNullOrWhiteSpace(txtInput.Text) AndAlso txtInput.Text.ToLower() <> "enter text" Then
            txtInput_TextChanged(Nothing, Nothing)
        End If
    End Sub

End Class