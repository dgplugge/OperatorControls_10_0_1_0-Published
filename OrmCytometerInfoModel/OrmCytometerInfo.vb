Public Class OrmCytometerInfo

    Private mCytometerInfoTableAdapter = Nothing
    Public ReadOnly Property CytometerInfoTableAdapter() As ReserveCytometerDataSetTableAdapters.CytometerInfoTableAdapter
        Get
            If mCytometerInfoTableAdapter Is Nothing Then mCytometerInfoTableAdapter = New ReserveCytometerDataSetTableAdapters.CytometerInfoTableAdapter
            Return mCytometerInfoTableAdapter
        End Get
    End Property

    Private mActiveReservedRunsTableAdapter = Nothing
    Public ReadOnly Property ActiveReservedRunsTableAdapter() As ReserveCytometerDataSetTableAdapters.ActiveReservedRunsTableAdapter
        Get
            If mActiveReservedRunsTableAdapter Is Nothing Then mActiveReservedRunsTableAdapter = New ReserveCytometerDataSetTableAdapters.ActiveReservedRunsTableAdapter
            Return mActiveReservedRunsTableAdapter
        End Get
    End Property


    Private mActiveReservedRuns As ReserveCytometerDataSet.ActiveReservedRunsDataTable
    Public Property ActiveReservedRuns() As ReserveCytometerDataSet.ActiveReservedRunsDataTable
        Get
            Return mActiveReservedRuns
        End Get
        Set(ByVal value As ReserveCytometerDataSet.ActiveReservedRunsDataTable)
            mActiveReservedRuns = value
        End Set
    End Property

    Private mCytometerInfoList As List(Of CytometerInfo)
    Public Property CytometerInfoList() As List(Of CytometerInfo)
        Get
            Return mCytometerInfoList
        End Get
        Set(ByVal value As List(Of CytometerInfo))
            mCytometerInfoList = value
        End Set
    End Property

    Private mCytoNameList = Nothing
    Public ReadOnly Property CytoNameList() As List(Of String)
        Get
            If mCytoNameList Is Nothing Then
                mCytoNameList = New List(Of String)
                Dim cyto = (From cyt In CytometerInfoList Select (cyt.CytometerName)).ToList
                Dim serial = (From cyt In CytometerInfoList Select (cyt.CytometerSerial)).ToList
                For idx = 0 To cyto.Count - 1
                    mCytoNameList.add(String.Format("{0} - {1}", cyto(idx), serial(idx)))
                Next
            End If
            Return mCytoNameList
        End Get
    End Property

    Public Sub New()

        ActiveReservedRuns = New ReserveCytometerDataSet.ActiveReservedRunsDataTable

        Dim FcsRunsWatcherTableRows = CytometerInfoTableAdapter.GetDataByCytometer
        '        Dim FcsRunsWatcherTablePathList = (From row In FcsRunsWatcherTableRows Select row.CytometerId, row.CytometerSerial, row.CytometerName, row.CytometerLocation, row.CytometerDescription, row.ItemArray).ToList
        CytometerInfoList = (From row In FcsRunsWatcherTableRows
                             Select New CytometerInfo(row.CytometerId, row.CytometerName, row.CytometerSerial, row.CytometerDescription, row.CytometerLocation)).ToList

    End Sub

End Class
