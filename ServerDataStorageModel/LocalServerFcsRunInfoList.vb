Imports ServerDataStorageDatabase

Public Class LocalServerFcsRunInfoList

    Private mLocalServerFcsRunInfoList = Nothing
    Public ReadOnly Property LocalServerFcsRunInfoList() As List(Of LocalServerFcsRunInfo)
        Get
            If mLocalServerFcsRunInfoList Is Nothing Then
                mLocalServerFcsRunInfoList = (From row In LocalServerFcsRunInfoTableAdapter.GetDataByServer(Computer) Select New LocalServerDivaInfo(Computer, row.LocalServerPath)).ToList
            End If
            Return mLocalServerFcsRunInfoList
        End Get
    End Property

    Private mLocalServerFcsRunNullList = Nothing
    Public ReadOnly Property LocalServerFcsRunNullList() As List(Of String)
        Get
            If mLocalServerFcsRunNullList Is Nothing Then
                mLocalServerFcsRunNullList = (From row In LocalServerFcsRunInfoTableAdapter.GetDataByServer(Computer)
                                              Where Not row.IsValidFcsRunFlagNull And row.IsAssignedUserFlagNull
                                              Select row.LocalServerPath).ToList
            End If
            Return mLocalServerFcsRunNullList
        End Get
    End Property


    Private mComputer As String = Environment.MachineName
    Public ReadOnly Property Computer() As String
        Get
            Return mComputer
        End Get
    End Property

    Private mLocalServerFcsRunInfoTableAdapter = Nothing
    Public ReadOnly Property LocalServerFcsRunInfoTableAdapter() As ServerDataStorageDataSetTableAdapters.LocalServerFcsRunInfoTableAdapter
        Get
            If mLocalServerFcsRunInfoTableAdapter Is Nothing Then mLocalServerFcsRunInfoTableAdapter = New ServerDataStorageDataSetTableAdapters.LocalServerFcsRunInfoTableAdapter
            Return mLocalServerFcsRunInfoTableAdapter
        End Get
    End Property

End Class
