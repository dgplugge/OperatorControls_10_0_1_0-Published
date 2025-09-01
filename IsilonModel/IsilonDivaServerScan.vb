Public Class IsilonDivaServerScan

    Private mExperimentPathList = Nothing
    Public ReadOnly Property ExperimentPathList() As List(Of String)
        Get
            Return mExperimentPathList
        End Get
    End Property


    Private mExperimentServerRoot = "\\nci-02041777.nci.nih.gov\Experiments\Experiments"
    'Private mExperimentServerRoot = IsilonConfig.ExperimentServerRoot
    Public Property ExperimentServerRoot() As String
        Get
            Return mExperimentServerRoot
        End Get
        Set(value As String)
            mExperimentServerRoot = value
        End Set
    End Property

    Private mCurrentUser As String
    Public Property CurrentUser() As String
        Get
            Return mCurrentUser
        End Get
        Set(ByVal value As String)
            mCurrentUser = value
        End Set
    End Property
    Public Sub New(path As String)

        mCurrentUser = path

    End Sub

    Public Sub New()



    End Sub

    Private mDivaScanThread As Threading.Thread
    Public ReadOnly Property DivaScanThread As Threading.Thread
        Get
            Return mDivaScanThread
        End Get
    End Property

    ' dgp rev 8/31/2010 
    Public Sub LaunchScanThread()

        mDivaScanThread = New Threading.Thread(New Threading.ThreadStart(AddressOf ScanDivaThread))
        mDivaScanThread.Name = "Diva Scanner"
        mDivaScanThread.Start()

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

    Private mFullUsernameList As List(Of String)
    Public ReadOnly Property FullUsernameList As List(Of String)
        Get
            Return mFullUsernameList
        End Get
    End Property

    Private mFullPathList As List(Of String)
    Public ReadOnly Property FullPathList As List(Of String)
        Get
            Return mFullPathList
        End Get
    End Property

    Private mPathList As List(Of String)
    Public Property PathList() As List(Of String)
        Get
            Return mPathList
        End Get
        Set(ByVal value As List(Of String))
            mPathList = value
        End Set
    End Property

    Private mDivaUserList As List(Of DivaUserInfo)
    Public Property DivaUserList() As List(Of DivaUserInfo)
        Get
            Return mDivaUserList
        End Get
        Set(ByVal value As List(Of DivaUserInfo))
            mDivaUserList = value
        End Set
    End Property

    Private mAbortFlag As Boolean = False
    Public Property AbortFlag() As Boolean
        Get
            Return mAbortFlag
        End Get
        Set(ByVal value As Boolean)
            mAbortFlag = value
        End Set
    End Property

    Private mScanningFlag As Boolean = False
    Public Property ScanningFlag() As Boolean
        Get
            Return mScanningFlag
        End Get
        Set(ByVal value As Boolean)
            mScanningFlag = value
        End Set
    End Property


    Public Event ExperimentFound(info As IsilonModel.DivaUserInfo)
    Public Event ExperimentScanDone(cnt As Integer)
    Private Sub ScanDivaThread()

        ScanningFlag = True
        Dim LimitDateList As New List(Of String)
        'DateList.Add("202111")
        'DateList.Add("202110")
        'DateList.Add("202109")
        LimitDateList.Add("202111")


        mMachineList = New List(Of String)
        mYearList = New List(Of String)
        mDateList = New List(Of String)
        mUserList = New List(Of String)
        mRunList = New List(Of String)
        mFullPathList = New List(Of String)
        mFullUsernameList = New List(Of String)
        mDivaUserList = New List(Of DivaUserInfo)

        If System.IO.Directory.Exists(ExperimentServerRoot) Then

            '            For Each root In PathList
            Try

                For Each MachinePath In System.IO.Directory.GetDirectories(ExperimentServerRoot)
                    Dim CurrentMachine = System.IO.Path.GetFileNameWithoutExtension(MachinePath)
                    If Not MachineList.Contains(CurrentMachine) Then mMachineList.Add(CurrentMachine)
                    For Each YearPath In System.IO.Directory.GetDirectories(MachinePath)
                        Dim CurrentYear = System.IO.Path.GetFileNameWithoutExtension(YearPath)
                        If Not YearList.Contains(CurrentYear) Then mYearList.Add(CurrentYear)
                        For Each DatePath In System.IO.Directory.GetDirectories(YearPath)
                            Dim CurrentDate = System.IO.Path.GetFileNameWithoutExtension(DatePath)
                            If Not DateList.Contains(CurrentDate) Then mDateList.Add(CurrentDate)
                            For Each UserPath In System.IO.Directory.GetDirectories(DatePath)
                                Dim User = System.IO.Path.GetFileNameWithoutExtension(UserPath)
                                If Not UserList.Contains(User) Then mUserList.Add(User)
                                For Each RunPath In System.IO.Directory.GetDirectories(UserPath)
                                    Dim CurrentRun = System.IO.Path.GetFileNameWithoutExtension(RunPath)
                                    If Not RunList.Contains(CurrentRun) Then mRunList.Add(CurrentRun)
                                    If AbortFlag Then GoTo AbortFlag
                                    Try
                                        Dim info = New DivaUserInfo(RunPath)
                                        '                                   '                                    DivaUserList.Add(info)
                                        mFullPathList.Add(RunPath)
                                        If Not mFullUsernameList.Contains(info.NciUserName) Then mFullUsernameList.Add(info.NciUserName)
                                        RaiseEvent ExperimentFound(info)
                                    Catch ex As Exception

                                    End Try
                                Next
                            Next
                            '                       End If
                        Next
                    Next
                Next
                '           Next
            Catch ex As Exception

            End Try
        End If

AbortFlag:
        RaiseEvent ExperimentScanDone(mFullPathList.Count)
        ScanningFlag = False

    End Sub

    Private Sub ScanDivaThreadX()

        Dim LimitDateList As New List(Of String)
        'DateList.Add("202111")
        'DateList.Add("202110")
        'DateList.Add("202109")
        LimitDateList.Add("202111")


        mMachineList = New List(Of String)
        mYearList = New List(Of String)
        mDateList = New List(Of String)
        mUserList = New List(Of String)
        mRunList = New List(Of String)
        mFullPathList = New List(Of String)

        For Each root In PathList
            For Each MachinePath In System.IO.Directory.GetDirectories(root)
                Dim CurrentMachine = System.IO.Path.GetFileNameWithoutExtension(MachinePath)
                If Not MachineList.Contains(CurrentMachine) Then mMachineList.Add(CurrentMachine)
                For Each YearPath In System.IO.Directory.GetDirectories(MachinePath)
                    Dim CurrentYear = System.IO.Path.GetFileNameWithoutExtension(YearPath)
                    If Not YearList.Contains(CurrentYear) Then mYearList.Add(CurrentYear)
                    For Each DatePath In System.IO.Directory.GetDirectories(YearPath)
                        Dim CurrentDate = System.IO.Path.GetFileNameWithoutExtension(DatePath)
                        '                        If LimitDateList.Contains(CurrentDate.Substring(0, 6)) Then
                        If Not DateList.Contains(CurrentDate) Then mDateList.Add(CurrentDate)
                        For Each UserPath In System.IO.Directory.GetDirectories(DatePath)
                            Dim User = System.IO.Path.GetFileNameWithoutExtension(UserPath)
                            If CurrentUser.ToLower = User.ToLower Then
                                If Not UserList.Contains(User) Then mUserList.Add(User)
                                For Each RunPath In System.IO.Directory.GetDirectories(UserPath)
                                    Dim CurrentRun = System.IO.Path.GetFileNameWithoutExtension(RunPath)
                                    If Not RunList.Contains(CurrentRun) Then mRunList.Add(CurrentRun)
                                    mFullPathList.Add(RunPath)
                                    '                                    RaiseEvent ExperimentFound(RunPath)
                                Next
                            End If
                        Next
                        '                       End If
                    Next
                Next
            Next
        Next
        RaiseEvent ExperimentScanDone(mFullPathList.Count)

    End Sub



End Class
