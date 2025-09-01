Public Class LocalConfig

    Private Shared mComputer As String = Environment.MachineName
    Public Shared ReadOnly Property Computer() As String
        Get
            Return mComputer
        End Get
    End Property

    Private Shared mLocalConfigTableTableAdapter = Nothing
    Public Shared ReadOnly Property LocalConfigTableTableAdapter() As LocalConfigDataSetTableAdapters.LocalConfigTableTableAdapter
        Get
            If mLocalConfigTableTableAdapter Is Nothing Then mLocalConfigTableTableAdapter = New LocalConfigDataSetTableAdapters.LocalConfigTableTableAdapter
            Return mLocalConfigTableTableAdapter
        End Get
    End Property

    Public Shared Function GetValue(key As String) As String

        GetValue = ""
        Dim rows = LocalConfigTableTableAdapter.GetDataByComputerKey(Computer, key)
        Dim results = (From row In rows Select row.Value).ToList
        If Not results.Count = 0 Then GetValue = results.Item(0).Trim

    End Function

    Public Shared Function KeyExists(key As String) As Boolean

        KeyExists = Not LocalConfigTableTableAdapter.ScalarQueryComputerKey(Computer, key) = 0

    End Function

    Public Shared Function SetKey(key As String, val As String) As Boolean

        If KeyExists(key) Then
            LocalConfigTableTableAdapter.UpdateQueryComputerPair(Computer, key, val)
        Else
            LocalConfigTableTableAdapter.InsertQueryComputerPair(Computer, key, val)
        End If
        SetKey = KeyExists(key)

    End Function


End Class
