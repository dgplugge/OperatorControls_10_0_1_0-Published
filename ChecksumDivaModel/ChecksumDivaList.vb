Public Class ChecksumDivaList

    Private mCurrentChecksumTableState As TypeLibrary.ChecksumTableTypes.ChecksumTableState
    Public ReadOnly Property CurrentChecksumTableState() As TypeLibrary.ChecksumTableTypes.ChecksumTableState
        Get
            Return mCurrentChecksumTableState
        End Get
    End Property

    Public Sub New(state As TypeLibrary.ChecksumTableTypes.ChecksumTableState)

        mCurrentChecksumTableState = state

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

    Private Sub RetrieveList()

        mChecksumList = New List(Of String)
        Select Case CurrentChecksumTableState
            Case TypeLibrary.ChecksumTableTypes.ChecksumTableState.LocalServerDivaInfo
                mChecksumList = (From row In LocalServerDivaInfoTableAdapter.GetData
                                 Where Not row.IsCheckSumNull
                                 Select row.CheckSum Distinct).ToList
            Case TypeLibrary.ChecksumTableTypes.ChecksumTableState.FullDivaTable
            Case TypeLibrary.ChecksumTableTypes.ChecksumTableState.UNCDivaPathTable
            Case TypeLibrary.ChecksumTableTypes.ChecksumTableState.DivaUserPaths
            Case TypeLibrary.ChecksumTableTypes.ChecksumTableState.IsilonTransferLog
                mChecksumList = (From row In IsilonTransferLogTableAdapter.GetData
                                 Where Not row.IsTransferChecksumNull
                                 Select row.TransferChecksum Distinct).ToList
            Case TypeLibrary.ChecksumTableTypes.ChecksumTableState.FCSRunLocation
                mChecksumList = (From row In FCSRunLocationTableAdapter.GetData
                                 Select row.Checksum Distinct).ToList
            Case TypeLibrary.ChecksumTableTypes.ChecksumTableState.DivaArchiveLog
                mChecksumList = (From row In DivaArchiveLogTableAdapter.GetData
                                 Select row.CheckSum Distinct).ToList
        End Select

    End Sub

    Private mChecksumList = Nothing
    Public ReadOnly Property ChecksumList() As List(Of String)
        Get
            If mChecksumList Is Nothing Then RetrieveList()
            Return mChecksumList
        End Get
    End Property

End Class
