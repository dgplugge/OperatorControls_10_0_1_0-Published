Public Class DivaRestoreYear

    Private mCurrentYear As String
    Public ReadOnly Property CurrentYear() As String
        Get
            Return mCurrentYear
        End Get
    End Property

    Public Sub New(year As String)

        mCurrentYear = year

    End Sub

    Private mDivaScanThread As Threading.Thread
    Public Property DivaScanThread() As Threading.Thread
        Get
            Return mDivaScanThread
        End Get
        Set(ByVal value As Threading.Thread)
            mDivaScanThread = value
        End Set
    End Property
    ' dgp rev 8/31/2010 
    Public Sub LaunchScanYear()

        DivaScanThread = New Threading.Thread(New Threading.ThreadStart(AddressOf LoadYearList))
        DivaScanThread.Name = "Scan Year"
        DivaScanThread.Start()

    End Sub

    Public Event ScanEvent(status As String)
    Public Event ScanYearEvent(status As String)
    Public Event ScanYearDoneEvent(cnt As Integer)

    Private mDivaRestoreByYearPathList = Nothing
    Public ReadOnly Property DivaRestoreByYearPathList() As List(Of String)
        Get
            If mDivaRestoreByYearPathList Is Nothing Then LoadYearList()
            Return mDivaRestoreByYearPathList
        End Get
    End Property

    Private mDBDivaUserPaths = Nothing
    Public ReadOnly Property DBDivaUserPaths() As DBAccessModel.DBDivaUserPaths
        Get
            If mDBDivaUserPaths Is Nothing Then LoadYearList()
            Return mDBDivaUserPaths
        End Get
    End Property

    Public Sub LoadYearList()

        mDivaRestoreByYearPathList = New List(Of String)
        mDBDivaUserPaths = New DBAccessModel.DBDivaUserPaths(CurrentYear)

        For Each root In DBDivaUserPaths.PathList
            mDivaRestoreByYearPathList.Add(root.ExperPath)
        Next

        RaiseEvent ScanYearDoneEvent(mDivaRestoreByYearPathList.Count)

    End Sub

End Class
