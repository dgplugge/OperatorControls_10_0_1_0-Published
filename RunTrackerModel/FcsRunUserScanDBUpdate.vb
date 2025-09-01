Public Class FcsRunUserScanDBUpdate


    Private mNciUser = Nothing
    Public ReadOnly Property NciUser() As String
        Get
            Return mNciUser
        End Get
    End Property

    Public Sub New(user As String)

        mNciUser = user

    End Sub

    Private mFcsRunSearchRootsList = Nothing
    Public ReadOnly Property FcsRunSearchRootsList() As RunTrackerDatabase.RunTrackerDataSetTableAdapters.FcsRunRootInfoTableAdapter
        Get
            If mFcsRunSearchRootsList Is Nothing Then mFcsRunSearchRootsList = New RunTrackerDatabase.RunTrackerDataSetTableAdapters.FcsRunRootInfoTableAdapter
            Return mFcsRunSearchRootsList
        End Get
    End Property

    Private mFullFcsRunsTableTableAdapter = Nothing
    Public ReadOnly Property FullFcsRunsTableTableAdapter() As RunTrackerDatabase.RunTrackerDataSetTableAdapters.FullFcsRunsTableTableAdapter
        Get
            If mFullFcsRunsTableTableAdapter Is Nothing Then mFullFcsRunsTableTableAdapter = New RunTrackerDatabase.RunTrackerDataSetTableAdapters.FullFcsRunsTableTableAdapter
            Return mFullFcsRunsTableTableAdapter
        End Get
    End Property


    Private mDBUserFcsRunPathList As List(Of String)
    Public ReadOnly Property DBUserFcsRunPathList() As List(Of String)
        Get
            If mDBUserFcsRunPathList Is Nothing Then RetrieveDBUserFcsRunPathList()
            Return mDBUserFcsRunPathList
        End Get
    End Property

    Private Sub RetrieveDBUserFcsRunPathList()

        Dim FullFcsRunsTableRows = FullFcsRunsTableTableAdapter.GetDataByUsername(NciUser)
        mDBUserFcsRunPathList = (From row In FullFcsRunsTableRows Select row.FcsRunPath).ToList

    End Sub

    Public Event FoundEvent(path As String)
    Public Event ScanDoneEvent(cnt As Integer)


    Private mFcsRunScanThread As Threading.Thread
    Public ReadOnly Property FcsRunScanThread As Threading.Thread
        Get
            Return mFcsRunScanThread
        End Get
    End Property


    ' dgp rev 8/31/2010 
    Public Sub LaunchScanFcsRuns()

        mFcsRunScanThread = New Threading.Thread(New Threading.ThreadStart(AddressOf FcsRunUserScan))
        mFcsRunScanThread.Name = "Reserve Scanner"
        mFcsRunScanThread.Start()

    End Sub

    Private mActiveRoots = Nothing
    Public ReadOnly Property ActiveRoots() As List(Of String)
        Get
            If mActiveRoots Is Nothing Then
                Dim roots = FcsRunSearchRootsList.GetDataBySearchFlowServer()
                Dim rootpaths = (From row In roots Select row.FcsRunRootPath).ToList.Distinct.ToList
                mActiveRoots = New List(Of String)
                For Each root In rootpaths
                    mActiveRoots.Add(System.IO.Path.Combine(root, NciUser.Trim))
                Next
                'mActiveRoots.Add(String.Format("\\NCI-02041777.nci.nih.gov\FcsRuns\FcsRun\{0}", NciUser.Trim))
                'mActiveRoots.Add(String.Format("\\NCI-02115264.nci.nih.gov\FCS Runs\FcsRun\{0}", NciUser.Trim))
            End If
            Return mActiveRoots
        End Get
    End Property

    Private mFreshScanUserReservedPathList As List(Of String) = New List(Of String)
    Public Property FreshScanUserReservedPathList() As List(Of String)
        Get
            Return mFreshScanUserReservedPathList
        End Get
        Set(ByVal value As List(Of String))
            mFreshScanUserReservedPathList = value
        End Set
    End Property

    Private mFreshScanFcsRunUserPathList As List(Of String)
    Public Property FreshScanFcsRunUserPathList() As List(Of String)
        Get
            Return mFreshScanFcsRunUserPathList
        End Get
        Set(ByVal value As List(Of String))
            mFreshScanFcsRunUserPathList = value
        End Set
    End Property

    Public Sub FcsRunUserScan()

        mFreshScanUserReservedPathList = New List(Of String)
        mFreshScanFcsRunUserPathList = New List(Of String)
        For Each root In ActiveRoots
            If System.IO.Directory.Exists(root) Then
                For Each run In System.IO.Directory.GetDirectories(root)
                    RaiseEvent FoundEvent(run)
                    If run.ToLower.Contains("reserved") Then
                        mFreshScanUserReservedPathList.Add(run)
                    Else
                        mFreshScanFcsRunUserPathList.Add(run)
                    End If
                Next
            End If
        Next

        RaiseEvent ScanDoneEvent(mFreshScanFcsRunUserPathList.Count)

    End Sub

    Private mNewSortedUserRuns = Nothing
    Public ReadOnly Property NewSortedUserRuns() As List(Of String)
        Get
            If mNewSortedUserRuns Is Nothing Then NewSort()
            Return mNewSortedUserRuns
        End Get
    End Property

    Private mSortRunList = Nothing
    Public ReadOnly Property SortRunList() As List(Of String)
        Get
            If mSortRunList Is Nothing Then
                mSortRunList = FreshScanFcsRunUserPathList.Where(
                                    Function(x, RunNum) Long.TryParse(x.Substring(x.Length - 5), RunNum) And x.Substring(x.Length - 6, 1).ToLower.Equals("r") And
                                    Not x.ToLower.Contains("reserved")).
                                    OrderByDescending(Function(runname) runname.Substring(runname.Length - 5)).Take(10).
                                    Select(Function(x) System.IO.Path.GetFileNameWithoutExtension(x)).ToList
            End If
            Return mSortRunList
        End Get
    End Property

    Private Sub NewSort()

        Dim newsorted = SortRunList
        mNewSortedUserRuns = (From row In newsorted Select row).ToList.Distinct.ToList

    End Sub

End Class
