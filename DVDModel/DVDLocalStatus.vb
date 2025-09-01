Public Class DVDLocalStatus

    Private mDVDLocalPath As String
    Public ReadOnly Property DVDLocalPath() As String
        Get
            Return mDVDLocalPath
        End Get
    End Property
    Public Sub New(path As String)

        mDVDLocalPath = path

    End Sub

    Private mDivaArchiveLogTableAdapter = Nothing
    Public ReadOnly Property DivaArchiveLogTableAdapter() As DVDLocalDataSetTableAdapters.DivaArchiveLogTableAdapter
        Get
            If mDivaArchiveLogTableAdapter Is Nothing Then mDivaArchiveLogTableAdapter = New DVDLocalDataSetTableAdapters.DivaArchiveLogTableAdapter
            Return mDivaArchiveLogTableAdapter
        End Get
    End Property

    Private Sub CheckStatus()

        mDVDLocalReadyFlag = False
        Dim tmp = New DivaExperModel.DivaXmlApi(DVDLocalPath)
        If tmp.AssignedNCIFlag Then
            mDVDLocalReadyFlag = True
            Dim results = DivaArchiveLogTableAdapter.GetDataByUserRun(tmp.NciUser, tmp.Rxxxxx)
            If Not results.Count = 0 Then mDVDLocalReadyFlag = True
        End If

    End Sub

    Private mDVDLocalReadyFlag = Nothing
    Public ReadOnly Property DVDLocalReadyFlag() As Boolean
        Get
            If mDVDLocalReadyFlag Is Nothing Then CheckStatus
            Return mDVDLocalReadyFlag
        End Get
    End Property

End Class
