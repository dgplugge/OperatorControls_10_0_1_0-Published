Public Class DVDLocalScanAnalysis

    Private mDVDScanList As List(Of String) = New List(Of String)
    Public ReadOnly Property DVDScanList() As List(Of String)
        Get
            Return mDVDScanList
        End Get
    End Property

    Public Sub New(lst As List(Of String))

        mDVDScanList = lst
        mScanFlag = True

    End Sub

    Private mDVDLocalDivaTableTableAdapter = Nothing
    Public ReadOnly Property DVDLocalDivaTableTableAdapter() As DVDLocalDataSetTableAdapters.DVDLocalDivaTableTableAdapter
        Get
            If mDVDLocalDivaTableTableAdapter Is Nothing Then mDVDLocalDivaTableTableAdapter = New DVDLocalDataSetTableAdapters.DVDLocalDivaTableTableAdapter
            Return mDVDLocalDivaTableTableAdapter
        End Get
    End Property

    Private mComputer As String = Environment.MachineName
    Public ReadOnly Property Computer() As String
        Get
            Return mComputer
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


    Private Shared mScanFlag As Boolean = False
    Public Shared ReadOnly Property ScanFlag As Boolean
        Get
            Return mScanFlag
        End Get
    End Property

End Class
