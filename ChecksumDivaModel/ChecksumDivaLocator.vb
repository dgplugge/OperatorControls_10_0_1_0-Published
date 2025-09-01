Public Class ChecksumDivaLocator

    Private mChecksum As String
    Public ReadOnly Property Checksum() As String
        Get
            Return mChecksum
        End Get
    End Property

    Public Sub New(chk As String)

        mChecksum = chk

    End Sub

    Private mLocalServerDivaInfoTableAdapter = Nothing
    Public ReadOnly Property LocalServerDivaInfoTableAdapter() As ChecksumDivaDatabase.ChecksumDivaDataSetTableAdapters.LocalServerDivaInfoTableAdapter
        Get
            If mLocalServerDivaInfoTableAdapter Is Nothing Then mLocalServerDivaInfoTableAdapter = New ChecksumDivaDatabase.ChecksumDivaDataSetTableAdapters.LocalServerDivaInfoTableAdapter
            Return mLocalServerDivaInfoTableAdapter
        End Get
    End Property

    Private mIsilonTransferLogTableAdapter = Nothing
    Public ReadOnly Property IsilonTransferLogTableAdapter() As ChecksumDivaDatabase.ChecksumDivaDataSetTableAdapters.IsilonTransferLogTableAdapter
        Get
            If mIsilonTransferLogTableAdapter Is Nothing Then mIsilonTransferLogTableAdapter = New ChecksumDivaDatabase.ChecksumDivaDataSetTableAdapters.IsilonTransferLogTableAdapter
            Return mIsilonTransferLogTableAdapter
        End Get
    End Property

    Private mFCSRunLocationTableAdapter = Nothing
    Public ReadOnly Property FCSRunLocationTableAdapter() As ChecksumDivaDatabase.ChecksumDivaDataSetTableAdapters.FCSRunLocationTableAdapter
        Get
            If mFCSRunLocationTableAdapter Is Nothing Then mFCSRunLocationTableAdapter = New ChecksumDivaDatabase.ChecksumDivaDataSetTableAdapters.FCSRunLocationTableAdapter
            Return mFCSRunLocationTableAdapter
        End Get
    End Property

    Private mDivaArchiveLogTableAdapter = Nothing
    Public ReadOnly Property DivaArchiveLogTableAdapter() As ChecksumDivaDatabase.ChecksumDivaDataSetTableAdapters.DivaArchiveLogTableAdapter
        Get
            If mDivaArchiveLogTableAdapter Is Nothing Then mDivaArchiveLogTableAdapter = New ChecksumDivaDatabase.ChecksumDivaDataSetTableAdapters.DivaArchiveLogTableAdapter
            Return mDivaArchiveLogTableAdapter
        End Get
    End Property

    Private mTableMatches As List(Of Boolean)
    Public ReadOnly Property TableMatches() As List(Of Boolean)
        Get
            Return mTableMatches
        End Get
    End Property

    Private Sub QueryPathsInDatabase()

        mPathMatches = New List(Of String)

        Dim info = (From row In LocalServerDivaInfoTableAdapter.GetDataByCheckSum(Checksum) Select row.LocalServerPath).ToList
        If info.Count = 0 Then
            mPathMatches.Add("Not in LocalServerDivaInfo")
        Else
            mPathMatches.Add(info(0))
        End If
        Dim info2 = (From row In IsilonTransferLogTableAdapter.GetDataByChecksum(Checksum) Select row.IsilonPath).ToList
        If info2.Count = 0 Then
            mPathMatches.Add("Not in IsilonTransferLog")
        Else
            mPathMatches.Add(info2(0))
        End If
        Dim info3 = (From row In FCSRunLocationTableAdapter.GetDataByChecksum(Checksum) Select row.Path).ToList
        If info3.Count = 0 Then
            mPathMatches.Add("Not in FCSRunLocation")
        Else
            mPathMatches.Add(info3(0))
        End If
        Dim info4 = (From row In DivaArchiveLogTableAdapter.GetDataByChecksum(Checksum) Select row.ServerPath).ToList
        If info4.Count = 0 Then
            mPathMatches.Add("Not in DivaArchiveLog")
        Else
            mPathMatches.Add(info4(0))
        End If


    End Sub

    Private mPathMatches As List(Of String)
    Public ReadOnly Property PathMatches() As List(Of String)
        Get
            If mPathMatches Is Nothing Then QueryPathsInDatabase()
            Return mPathMatches
        End Get
    End Property

End Class
