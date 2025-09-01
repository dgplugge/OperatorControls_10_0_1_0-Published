Public Class UploadCheckDB

    Private mChecksum
    Public ReadOnly Property Checksum() As String
        Get
            Return mChecksum
        End Get

    End Property

    Public Sub New(chk As String)

        mChecksum = chk

    End Sub

    Private mFcsUploadLogTableAdapter = Nothing
    Public ReadOnly Property FcsUploadLogTableAdapter() As UploadDataSetTableAdapters.FcsUploadLogTableAdapter
        Get
            If mFcsUploadLogTableAdapter Is Nothing Then mFcsUploadLogTableAdapter = New UploadDataSetTableAdapters.FcsUploadLogTableAdapter
            Return mFcsUploadLogTableAdapter
        End Get
    End Property

    Private mIsilonTransferLogTableAdapter = Nothing
    Public ReadOnly Property IsilonTransferLogTableAdapter() As UploadDataSetTableAdapters.IsilonTransferLogTableAdapter
        Get
            If mIsilonTransferLogTableAdapter Is Nothing Then mIsilonTransferLogTableAdapter = New UploadDataSetTableAdapters.IsilonTransferLogTableAdapter
            Return mIsilonTransferLogTableAdapter
        End Get
    End Property

    Private mMatchList = Nothing
    Public ReadOnly Property MatchList() As List(Of ChecksumUserRunInfo)
        Get
            If mMatchList Is Nothing Then CheckForUpload()
            Return mMatchList
        End Get

    End Property


    Private Sub CheckForUpload()

        mIsUploaded = False
        If Checksum = "" Then Exit Sub
        Dim rows = FcsUploadLogTableAdapter.GetDataByCheckSum(Checksum)
        If Not rows.Count = 0 Then
            mMatchList = (From row In rows Select New ChecksumUserRunInfo(Checksum, row.NihUser, row.Rxxxxx, row.ServerPath)).ToList
            mIsUploaded = True
            'Else
            '    Dim rowsiso = IsilonTransferLogTableAdapter.GetDataByChecksum(Checksum)
            '    If Not rowsiso.Count = 0 Then
            '        mMatchList = (From rowiso In rowsiso Select New ChecksumUserRunInfo(Checksum, rowiso.NciUser, rowiso.Rxxxxx, rowiso.IsilonPath)).ToList
            '        mIsUploaded = True
            '    End If
        End If


    End Sub

    Private mIsUploaded = Nothing
    Public ReadOnly Property IsUploaded() As Boolean
        Get
            If mIsUploaded Is Nothing Then CheckForUpload()
            Return mIsUploaded
        End Get

    End Property


End Class
