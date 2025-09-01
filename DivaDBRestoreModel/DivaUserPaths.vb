Public Class DivaUserPaths

    Private mCurrentYear As String
    Public ReadOnly Property CurrentYear() As String
        Get
            Return mCurrentYear
        End Get
    End Property

    Public Sub New(year As String)

        mCurrentYear = year

    End Sub

    Private mDBDivaUserPaths = Nothing
    Public ReadOnly Property DBDivaUserPaths() As DBAccessModel.DBDivaUserPaths
        Get
            If mDBDivaUserPaths Is Nothing Then LoadYearList()
            Return mDBDivaUserPaths
        End Get
    End Property

    Private mDivaRestoreByYearPathList = Nothing
    Public ReadOnly Property DivaRestoreByYearPathList() As List(Of String)
        Get
            If mDivaRestoreByYearPathList Is Nothing Then LoadYearList()
            Return mDivaRestoreByYearPathList
        End Get
    End Property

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

    Public Event ScanDateEvent(status As String)
    Public Event ScanDatesDoneEvent(cnt As Integer)

    Public Event ScanYearEvent(status As String)
    Public Event ScanYearDoneEvent(cnt As Integer)

    Private mCurrentDate = Nothing
    Public ReadOnly Property CurrentDate As String
        Get
            Return mCurrentDate
        End Get
    End Property

    Public Sub SetDate(dat As String)

        mCurrentDate = dat

    End Sub

    Public Class UserInfo

        Private mUserName = Nothing
        Public ReadOnly Property UserName As String
            Get
                Return mUserName
            End Get
        End Property

        Private mFullPath = Nothing
        Public ReadOnly Property FullPath As String
            Get
                Return mFullPath
            End Get
        End Property

        Public Sub New(path As String)

            mFullPath = path
            mUserName = System.IO.Path.GetFileNameWithoutExtension(path)

        End Sub

    End Class

    Public Class DateInfoComparer

        Implements IComparer(Of DateInfo)

        Public Function Compare(x As DateInfo, y As DateInfo) As Integer Implements IComparer(Of DateInfo).Compare
            Return New CaseInsensitiveComparer().Compare(
                         y.ExperDate, x.ExperDate)
        End Function
    End Class

    Public Class DateInfo

        Private mFullPath As String
        Public ReadOnly Property FullPath As String
            Get
                Return mFullPath
            End Get
        End Property

        Private mExperDate As String
        Public ReadOnly Property ExperDate As String
            Get
                Return mExperDate
            End Get
        End Property
        Public Sub New(path As String)

            mFullPath = path
            mExperDate = System.IO.Path.GetFileNameWithoutExtension(path)

        End Sub

    End Class

    Public Sub LoadYearList()

        mDivaRestoreByYearPathList = New List(Of String)
        mDBDivaUserPaths = New DBAccessModel.DBDivaUserPaths(CurrentYear)

        For Each root In DBDivaUserPaths.PathList
            mDivaRestoreByYearPathList.Add(root.ExperPath)
        Next

        RaiseEvent ScanYearDoneEvent(mDivaRestoreByYearPathList.Count)

    End Sub


End Class
