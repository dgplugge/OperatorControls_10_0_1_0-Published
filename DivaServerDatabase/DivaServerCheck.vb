Public Class DivaServerCheck

    Private mNihUser = Nothing
    Public ReadOnly Property NihUser() As String
        Get
            Return mNihUser
        End Get
    End Property

    Private mRxxxxx = Nothing
    Public ReadOnly Property Rxxxxx() As String
        Get
            Return mRxxxxx
        End Get
    End Property

    Private mDivaArchiveLogTableAdapter = Nothing
    Public ReadOnly Property DivaArchiveLogTableAdapter() As DivaServerDataSetTableAdapters.DivaArchiveLogTableAdapter
        Get
            If mDivaArchiveLogTableAdapter Is Nothing Then mDivaArchiveLogTableAdapter = New DivaServerDataSetTableAdapters.DivaArchiveLogTableAdapter
            Return mDivaArchiveLogTableAdapter
        End Get
    End Property

    Private mDivaServerPathList = Nothing
    Public ReadOnly Property DivaServerPathList() As List(Of String)
        Get
            If mDivaServerPathList Is Nothing Then RetrievePathList()
            Return mDivaServerPathList
        End Get
    End Property

    Private mDivaUploadedFlag = Nothing
    Public ReadOnly Property DivaUploadedFlag() As Boolean
        Get
            If mDivaUploadedFlag Is Nothing Then RetrievePathList()
            Return mDivaUploadedFlag
        End Get
    End Property

    Private Sub RetrievePathList()

        Try
            Dim rows = DivaArchiveLogTableAdapter.GetDataByUserRun(NihUser, Rxxxxx)
            mDivaServerPathList = (From row In rows Select row.ServerPath.Trim).ToList
            mDivaUploadedFlag = Not mDivaServerPathList.Count = 0
        Catch ex As Exception
            mDivaServerPathList = New List(Of String)
            mDivaUploadedFlag = False
        End Try

    End Sub

    Public Sub New(user As String, run As String)

        mNihUser = user
        mRxxxxx = run

    End Sub

End Class
