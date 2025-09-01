
Public Class RunCompare
    Implements IComparer(Of FullFcsRunsTable)

    Public Function Compare(x As FullFcsRunsTable, y As FullFcsRunsTable) As Integer Implements IComparer(Of FullFcsRunsTable).Compare

        Return New CaseInsensitiveComparer().Compare(
                     y.Rxxxxx, x.Rxxxxx)

    End Function
End Class

