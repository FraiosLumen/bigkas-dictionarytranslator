Imports System.Data.OleDb
Imports System.IO

Public Class Form3

    ' Reusable tools
    Private conn As OleDbConnection
    Private da As OleDbDataAdapter
    Private dt As New DataTable()
    Private bs As New BindingSource()

    ' Selected record ID (used for update)
    Private selectedID As Integer = -1

    Private Sub LoadData()
        If Not File.Exists(DbPath) Then
            MessageBox.Show("Database file not found:" & Environment.NewLine & DbPath, "Error")
            Return
        End If

        Try
            conn = New OleDbConnection(ConnStr)
            da = New OleDbDataAdapter("SELECT * FROM Words", conn)
            Dim cb As New OleDbCommandBuilder(da)

            dt.Clear()
            da.Fill(dt)
            bs.DataSource = dt
            dgvWords.DataSource = bs

        Catch ex As Exception
            MessageBox.Show("Loading Error: " & ex.Message)
        End Try
    End Sub

    ' LOAD BUTTON
    Private Sub btnLoad_Click(sender As Object, e As EventArgs) Handles btnLoad.Click
        LoadData()
    End Sub

    ' ADD BUTTON
    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        If da Is Nothing Then
            MessageBox.Show("Please click Load first.")
            Exit Sub
        End If

        Dim dr As DataRow = dt.NewRow()
        dr("TagalogWords") = txtTagalog.Text
        dr("BisayaWords") = txtBisaya.Text
        dr("EnglishWords") = txtEnglish.Text
        dr("Definition") = txtDefinition.Text
        dt.Rows.Add(dr)
    End Sub

    ' SAVE BUTTON
    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        If da Is Nothing Then
            MessageBox.Show("Please click Load first.")
            Exit Sub
        End If

        Try
            da.Update(dt)
            MessageBox.Show("Changes Saved!")
            LoadData()
        Catch ex As Exception
            MessageBox.Show("Error Saving: " & ex.Message)
        End Try
    End Sub

    ' GRID CELL CLICK
    Private Sub dgvWords_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvWords.CellContentClick
        If e.RowIndex >= 0 Then
            Dim selectedRow As DataGridViewRow = dgvWords.Rows(e.RowIndex)

            ' Skip the blank "new row" at the bottom of the grid
            If selectedRow.IsNewRow Then Exit Sub

            selectedID = Convert.ToInt32(selectedRow.Cells("ID").Value)
            lblId.Text = selectedID.ToString()

            txtTagalog.Text = selectedRow.Cells("TagalogWords").Value.ToString()
            txtBisaya.Text = selectedRow.Cells("BisayaWords").Value.ToString()
            txtEnglish.Text = selectedRow.Cells("EnglishWords").Value.ToString()
            txtDefinition.Text = selectedRow.Cells("Definition").Value.ToString()

            btnUpdate.Enabled = True
        End If
    End Sub

    ' UPDATE BUTTON
    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        If selectedID = -1 Then
            MessageBox.Show("No record selected to update.")
            Exit Sub
        End If

        Try
            Using updateConn As New OleDbConnection(ConnStr)
                updateConn.Open()
                Using cmd As New OleDbCommand(
                    "UPDATE Words SET TagalogWords = ?, BisayaWords = ?, EnglishWords = ?, Definition = ? WHERE ID = ?",
                    updateConn)

                    cmd.Parameters.AddWithValue("?", txtTagalog.Text)
                    cmd.Parameters.AddWithValue("?", txtBisaya.Text)
                    cmd.Parameters.AddWithValue("?", txtEnglish.Text)
                    cmd.Parameters.AddWithValue("?", txtDefinition.Text)
                    cmd.Parameters.AddWithValue("?", selectedID)
                    cmd.ExecuteNonQuery()
                End Using
                MessageBox.Show("Record updated successfully!")
            End Using

            LoadData()
            btnUpdate.Enabled = False
            selectedID = -1

        Catch ex As Exception
            MessageBox.Show("Update failed: " & ex.Message)
        End Try
    End Sub

    Private Sub lblId_Click(sender As Object, e As EventArgs) Handles lblId.Click

    End Sub

End Class