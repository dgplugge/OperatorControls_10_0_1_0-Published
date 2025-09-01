Public Class IsilonFcsRunServerScan

    Private mFcsRunPathList = Nothing
    Public ReadOnly Property FcsRunPathList() As List(Of String)
        Get
            Return mFcsRunPathList
        End Get
    End Property

    Private mFcsRunServerRoot = "\\nci-02115264.nci.nih.gov\FCS Runs\FCSRun"
    Public ReadOnly Property FcsRunServerRoot() As String
        Get
            Return mFcsRunServerRoot
        End Get
    End Property

    Public Sub New(path As String)

        mFcsRunServerRoot = path

    End Sub

    Public Sub New()



    End Sub

    Private mFcsRunScanThread As Threading.Thread
    Public ReadOnly Property FcsRunScanThread As Threading.Thread
        Get
            Return mFcsRunScanThread
        End Get
    End Property

    ' dgp rev 8/31/2010 
    Public Sub LaunchScanThread()

        mFcsRunScanThread = New Threading.Thread(New Threading.ThreadStart(AddressOf ScanFcsRunThread))
        mFcsRunScanThread.Name = "FcsRun Scanner"
        mFcsRunScanThread.Start()

    End Sub

    Private mYearList As List(Of String)
    Public ReadOnly Property YearList As List(Of String)
        Get
            Return mYearList
        End Get
    End Property

    Private mDateList As List(Of String)
    Public ReadOnly Property DateList As List(Of String)
        Get
            Return mDateList
        End Get
    End Property

    Private mMachineList As List(Of String)
    Public ReadOnly Property MachineList As List(Of String)
        Get
            Return mMachineList
        End Get
    End Property

    Private mUserList As List(Of String)
    Public ReadOnly Property UserList As List(Of String)
        Get
            Return mUserList
        End Get
    End Property

    Private mRunList As List(Of String)
    Public ReadOnly Property RunList As List(Of String)
        Get
            Return mRunList
        End Get
    End Property

    Private mFullPathList As List(Of String)
    Public ReadOnly Property FullPathList As List(Of String)
        Get
            Return mFullPathList
        End Get
    End Property

    Public Event FcsRunFound(path As String)
    Public Event FcsRunScanDone(cnt As Integer)
    Private Sub ScanFcsRunThread()

        mMachineList = New List(Of String)
        mYearList = New List(Of String)
        mDateList = New List(Of String)
        mUserList = New List(Of String)
        mRunList = New List(Of String)
        mFullPathList = New List(Of String)

        For Each MachinePath In System.IO.Directory.GetDirectories(FcsRunServerRoot)
            Dim CurrentMachine = System.IO.Path.GetFileNameWithoutExtension(MachinePath)
            If Not MachineList.Contains(CurrentMachine) Then mMachineList.Add(CurrentMachine)
            For Each YearPath In System.IO.Directory.GetDirectories(MachinePath)
                Dim CurrentYear = System.IO.Path.GetFileNameWithoutExtension(YearPath)
                'If CurrentYear = "2021" Then
                If Not YearList.Contains(CurrentYear) Then mYearList.Add(CurrentYear)
                For Each DatePath In System.IO.Directory.GetDirectories(YearPath)
                    Dim CurrentDate = System.IO.Path.GetFileNameWithoutExtension(DatePath)
                    If Not DateList.Contains(CurrentDate) Then mDateList.Add(CurrentDate)
                    For Each UserPath In System.IO.Directory.GetDirectories(DatePath)
                        Dim CurrentUser = System.IO.Path.GetFileNameWithoutExtension(UserPath)
                        If Not UserList.Contains(CurrentUser) Then mUserList.Add(CurrentUser)
                        For Each RunPath In System.IO.Directory.GetDirectories(UserPath)
                            Dim CurrentRun = System.IO.Path.GetFileNameWithoutExtension(RunPath)
                            If Not RunList.Contains(CurrentRun) Then mRunList.Add(CurrentRun)
                            mFullPathList.Add(RunPath)
                            RaiseEvent FcsRunFound(RunPath)
                        Next
                    Next
                Next
                'End If
            Next
        Next

        RaiseEvent FcsRunScanDone(mFullPathList.Count)

    End Sub



End Class
