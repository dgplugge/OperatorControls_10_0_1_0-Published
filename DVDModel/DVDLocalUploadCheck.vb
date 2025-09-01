Public Class DVDLocalUploadCheck

    Private mTestList = Nothing
    Public ReadOnly Property TestList() As List(Of String)
        Get
            Return mTestList
        End Get
    End Property

    Private mValidUploadList = Nothing
    Public ReadOnly Property ValidUploadList() As List(Of String)
        Get
            If mValidUploadList Is Nothing Then ScanForUpload()
            Return mValidUploadList
        End Get
    End Property

    Private mMissingFromServerList = Nothing
    Public ReadOnly Property MissingFromServerList() As List(Of String)
        Get
            If mMissingFromServerList Is Nothing Then ScanForUpload()
            Return mMissingFromServerList
        End Get
    End Property
    Public Sub New(lst As List(Of String))

        mTestList = (From row In lst).Distinct.ToList

    End Sub

    Public Event UploadCheckItemEvent(path As String)
    Public Event UploadFoundEvent(path As String)
    Public Event UploadScanDone(flg As Boolean)

    Private mDivaArchiveLogTableAdapter = Nothing
    Public ReadOnly Property DivaArchiveLogTableAdapter() As DVDLocalDataSetTableAdapters.DivaArchiveLogTableAdapter
        Get
            If mDivaArchiveLogTableAdapter Is Nothing Then mDivaArchiveLogTableAdapter = New DVDLocalDataSetTableAdapters.DivaArchiveLogTableAdapter
            Return mDivaArchiveLogTableAdapter
        End Get
    End Property

    Private mFullDivaTableTableAdapter = Nothing
    Public ReadOnly Property FullDivaTableTableAdapter() As DVDLocalDataSetTableAdapters.FullDivaTableTableAdapter
        Get
            If mFullDivaTableTableAdapter Is Nothing Then mFullDivaTableTableAdapter = New DVDLocalDataSetTableAdapters.FullDivaTableTableAdapter
            Return mFullDivaTableTableAdapter
        End Get
    End Property

    Public Function SingleUploadTest(path As String) As Boolean

        SingleUploadTest = False
        If System.IO.Directory.Exists(path) Then
            Dim tmp = New DivaExperModel.DivaExperInfo(path)
            If tmp.UserAssignedFlag Then
                Dim dblist = DivaArchiveLogTableAdapter.GetDataByUserRun(tmp.NciUser, tmp.Rxxxxx)
                If Not dblist.Count = 0 Then
                    SingleUploadTest = True
                    RaiseEvent UploadFoundEvent(path)
                Else
                    Dim fdlist = FullDivaTableTableAdapter.GetDataByUserRun(tmp.NciUser, tmp.Rxxxxx)
                    If Not fdlist.Count = 0 Then
                        SingleUploadTest = True
                        RaiseEvent UploadFoundEvent(path)
                    End If
                End If
            End If
        End If

    End Function

    Public Sub ScanForUpload()

        mMissingFromServerList = New List(Of String)
        mValidUploadList = New List(Of String)
        For Each item In TestList
            RaiseEvent UploadCheckItemEvent(item)
            If SingleUploadTest(item) Then
                mValidUploadList.add(item)
            Else
                mMissingFromServerList.add(item)
            End If

        Next
        RaiseEvent UploadScanDone(Not mValidUploadList.count = 0)

    End Sub

End Class
