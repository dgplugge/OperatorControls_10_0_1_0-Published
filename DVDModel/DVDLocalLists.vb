Public Class DVDLocalLists

    Private mDVDLocalDivaTableTableAdapter = Nothing
    Public ReadOnly Property DVDLocalDivaTableTableAdapter() As DVDLocalDataSetTableAdapters.DVDLocalDivaTableTableAdapter
        Get
            If mDVDLocalDivaTableTableAdapter Is Nothing Then mDVDLocalDivaTableTableAdapter = New DVDLocalDataSetTableAdapters.DVDLocalDivaTableTableAdapter
            Return mDVDLocalDivaTableTableAdapter
        End Get
    End Property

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
    Public Sub ScanUploadedRun()

        mDVDUploadedRunList = New List(Of String)
        For Each item In DVDScanList
            If System.IO.Directory.Exists(item) Then
                Dim tmp = New DivaExperModel.DivaExperInfo(item)
                Dim dblist = DivaArchiveLogTableAdapter.GetDataByUserRun(tmp.NciUser, tmp.Rxxxxx)
                If Not dblist.Count = 0 Then
                    mDVDUploadedRunList.add(item)
                Else
                    Dim fdlist = FullDivaTableTableAdapter.GetDataByUserRun(tmp.NciUser, tmp.Rxxxxx)
                    If Not fdlist.Count = 0 Then
                        mDVDUploadedRunList.add(item)
                    End If
                End If
            End If
        Next

    End Sub

    Private mDVDUploadedRunList = Nothing
    Public ReadOnly Property DVDUploadedRunList() As List(Of String)
        Get
            If mDVDUploadedRunList Is Nothing Then ScanUploadedRun()
            Return mDVDUploadedRunList
        End Get
    End Property

    Private mDVDScanList = Nothing
    Public ReadOnly Property DVDScanList() As List(Of String)
        Get
            Return mDVDScanList
        End Get
    End Property

    Public Sub New(lst As List(Of String))

        mDVDScanList.lst
        mScanFlag = True

    End Sub

    Private Shared mScanFlag As Boolean = False
    Public Shared ReadOnly Property ScanFlag As Boolean
        Get
            Return mScanFlag
        End Get
    End Property



    Private mDVDAssignedUserList = Nothing
    Public ReadOnly Property DVDAssignedUserList() As List(Of String)
        Get
            If mDVDAssignedUserList Is Nothing Then ScanAssignedUsers()
            Return mDVDAssignedUserList
        End Get
    End Property


    Public Sub ScanAssignedUsers()

        mDVDAssignedUserList = New List(Of String)
        For Each item In DVDScanList
            If System.IO.Directory.Exists(item) Then
                Dim tmp = New DivaExperModel.DivaExperInfo(item)
                If tmp.UserAssignedFlag Then mDVDAssignedUserList.add(item)
            End If
        Next

    End Sub

    Private Sub GetDVDData()

        mDVDActiveList = New List(Of String)
        For idx = 0 To DBUnRecordList.Count - 1
            If System.IO.Directory.Exists(DBUnRecordList(idx)) Then
                Dim tmp = New DivaExperModel.DivaExperInfo(DBUnRecordList(idx))
                If tmp.UserAssignedFlag Then
                    Dim dblist = DivaArchiveLogTableAdapter.GetDataByUserRun(tmp.NciUser, tmp.Rxxxxx)
                    If Not dblist.Count = 0 Then
                        Dim fdlist = FullDivaTableTableAdapter.GetDataByUserRun(tmp.NciUser, tmp.Rxxxxx)
                        If Not fdlist.Count = 0 Then
                            mDVDActiveList.add(DBUnRecordList(idx))
                        End If
                    End If
                End If
            End If
        Next

    End Sub

    Private mComputer As String = Environment.MachineName
    Public ReadOnly Property Computer() As String
        Get
            Return mComputer
        End Get
    End Property

    Private mDVDlocalDBTargetList = Nothing
    Public ReadOnly Property DVDlocalDBTargetList() As List(Of String)
        Get
            If mDVDlocalDBTargetList Is Nothing Then
                Dim rows = DVDLocalDivaTableTableAdapter.GetDataByDateOrder(Computer)
                mDVDlocalDBTargetList = (From row In rows Select row.DVDPath).ToList
            End If
            Return mDVDlocalDBTargetList
        End Get
    End Property

    Private mDVDlocalDBList = Nothing
    Public ReadOnly Property DVDlocalDBList() As List(Of String)
        Get
            If mDVDlocalDBList Is Nothing Then
                Dim rows = DVDLocalDivaTableTableAdapter.GetDataByDateOrder(Computer)
                mDVDlocalDBList = (From row In rows Select row.LocalDivaPath).ToList
            End If
            Return mDVDlocalDBList
        End Get
    End Property

    Private mDBDivaMissingOnline = Nothing
    Public ReadOnly Property DBDivaMissingOnline() As List(Of String)
        Get
            If mDBDivaMissingOnline Is Nothing Then
                mDBDivaMissingOnline = New List(Of String)
                For Each item In DVDlocalDBList
                    If Not System.IO.Directory.Exists(item) Then mDBDivaMissingOnline.add(item)
                Next
            End If
            Return mDBDivaMissingOnline
        End Get
    End Property


    Private mDVDActiveList = Nothing
    Public ReadOnly Property DVDActiveList() As List(Of String)
        Get
            If mDVDActiveList Is Nothing Then GetDVDData()
            Return mDVDActiveList
        End Get
    End Property


    Private mDVDTargetPathList = Nothing
    Public ReadOnly Property DVDTargetPathList() As List(Of String)
        Get
            If mDVDTargetPathList Is Nothing Then GetDVDData()
            Return mDVDTargetPathList
        End Get
    End Property

    Private mDBUnRecordList = Nothing
    Public ReadOnly Property DBUnRecordList() As List(Of String)
        Get
            If mDBUnRecordList Is Nothing Then
                mDBUnRecordList = DVDScanList.Except(DVDlocalDBList).ToList
            End If
            Return mDBUnRecordList
        End Get
    End Property

    Private mDBReadyList = Nothing
    Public ReadOnly Property DBReadyList() As List(Of String)
        Get
            If mDBReadyList Is Nothing Then
                mDBReadyList = New List(Of String)
                For Each item In DBUnRecordList
                    Dim tmp = New DVDLocalStatus(item)
                    If tmp.DVDLocalReadyFlag Then mDBReadyList.add(item)
                Next
            End If
            Return mDBReadyList
        End Get
    End Property



    Private mDVDRecordPathList = Nothing
    Public ReadOnly Property DVDRecordPathList() As List(Of String)
        Get
            If mDVDRecordPathList Is Nothing Then GetDVDData()
            Return mDVDRecordPathList
        End Get
    End Property



End Class
