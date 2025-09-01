Imports ServerDataStorageDatabase

Public Class LocalServerDivaChecksumList

    Private mLocalServerDivaInfoList = Nothing
    Public ReadOnly Property LocalServerDivaInfoList() As List(Of LocalServerDivaInfo)
        Get
            If mLocalServerDivaInfoList Is Nothing Then
                mLocalServerDivaInfoList = (From row In LocalServerDivaInfoTableAdapter.GetDataByServer(Computer) Select New LocalServerDivaInfo(Computer, row.LocalServerPath)).ToList
            End If
            Return mLocalServerDivaInfoList
        End Get
    End Property

    Private mLocalServerDivaNullList = Nothing
    Public ReadOnly Property LocalServerDivaNullList() As List(Of String)
        Get
            If mLocalServerDivaNullList Is Nothing Then
                mLocalServerDivaNullList = (From row In LocalServerDivaInfoTableAdapter.GetDataByServer(Computer)
                                            Where row.IsValidDivaFlagNull
                                            Select row.LocalServerPath).ToList
            End If
            Return mLocalServerDivaNullList
        End Get
    End Property


    Private mComputer As String = Environment.MachineName
    Public ReadOnly Property Computer() As String
        Get
            Return mComputer
        End Get
    End Property

    Private mLocalServerDivaInfoTableAdapter = Nothing
    Public ReadOnly Property LocalServerDivaInfoTableAdapter() As ServerDataStorageDataSetTableAdapters.LocalServerDivaInfoTableAdapter
        Get
            If mLocalServerDivaInfoTableAdapter Is Nothing Then mLocalServerDivaInfoTableAdapter = New ServerDataStorageDataSetTableAdapters.LocalServerDivaInfoTableAdapter
            Return mLocalServerDivaInfoTableAdapter
        End Get
    End Property

End Class
