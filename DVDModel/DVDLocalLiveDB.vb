Public Class DVDLocalLiveDB

    Private Shared mDVDLocalDivaTableDataTable = Nothing
    Public Shared ReadOnly Property DVDLocalDivaTableDataTable() As DVDLocalDataSetTableAdapters.DVDLocalDivaTableTableAdapter
        Get
            If mDVDLocalDivaTableDataTable Is Nothing Then mDVDLocalDivaTableDataTable = New DVDLocalDataSetTableAdapters.DVDLocalDivaTableTableAdapter
            Return mDVDLocalDivaTableDataTable
        End Get
    End Property

    Private Shared mComputer As String = Environment.MachineName
    Public Shared ReadOnly Property Computer() As String
        Get
            Return mComputer
        End Get
    End Property

    Public Shared Sub RetrieveDatabaseLive()

        Dim rows = DVDLocalDivaTableDataTable.GetDataByDateOrder(Computer)
        mSourceLocationList = (From row In rows Select row.LocalDivaPath).ToList
        mTargetLocationList = (From row In rows Select row.DVDPath).ToList

    End Sub

    Private Shared mSourceLocationList = Nothing
    Public Shared ReadOnly Property SourceLocationList() As List(Of String)
        Get
            RetrieveDatabaseLive()
            Return mSourceLocationList
        End Get
    End Property

    Private Shared mTargetLocationList = Nothing
    Public Shared ReadOnly Property TargetLocationList() As List(Of String)
        Get
            RetrieveDatabaseLive()
            Return mTargetLocationList
        End Get
    End Property



End Class
