Imports System.Threading

Public Class ServerVerify

    Private mUniqueName As String
    Private mLocalFCSPath As String
    Public ReadOnly Property LocalFCSPath As String
        Get
            Return mLocalFCSPath
        End Get
    End Property

    Private mValidRun As Boolean
    Private mSourceRun As FCSRun
    Public ReadOnly Property SourceRun As FCSRun
        Get
            Return mSourceRun
        End Get
    End Property

    Public Sub New(path As String)

        mLocalFCSPath = path
        mSourceRun = New FCSRun(mLocalFCSPath)
        mValidRun = mSourceRun.Valid_Run

    End Sub

    Private Sub ScanDone(flag As Boolean)

        RaiseEvent VerifyDoneEvent(flag)

    End Sub

    ' xyzzy use database, not server scan

    'Private mExistingDataList = Nothing
    'Public ReadOnly Property ExistingDataList As ArrayList
    '    Get
    '        If mExistingDataList Is Nothing Then mExistingDataList = ServerScan(SourceRun.Unique_Prefix)
    '        Return mExistingDataList
    '    End Get
    'End Property

    '' xyzzy use database, not server scan
    'Private Shared Function ServerScan(UniqueName As String) As ArrayList

    '    ServerScan = New ArrayList
    '    If (FCSUpload.UploadRootExists) Then
    '        Dim User
    '        For Each User In System.IO.Directory.GetDirectories(FCSUpload.UploadRoot)
    '            If Not System.IO.Directory.GetDirectories(User, String.Format("{0}*", UniqueName)).Length = 0 Then
    '                Dim run
    '                For Each run In System.IO.Directory.GetDirectories(User, String.Format("{0}*", UniqueName))
    '                    ServerScan.Add(run)
    '                Next
    '            End If
    '        Next
    '    End If

    'End Function

    Private mVerifyCount As Integer
    Private mVerifyIndex As Integer

    Private Sub VerifyProgress(idx As Integer, total As Integer)

        RaiseEvent VerifyEvent(idx, total)

    End Sub

    Public Delegate Sub VerifyEventHandler(ByVal Idx As Integer, Total As Integer)
    Public Event VerifyEvent As VerifyEventHandler

    Public Delegate Sub VerifyDoneEventHandler(flag As Boolean)
    Public Event VerifyDoneEvent As VerifyDoneEventHandler

    Private mVerifyTargetPath
    Public ReadOnly Property VerifyTargetPath As String
        Get
            Return mVerifyTargetPath
        End Get
    End Property

    Public Sub VerifyThread(target As String)

        mVerifyTargetPath = target

        '        AddHandler VerifyDoneEvent, AddressOf ScanDone
        '       AddHandler VerifyEvent, AddressOf VerifyProgress

        Dim objThread As New Thread(New ThreadStart(AddressOf VerifyTarget))
        objThread.Name = "Verify FCS Transfer"
        objThread.Start()

    End Sub

    Public Sub CompareEvent(idx As Integer, total As Integer)

        RaiseEvent VerifyEvent(idx, total)

    End Sub

    Private Sub CompareDone(flag As Boolean)

        RaiseEvent VerifyDoneEvent(flag)

    End Sub

    ' dgp rev 6/14/2013
    Public Function VerifyTarget() As Boolean

        VerifyTarget = False
        AddHandler FcsCompareRunsByChecksum.CompareDone, AddressOf CompareDone
        If (System.IO.Directory.Exists(VerifyTargetPath)) Then
            AddHandler FcsCompareRunsByChecksum.CompareEvent, AddressOf CompareEvent
            Return FcsCompareRunsByChecksum.CompareRuns(LocalFCSPath, VerifyTargetPath)
        Else
            CompareDone(False)
        End If

    End Function

    ' dgp rev 6/14/2013
    Public Function VerifyTransfer(target As String) As Boolean

        VerifyTransfer = False
        If (Not System.IO.Directory.Exists(target)) Then Exit Function

        AddHandler FcsCompareRunsByChecksum.CompareEvent, AddressOf CompareEvent
        AddHandler FcsCompareRunsByChecksum.CompareDone, AddressOf CompareDone
        Return FcsCompareRunsByChecksum.CompareRuns(New FCSRun(LocalFCSPath), New FCSRun(target))

    End Function

End Class
