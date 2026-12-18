Imports System.Data.OleDb
Imports System.IO

Public Class Form2

    ' Load ComboBox with language options
    Private Sub Form2_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cmbLanguage.Items.Clear()
        cmbLanguage.Items.Add("Tagalog")
        cmbLanguage.Items.Add("Bisaya")
        cmbLanguage.SelectedIndex = 0 ' Auto-select first item
    End Sub

    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        Dim searchWord = txtSearch.Text.Trim().ToLower()
        Dim language = cmbLanguage.SelectedItem?.ToString()
        Dim results As New List(Of String)

        If String.IsNullOrEmpty(searchWord) OrElse String.IsNullOrEmpty(language) Then
            MessageBox.Show("Please enter a word and select a language.", "Warning")
            Return
        End If

        If Not File.Exists(DbPath) Then
            MessageBox.Show("Database file not found:" & Environment.NewLine & DbPath, "Error")
            Return
        End If

        Dim query As String
        Select Case language
            Case "Tagalog"
                query = "SELECT * FROM Words WHERE LCASE([TagalogWords]) = ?"
            Case "Bisaya"
                query = "SELECT * FROM Words WHERE LCASE([BisayaWords]) = ?"
            Case Else
                MessageBox.Show("Unsupported language selected.")
                Return
        End Select

        Try
            Using con As New OleDbConnection(ConnStr)
                con.Open()

                Using cmd As New OleDbCommand(query, con)
                    cmd.Parameters.AddWithValue("?", searchWord)

                    Using reader As OleDbDataReader = cmd.ExecuteReader()
                        While reader.Read()
                            Dim tagalog = reader("TagalogWords").ToString()
                            Dim bisaya = reader("BisayaWords").ToString()
                            Dim english = reader("EnglishWords").ToString()
                            Dim definition = reader("Definition").ToString()

                            results.Add(
                                $"Tagalog: {tagalog}{Environment.NewLine}" &
                                $"Bisaya: {bisaya}{Environment.NewLine}" &
                                $"English: {english}{Environment.NewLine}" &
                                $"{definition}"
                            )
                        End While
                    End Using
                End Using
            End Using

            If results.Count > 0 Then
                MessageBox.Show(String.Join(Environment.NewLine & Environment.NewLine, results), "Search Result")
            Else
                MessageBox.Show("No matches found.", "Search Result")
            End If

        Catch ex As Exception
            MessageBox.Show("Error searching: " & ex.Message, "Error")
        End Try
    End Sub

    Private Sub lnkEdit_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles lnkEdit.LinkClicked
        Dim form3 As New Form3()
        form3.Show()
    End Sub

End Class