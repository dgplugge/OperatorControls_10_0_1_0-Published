Public Class frmPlayGround

    Private Sub frmPlayGround_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        cmdProcess.Enabled = False

        Me.FullFcsRunsTableTableAdapter.FillByTopUser(Me.TrackerMaintenanceDataSet.FullFcsRunsTable, mUserProcess)
        Me.FcsRunsWatcherTableTableAdapter.FillByUserNotReserved(Me.TrackerMaintenanceDataSet.FcsRunsWatcherTable, mUserProcess)
        Me.FcsRunsWatcherTableTableAdapter.FillByUniqueUsers(Me.TrackerMaintenanceDataSet1.FcsRunsWatcherTable)

        dgvFcsRunWatcherTable.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells)
        dgvFullFcsRunTable.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells)

        cmdUpdate.Enabled = False

    End Sub
    Private Sub lstUsers_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lstUsers.SelectedIndexChanged

        If lstUsers.SelectedIndex = -1 Then Exit Sub

        mUserProcess = DirectCast(DirectCast(lstUsers.SelectedValue, System.Data.DataRowView).Row, DBPlayGroundDataSets.TrackerMaintenanceDataSet.FcsRunsWatcherTableRow).FcsUser

        Me.FullFcsRunsTableTableAdapter.FillByTopUser(Me.TrackerMaintenanceDataSet.FullFcsRunsTable, mUserProcess)
        Me.FcsRunsWatcherTableTableAdapter.FillByUserNotReserved(Me.TrackerMaintenanceDataSet.FcsRunsWatcherTable, mUserProcess)

        dgvFcsRunWatcherTable.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells)
        dgvFullFcsRunTable.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells)

    End Sub

    Private Sub dgvFcsRunWatcherTable_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvFcsRunWatcherTable.CellContentClick

        mPathProcess = DirectCast(TrackerMaintenanceDataSet.FcsRunsWatcherTable.Rows(e.RowIndex), DBPlayGroundDataSets.TrackerMaintenanceDataSet.FcsRunsWatcherTableRow).FcsRunPath
        mUserProcess = DirectCast(TrackerMaintenanceDataSet.FcsRunsWatcherTable.Rows(e.RowIndex), DBPlayGroundDataSets.TrackerMaintenanceDataSet.FcsRunsWatcherTableRow).FcsUser
        mRunProcess = DirectCast(TrackerMaintenanceDataSet.FcsRunsWatcherTable.Rows(e.RowIndex), DBPlayGroundDataSets.TrackerMaintenanceDataSet.FcsRunsWatcherTableRow).RunName
        mDateProcess = DirectCast(TrackerMaintenanceDataSet.FcsRunsWatcherTable.Rows(e.RowIndex), DBPlayGroundDataSets.TrackerMaintenanceDataSet.FcsRunsWatcherTableRow).CreationDate

        txtPath.Text = mPathProcess
        cmdProcess.Enabled = True
        cmdUpdate.Enabled = False

    End Sub

    Private mPathProcess As String
    Private mUserProcess As String = "Taix"
    Private mRunProcess As String
    Private mDateProcess As String
    Private mIdProcess As Int64

    Private Sub cmdProcess_Click(sender As Object, e As EventArgs) Handles cmdProcess.Click

        Me.FullFcsRunsTableTableAdapter.FillByUserRun(Me.TrackerMaintenanceDataSet.FullFcsRunsTable, mUserProcess, mRunProcess)
        Me.FcsRunsWatcherTableTableAdapter.FillByUserRun(Me.TrackerMaintenanceDataSet.FcsRunsWatcherTable, mUserProcess, mRunProcess)

        dgvFcsRunWatcherTable.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells)
        dgvFullFcsRunTable.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells)

        cmdUpdate.Enabled = True

    End Sub

    Private Sub BindingNavigatorDeleteItem_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub cmdReset_Click(sender As Object, e As EventArgs) Handles cmdReset.Click

        Me.FullFcsRunsTableTableAdapter.FillByTopUser(Me.TrackerMaintenanceDataSet.FullFcsRunsTable, mUserProcess)
        Me.FcsRunsWatcherTableTableAdapter.FillByUserNotReserved(Me.TrackerMaintenanceDataSet.FcsRunsWatcherTable, mUserProcess)

        dgvFcsRunWatcherTable.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells)
        dgvFullFcsRunTable.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells)

        cmdUpdate.Enabled = False

    End Sub



    Private Sub cmdUpdate_Click(sender As Object, e As EventArgs) Handles cmdUpdate.Click

        If System.IO.Directory.Exists(mPathProcess) Then
            If TrackerMaintenanceDataSet.FullFcsRunsTable.Rows.Count = 0 Then
                Try
                    Me.FullFcsRunsTableTableAdapter.Insert(mUserProcess, mRunProcess, mDateProcess, mPathProcess)
                    If TrackerMaintenanceDataSet.FcsRunsWatcherTable.Rows.Count = 2 Then
                        Try
                            Dim delrows = New List(Of TrackerMaintenanceDataSet.FcsRunsWatcherTableRow)
                            For Each row In TrackerMaintenanceDataSet.FcsRunsWatcherTable.Rows
                                delrows.Add(row)
                            Next
                            For Each row In delrows
                                Me.FcsRunsWatcherTableTableAdapter.Delete(row.FcsRunsWatcherTableId, row.FcsUser, row.RunName, row.CreationDate, row.FcsRunPath)
                            Next
                        Catch ex As Exception

                        End Try
                    End If
                Catch ex As Exception

                End Try
            End If
            If TrackerMaintenanceDataSet.FullFcsRunsTable.Rows.Count = 1 Then
                Try
                    Try
                        Dim delrows = New List(Of TrackerMaintenanceDataSet.FcsRunsWatcherTableRow)
                        For Each row In TrackerMaintenanceDataSet.FcsRunsWatcherTable.Rows
                            delrows.Add(row)
                        Next
                        For Each row In delrows
                            Me.FcsRunsWatcherTableTableAdapter.Delete(row.FcsRunsWatcherTableId, row.FcsUser, row.RunName, row.CreationDate, row.FcsRunPath)
                        Next
                    Catch ex As Exception

                    End Try
                Catch ex As Exception

                End Try
            End If

        End If

        Me.FullFcsRunsTableTableAdapter.FillByUserRun(Me.TrackerMaintenanceDataSet.FullFcsRunsTable, mUserProcess, mRunProcess)
        Me.FcsRunsWatcherTableTableAdapter.FillByUserRun(Me.TrackerMaintenanceDataSet.FcsRunsWatcherTable, mUserProcess, mRunProcess)

        dgvFcsRunWatcherTable.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells)
        dgvFullFcsRunTable.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells)

        cmdUpdate.Enabled = False


    End Sub

End Class
