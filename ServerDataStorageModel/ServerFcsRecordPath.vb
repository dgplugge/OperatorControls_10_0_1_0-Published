Imports ServerDataStorageDatabase.ServerDataStorageDataSetTableAdapters

Public Class ServerFcsRecordPath

    Private mFcsRunList = Nothing
    Public ReadOnly Property FcsRunList() As List(Of String)
        Get
            Return mFcsRunList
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
                mMissingList = FcsRunList.Where(Function(p) Not DBFcsList.Any(Function(p2) p2.Trim = p.Trim)).ToList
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
                Dim info = LocalServerFcsRunInfoTableAdapter.InsertQueryPathOnly(Computer, item)
            Catch ex As Exception

            End Try
        Next
        RaiseEvent RecordDoneEvent(MissingList.Count)

    End Sub

    Private FcsRunScanThread As Threading.Thread
    ' dgp rev 8/31/2010 
    Public Sub LaunchRecordPathList()

        FcsRunScanThread = New Threading.Thread(New Threading.ThreadStart(AddressOf RecordPathList))
        FcsRunScanThread.Name = "Diva Scanner"
        FcsRunScanThread.Start()

    End Sub

    Private mDBFcsList = Nothing
    Public ReadOnly Property DBFcsList() As List(Of String)
        Get
            If mDBFcsList Is Nothing Then
                mDBFcsList = (From row In LocalServerFcsRunInfoTableAdapter.GetDataByServer(Computer) Select row.LocalServerPath).ToList
            End If
            Return mDBFcsList
        End Get
    End Property

    Private mLocalServerFcsRunInfoTableAdapter = Nothing
    Public ReadOnly Property LocalServerFcsRunInfoTableAdapter() As LocalServerFcsRunInfoTableAdapter
        Get
            If mLocalServerFcsRunInfoTableAdapter Is Nothing Then mLocalServerFcsRunInfoTableAdapter = New LocalServerFcsRunInfoTableAdapter
            Return mLocalServerFcsRunInfoTableAdapter
        End Get
    End Property

    Public Sub New(lst As List(Of String))

        mFcsRunList = lst

    End Sub

End Class
