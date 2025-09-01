Imports ServerDataStorageDatabase.ServerDataStorageDataSetTableAdapters

Public Class ServerDivaRecordPath

    Private mDivaList = Nothing
    Public ReadOnly Property DivaList() As List(Of String)
        Get
            Return mDivaList
        End Get
    End Property

    Private mComputer As String = Environment.MachineName
    Public ReadOnly Property Computer() As String
        Get
            Return mComputer
        End Get
    End Property

    Private mMissingList = Nothing
    Public ReadOnly Property MissingList() As List(Of String)
        Get
            If mMissingList Is Nothing Then
                mMissingList = DivaList.Where(Function(p) Not DBDivaList.Any(Function(p2) p2.Trim = p.Trim)).ToList
                '                mMissingList = DivaList.Except(DBDivaList).ToList
            End If
            Return mMissingList
        End Get
    End Property

    Public Event PathInsertedEvent(path As String)
    Public Event RecordDoneEvent(cnt As Integer)
    Public Sub RecordPathList()

        For Each item In MissingList
            RaiseEvent PathInsertedEvent(item)
            Try
                Dim info = LocalServerDivaInfoTableAdapter.InsertQueryPathOnly(Computer, item)
            Catch ex As Exception

            End Try
        Next
        RaiseEvent RecordDoneEvent(MissingList.Count)

    End Sub

    Private DivaScanThread As Threading.Thread
    ' dgp rev 8/31/2010 
    Public Sub LaunchRecordPathList()

        DivaScanThread = New Threading.Thread(New Threading.ThreadStart(AddressOf RecordPathList))
        DivaScanThread.Name = "Diva Scanner"
        DivaScanThread.Start()

    End Sub

    Private mDBDivaList = Nothing
    Public ReadOnly Property DBDivaList() As List(Of String)
        Get
            If mDBDivaList Is Nothing Then
                mDBDivaList = (From row In LocalServerDivaInfoTableAdapter.GetDataByServer(Computer) Select row.LocalServerPath).ToList
            End If
            Return mDBDivaList
        End Get
    End Property

    Private mLocalServerDivaInfoTableAdapter = Nothing
    Public ReadOnly Property LocalServerDivaInfoTableAdapter() As LocalServerDivaInfoTableAdapter
        Get
            If mLocalServerDivaInfoTableAdapter Is Nothing Then mLocalServerDivaInfoTableAdapter = New LocalServerDivaInfoTableAdapter
            Return mLocalServerDivaInfoTableAdapter
        End Get
    End Property

    Public Sub New(lst As List(Of String))

        mDivaList = lst

    End Sub

End Class
