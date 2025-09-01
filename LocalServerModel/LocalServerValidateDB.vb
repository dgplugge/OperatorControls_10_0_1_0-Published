Imports ServerDataStorageDatabase

Public Class LocalServerValidateDB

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
    Public Sub New()

    End Sub

    Private mOfflineRunList As List(Of String) = New List(Of String)
    Public ReadOnly Property OffLineRunList() As List(Of String)
        Get
            '            If mOfflineRunList Is Nothing Then ValidateDBPathsExist()
            Return mOfflineRunList
        End Get
    End Property

    Private mFullRunList = Nothing
    Public ReadOnly Property FullRunList() As List(Of String)
        Get
            If mFullRunList Is Nothing Then ValidateDBPathsExist()
            Return mFullRunList
        End Get
    End Property

    Public Event PurgeEvent(path As String)
    Public Event PurgeDoneEvent(cnt As Integer)

    Public Sub PurgeOfflineRuns()

        For Each item In OffLineRunList
            If AbortScanFlag Then Exit For
            Try
                If LocalServerFcsRunInfoTableAdapter.DeleteQueryServerPath(item, Computer) = 1 Then
                    RaiseEvent PurgeEvent(item)
                End If
            Catch ex As Exception

            End Try
        Next
        ValidateDBPathsExist()
        RaiseEvent PurgeDoneEvent(OffLineRunList.Count)

    End Sub

    Public Event ScanDBEvent(path As String)
    Public Event ScanDBMissingEntryEvent(path As String)
    Public Event ScanDBDoneEvent(cnt As Integer)

    Private FcsRunScanThread As Threading.Thread
    ' dgp rev 8/31/2010 

    Public Sub LaunchValidateDBPathsExist()

        AbortScanFlag = False

        FcsRunScanThread = New Threading.Thread(New Threading.ThreadStart(AddressOf ValidateDBPathsExist))
        FcsRunScanThread.Name = "Fcs Run Scanner"
        FcsRunScanThread.Start()

    End Sub

    Private mAbortScanFlag As Boolean = False
    Public Property AbortScanFlag() As Boolean
        Get
            Return mAbortScanFlag
        End Get
        Set(ByVal value As Boolean)
            mAbortScanFlag = value
        End Set
    End Property

    Private Sub ValidateDBPathsExist()

        mOfflineRunList = New List(Of String)
        mFullRunList = (From row In LocalServerFcsRunInfoTableAdapter.GetDataByServer(Computer) Select row.LocalServerPath.Trim).ToList

        For Each item In mFullRunList
            If AbortScanFlag Then Exit For
            RaiseEvent ScanDBEvent(item)
            Try
                If Not System.IO.Directory.Exists(item) Then
                    mOfflineRunList.Add(item)
                    RaiseEvent ScanDBMissingEntryEvent(item)
                End If
            Catch ex As Exception

            End Try
        Next
        RaiseEvent ScanDBDoneEvent(mOfflineRunList.Count)

    End Sub

End Class
