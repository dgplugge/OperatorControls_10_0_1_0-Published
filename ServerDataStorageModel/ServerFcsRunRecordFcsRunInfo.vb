Imports ServerDataStorageDatabase.ServerDataStorageDataSetTableAdapters

Public Class ServerFcsRunRecordFcsRunInfo

    Private mFcsRunInfoList = Nothing
    Public ReadOnly Property FcsRunInfoList() As List(Of FcsRunInfo.FcsRunInfo)
        Get
            Return mFcsRunInfoList
        End Get
    End Property
    Public Sub New(lst As List(Of FcsRunInfo.FcsRunInfo))

        mFcsRunInfoList = lst

    End Sub

    Private mComputer As String = Environment.MachineName
    Public ReadOnly Property Computer() As String
        Get
            Return mComputer
        End Get
    End Property

    Public Event PathInsertedEvent(path As String)
    Public Event RecordDoneEvent(cnt As Integer)
    Public Sub RecordFcsRunInfoList()

        mSuccessList = New List(Of String)
        mErrorList = New List(Of String)
        For Each item In FcsRunInfoList
            RaiseEvent PathInsertedEvent(item.FullRunPath)
            Try
                Dim info2 = item.RunDateTime
                Dim info = LocalServerFcsRunInfoTableAdapter.UpdateQueryFcsRunInfo(Computer, item.FullRunPath, item.FirstValidFcsRun.ValidFCSFlag,
                    item.Rxxxxx, item.RunNum, Not item.RunNum = -1,
                    item.RunMachine, item.RunDateTime, Format(item.RunDateTime, "yyyy"), Format(item.RunDateTime, "yyyyMMdd"), item.FcsFileInfoList.Count, item.ExperDiskSpace)
                mSuccessList.add(item.FullRunPath)
            Catch ex As Exception
                mErrorList.add(String.Format("{0} {1}", item.FullRunPath, ex.Message))
            End Try
        Next
        RaiseEvent RecordDoneEvent(SuccessList.Count)

    End Sub

    Private FcsRunScanThread As Threading.Thread
    ' dgp rev 8/31/2010 
    Public Sub LaunchRecordFcsRunInfoList()

        FcsRunScanThread = New Threading.Thread(New Threading.ThreadStart(AddressOf RecordFcsRunInfoList))
        FcsRunScanThread.Name = "Fcs Run Scanner"
        FcsRunScanThread.Start()

    End Sub

    Private mSuccessList = Nothing
    Public ReadOnly Property SuccessList() As List(Of String)
        Get
            Return mSuccessList
        End Get
    End Property

    Private mErrorList = Nothing
    Public ReadOnly Property ErrorList() As List(Of String)
        Get
            Return mErrorList
        End Get
    End Property

    Private mLocalServerFcsRunInfoTableAdapter = Nothing
    Public ReadOnly Property LocalServerFcsRunInfoTableAdapter() As LocalServerFcsRunInfoTableAdapter
        Get
            If mLocalServerFcsRunInfoTableAdapter Is Nothing Then mLocalServerFcsRunInfoTableAdapter = New LocalServerFcsRunInfoTableAdapter
            Return mLocalServerFcsRunInfoTableAdapter
        End Get
    End Property

End Class