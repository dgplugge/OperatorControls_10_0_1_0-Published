Public Class frmTestDatSet
    Private Sub frmTestDatSet_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'WatchersDataSet.FullFcsRunsTable' table. You can move, or remove it, as needed.
        '       Me.FullFcsRunsTableTableAdapter.FillFullFcsRunTable(Me.WatchersDataSet.FullFcsRunsTable)
        Me.FullFcsRunsTableTableAdapter.FillByActiveUsers(Me.WatchersDataSet.FullFcsRunsTable)

    End Sub

End Class