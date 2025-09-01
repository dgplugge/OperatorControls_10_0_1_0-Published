Imports RunTrackerView

Public Class RunTrackerPresenter

    Private mRunTrackerView = Nothing
    Public ReadOnly Property RunTrackerView() As RunTrackerView.RunTrackerView
        Get
            If mRunTrackerView Is Nothing Then mRunTrackerView = New RunTrackerView.RunTrackerView
            Return mRunTrackerView
        End Get
    End Property

    Private mFlowLabUserPresistence = Nothing
    Public ReadOnly Property FlowLabUserPresistence() As FlowLabGroupLibrary.FlowLabUserPersistence
        Get
            If mFlowLabUserPresistence Is Nothing Then mFlowLabUserPresistence = New FlowLabGroupLibrary.FlowLabUserPersistence
            Return mFlowLabUserPresistence
        End Get
    End Property

    Public Sub OpenForm()

        AddHandler RunTrackerView.LoadEvent, AddressOf RunTrackerViewLoadEventHandler
        AddHandler RunTrackerView.SoftwareLaunchEvent, AddressOf RunTrackerViewSoftwareLaunchEventHandler
        AddHandler RunTrackerView.ScanUsersEvent, AddressOf RunTrackerViewScanUsersEventHandler
        AddHandler RunTrackerView.UserSelectEvent, AddressOf RunTrackerViewUserSelectEventHandler
        AddHandler RunTrackerView.ReserveRunEvent, AddressOf RunTrackerViewReserveRunEventHandler
        AddHandler RunTrackerView.MachineSelectEvent, AddressOf RunTrackerViewMachineSelectEventHandler
        AddHandler RunTrackerView.ChangeReserveEvent, AddressOf RunTrackerViewChangeReserveEventHandler
        AddHandler RunTrackerView.RemoveReserveEvent, AddressOf RunTrackerViewRemoveReserveEventHandler
        AddHandler RunTrackerView.ManagementEvent, AddressOf RunTrackerViewManagementEventHandler

        RunTrackerView.CurrentUser = ""
        RunTrackerView.AssemblyFullInfo = HelperClasses.VerInfo.AssemblyFullInfo

        RunTrackerView.FlowUserPresistentList = FlowLabUserPresistence.FlowUserPresistentList
        RunTrackerView.Form.Reflect_NCIUsers()

        AddHandler FlowLabGroupLibrary.ActiveDirectoryGroup.RetriveFlowLabGroupListDoneEvent, AddressOf RetriveFlowLabGroupListDoneEventHandler
        FlowLabGroupLibrary.ActiveDirectoryGroup.LaunchRetriveFlowLabGroupList()

        RunTrackerView.OpenForm()

    End Sub

    Private mReservedRunsView = Nothing
    Public ReadOnly Property ReservedRunsView() As ReservedRunsView
        Get
            If mReservedRunsView Is Nothing Then mReservedRunsView = New ReservedRunsView
            Return mReservedRunsView
        End Get
    End Property

    Private Sub RunTrackerViewManagementEventHandler()

        AddHandler ReservedRunsView.LoadEvent, AddressOf ReservedRunsViewLoadEventHandler
        AddHandler ReservedRunsView.ScanReservedEvent, AddressOf ReservedRunsViewScanReservedEventHandler
        AddHandler ReservedRunsView.ScanFcsRunsEvent, AddressOf ReservedRunsViewScanFcsRunsEventHandler
        ReservedRunsView.OpenForm()

    End Sub

    Private Sub ReservedRunsViewScanFcsRunsEventHandler()

        FullFcsRunsScan = New DBFcsRunsModel.FullFcsRunsScan

        FullFcsRunsScan.DBScanAllFcsRuns()

    End Sub

    Private mFullFcsRunsScan As DBFcsRunsModel.FullFcsRunsScan
    Public Property FullFcsRunsScan() As DBFcsRunsModel.FullFcsRunsScan
        Get
            Return mFullFcsRunsScan
        End Get
        Set(ByVal value As DBFcsRunsModel.FullFcsRunsScan)
            mFullFcsRunsScan = value
        End Set
    End Property

    Private mReservedRunsScan As DBFcsRunsModel.ReservedRunsScan
    Public Property ReservedRunsScan() As DBFcsRunsModel.ReservedRunsScan
        Get
            Return mReservedRunsScan
        End Get
        Set(ByVal value As DBFcsRunsModel.ReservedRunsScan)
            mReservedRunsScan = value
        End Set
    End Property


    Private Sub ReservedRunsViewScanReservedEventHandler()

        ReservedRunsScan = New DBFcsRunsModel.ReservedRunsScan
        ReservedRunsScan.ScanReservedRuns()

    End Sub

    Private Sub ReservedRunsViewLoadEventHandler()



    End Sub

    Private Sub RetriveFlowLabGroupListDoneEventHandler()

        'RunTrackerView.FlowUserPresistentList = FlowLabGroupLibrary.ActiveDirectoryGroup.FlowLabMembershipToList
        'FlowLabUserPresistence.LoadList(RunTrackerView.FlowUserPresistentList)
        'RunTrackerView.Form.Reflect_NCIUsers()

    End Sub

    Private Sub RunTrackerViewLoadEventHandler()

        RunTrackerView.AppendStatus("Machine list")
        RunTrackerView.Form.ReflectStatus()

        RunTrackerView.MachineList = FCS_Classes.FCSRunTracking.MachList
        RunTrackerView.Form.Reflect_BDList()

        RunTrackerView.Form.ReflectIdle()

        RunTrackerView.AppendStatus("Begin by scanning for NCI users")
        RunTrackerView.Form.ReflectStatus()

    End Sub

    Private mIsilonUserRun As IsilonDatabaseModel.IsilonUserRuns
    Public Property IsilonUserRun() As IsilonDatabaseModel.IsilonUserRuns
        Get
            Return mIsilonUserRun
        End Get
        Set(ByVal value As IsilonDatabaseModel.IsilonUserRuns)
            mIsilonUserRun = value
        End Set
    End Property

    Private Sub GetLastRun()

        IsilonUserRun = New IsilonDatabaseModel.IsilonUserRuns(RunTrackerView.CurrentUser)

        RunTrackerView.ActiveRunNamesList = New ArrayList
        For Each item In IsilonUserRun.SortedRunList
            RunTrackerView.ActiveRunNamesList.Add(item)
        Next
        RunTrackerView.Form.ReflectAllRuns()


        RunTrackerView.AppendStatus("Refresh Runs")
        RunTrackerView.Form.ReflectStatus()
        If (NewFcsRunTracker.OldRunTracker IsNot Nothing) Then
            RunTrackerView.LastRunName = NewFcsRunTracker.OldRunTracker.LastAriaRun(True)
            RunTrackerView.LastRunNumber = NewFcsRunTracker.OldRunTracker.LastRun
            RunTrackerView.NextRxxxxx = FCS_Classes.FCSRunTracking.ConvertRun(NewFcsRunTracker.OldRunTracker.LastRun + 1)
            Dim run
            For Each run In NewFcsRunTracker.ActiveRunPathList
                If run.ToString.Contains(RunTrackerView.LastRunName) Then
                    RunTrackerView.LastRunName = System.IO.Path.GetFileNameWithoutExtension(run)
                    Exit For
                End If
            Next
        End If

    End Sub

    Private mMySoftwareLauncher As SoftwareSelectorModel.SoftwareLauncher
    Public Property MySoftwareLauncher() As SoftwareSelectorModel.SoftwareLauncher
        Get
            Return mMySoftwareLauncher
        End Get
        Set(ByVal value As SoftwareSelectorModel.SoftwareLauncher)
            mMySoftwareLauncher = value
        End Set
    End Property

    Private mCurrentApp As SoftwareSelectorModel.OneClick
    Public ReadOnly Property CurrentApp() As SoftwareSelectorModel.OneClick
        Get
            If mCurrentApp Is Nothing Then mCurrentApp = New SoftwareSelectorModel.OneClick(RunTrackerView.AppName)
            Return mCurrentApp
        End Get
    End Property


    Public Sub RunApp(app As String)

        TrackerLog.TimeStamp()
        If Not CurrentApp.IsInstalled Then
            TrackerLog.LogText("Not installed yet")
            Dim message As OneTimeMessageClass.OneTimeMessages = New OneTimeMessageClass.OneTimeMessages()
            Try
                If message.Accepted(RunTrackerView.AppName) Then
                    TrackerLog.LogText("Ready to install")
                    Try
                        MySoftwareLauncher = New SoftwareSelectorModel.SoftwareLauncher(app)
                        MySoftwareLauncher.InstallApp()
                        TrackerLog.LogText("Successful Installation")
                    Catch ex As Exception
                        TrackerLog.LogText("Installation Error")
                        TrackerLog.LogText(ex.Message)
                    End Try
                Else
                    TrackerLog.LogText("Not accepted")
                    TrackerLog.LogText(message.ErrorMessage)
                End If
            Catch ex As Exception
                TrackerLog.LogText("Installation Error")
                TrackerLog.LogText(ex.Message)
            End Try

        End If
        TrackerLog.TimeStamp()
        TrackerLog.EmailLog()

    End Sub


    Private Sub RunTrackerViewSoftwareLaunchEventHandler()

        RunApp(RunTrackerView.AppName)

    End Sub

    Private Function TrackerLog() As Object



    End Function

    Private Sub RunTrackerViewScanUsersEventHandler()

        RunTrackerView.FlowLabUsers = FlowLabGroupLibrary.CombinedUserGroups.FlowLabUsers
        RunTrackerView.Form.Reflect_NCIUsers()
        RunTrackerView.AppendStatus("List NCI users")
        RunTrackerView.Form.ReflectStatus()
        RunTrackerView.Form.ReflectIdle()

    End Sub

    ' dgp rev 3/1/09 Scan Reserve Info 
    Private Sub ScanReserve()

        RunTrackerView.AppendStatus("Scan reserve")
        RunTrackerView.Form.ReflectStatus()

        '        RunTrackerView.ReserverList = NewFcsRunTracker.OldRunTracker.UserInfo.GetKeys()
        RunTrackerView.Form.Reflect_AllReserve()

    End Sub

    Private Sub AriaRunList()

        RunTrackerView.AppendStatus("List FCS runs")
        RunTrackerView.ActiveRunNamesList = NewFcsRunTracker.OldRunTracker.AriaRuns

    End Sub


    Private Sub ReserveStatus()

        RunTrackerView.RunAlreadyReserved = False
        RunTrackerView.ActualRunExits = False
        If (Not RunTrackerView.MachineIndex = 0) Then
            If (NewFcsRunTracker.OldRunTracker.ReservedList.Contains(RunTrackerView.NewReserve)) Then
                RunTrackerView.RunAlreadyReserved = True
            Else
                If (NewFcsRunTracker.OldRunTracker.AriaRuns.Contains(RunTrackerView.NewReserve)) Then
                    RunTrackerView.ActualRunExits = True
                End If
            End If
        End If

    End Sub
    ' dgp rev 3/4/09 Post Run Creation processing  
    Private Sub PostCreate()

        NewFcsRunTracker.OldRunTracker.ResetAria()
        RunTrackerView.ActiveRunNamesList = NewFcsRunTracker.OldRunTracker.AriaRuns
        RunTrackerView.Form.ReflectAllRuns()

        RunTrackerView.ReserverList = NewFcsRunTracker.OldRunTracker.ReservedList
        RunTrackerView.ReservedDateList = LogRunReserve.ReserveLogDateList
        RunTrackerView.ReservedMachineList = LogRunReserve.ReserveLogMachineList

        RunTrackerView.ReservedDateList = NewFcsRunTracker.OldRunTracker.ReservedDateList
        ReserveStatus()
        RunTrackerView.Form.Reflect_AllReserve()

        GetLastRun()
        RunTrackerView.Form.Reflect_Run()

    End Sub

    Private mLogRunReserve As RunTrackerLogModel.LogRunReserve
    Public Property LogRunReserve() As RunTrackerLogModel.LogRunReserve
        Get
            If mLogRunReserve Is Nothing Then mLogRunReserve = New RunTrackerLogModel.LogRunReserve(RunTrackerView.CurrentUser)
            Return mLogRunReserve
        End Get
        Set(value As RunTrackerLogModel.LogRunReserve)
            mLogRunReserve = value
        End Set
    End Property

    ' 3/4/09 Reserve a given run for the current user on a specified machine
    Private Sub ReflectNewReserve()

        '        RunTrackerView.AppendStatus(NewFcsRunTracker.OldRunTracker.Machine.ToString)

        RunTrackerView.ActiveRunNamesList = NewFcsRunTracker.OldRunTracker.AriaRuns
        RunTrackerView.Form.ReflectAllRuns()

        RunTrackerView.ReserverList = NewFcsRunTracker.OldRunTracker.ReservedList
        RunTrackerView.ReservedDateList = NewFcsRunTracker.OldRunTracker.ReservedDateList
        ReserveStatus()
        RunTrackerView.Form.Reflect_AllReserve()

        GetLastRun()
        RunTrackerView.Form.Reflect_Run()
        RunTrackerView.Form.ReflectStatus()

    End Sub

    Private mNewFcsRunTracker As FcsRunServerLibrary.FcsRunTracker
    Public Property NewFcsRunTracker() As FcsRunServerLibrary.FcsRunTracker
        Get
            Return mNewFcsRunTracker
        End Get
        Set(ByVal value As FcsRunServerLibrary.FcsRunTracker)
            mNewFcsRunTracker = value
        End Set
    End Property

    Public objImp As New HelperClasses.RunAs_Impersonator

    Private Sub NewTracker()

        NewFcsRunTracker = New FcsRunServerLibrary.FcsRunTracker(RunTrackerView.CurrentUser)

        NewFcsRunTracker.OldRunTracker = New FCS_Classes.FCSRunTracking(RunTrackerView.CurrentUser, objImp)
        NewFcsRunTracker.OldRunTracker.FullListOfRuns = NewFcsRunTracker.UserRunList.UserFullPathRunList
        NewFcsRunTracker.OldRunTracker.AriaRunRoot = FcsRunConfigModel.FcsRunConfig.CurrentServerFcsRunUpload
        RunTrackerView.AppendStatus("NCI User " + RunTrackerView.CurrentUser + " Selected...")
        RunTrackerView.Form.ReflectStatus()

        ' check for mapping

        RunTrackerView.ActiveRunNamesList = NewFcsRunTracker.ActiveRunFormattedNumbersList
        RunTrackerView.Form.ReflectAllRuns()

        LogRunReserve = New RunTrackerLogModel.LogRunReserve(RunTrackerView.CurrentUser)
        LogRunReserve.AssignFilterList(NewFcsRunTracker.ReservedRunFormattedNumbersList)

        RunTrackerView.ReserverList = LogRunReserve.ReserveLogList
        RunTrackerView.ReservedDateList = LogRunReserve.ReserveLogDateList
        RunTrackerView.ReservedMachineList = LogRunReserve.ReserveLogMachineList
        RunTrackerView.ReserveUnloggedList = LogRunReserve.ReserveUnloggedList

        RunTrackerView.Form.Reflect_CurrentReserveDates()
        RunTrackerView.Form.Reflect_CurrentReserve()
        RunTrackerView.Form.Reflect_CurrentReserveMachines()
        RunTrackerView.Form.Reflect_UnloggedReserves()

        GetLastRun()
        RunTrackerView.Form.Reflect_Run()

    End Sub

    Private Sub RunTrackerViewUserSelectEventHandler()

        IsilonUserRun = New IsilonDatabaseModel.IsilonUserRuns(RunTrackerView.CurrentUser)
        Dim last = IsilonUserRun.LastRun

        RunTrackerView.ActiveRunNamesList = New ArrayList
        For Each item In IsilonUserRun.SortedRunList
            RunTrackerView.ActiveRunNamesList.Add(item)
        Next
        RunTrackerView.Form.ReflectAllRuns()

        NewTracker()

        RunTrackerView.ReservedDateList = LogRunReserve.ReserveLogDateList
        RunTrackerView.ReservedMachineList = LogRunReserve.ReserveLogMachineList

        If (RunTrackerView.MachineIndex = 0) Then Exit Sub

        '        NewFcsRunTracker.OldRunTracker.MachIndex = RunTrackerView.MachineIndex
        NewFcsRunTracker.CurrentMachine = RunTrackerView.CurrentMachineIndex

        '        If (NewFcsRunTracker.OldRunTracker.MachineInfo.Exists(NewFcsRunTracker.OldRunTracker.NCIUser)) Then
        ' request the run count immediately
        'If (Not (NewFcsRunTracker.OldRunTracker.AriaFileList.Count = 0)) Then NewFcsRunTracker.OldRunTracker.MachineInfo.RemoveSetting(NewFcsRunTracker.OldRunTracker.NCIUser)
        'End If
        RunTrackerView.Form.Reflect_AllReserve()

    End Sub

    Private Sub RunTrackerViewReserveRunEventHandler()

        RunTrackerView.AppendStatus("Reserve " + RunTrackerView.NewReserve)
        RunTrackerView.Form.ReflectStatus()

        NewFcsRunTracker.NewReserve = RunTrackerView.NewReserve
        NewFcsRunTracker.CreateReserve()
        LogRunReserve.LogNewReserve(RunTrackerView.CurrentMachineIndex, RunTrackerView.NewReserve)

        ReflectNewReserve()

    End Sub

    Private Sub RunTrackerViewMachineSelectEventHandler()

        If (RunTrackerView.MachineIndex = 0) Then Exit Sub

        If (NewFcsRunTracker Is Nothing) Then Exit Sub

        NewFcsRunTracker.CurrentMachine = RunTrackerView.CurrentMachineIndex

        'NewFcsRunTracker.OldRunTracker.MachIndex = RunTrackerView.MachineIndex

        'RunTrackerView.AppendStatus("Machine " + NewFcsRunTracker.OldRunTracker.Machine)

        ''        FRTobj.Machine = lstMachines.SelectedItem

        'If (NewFcsRunTracker.OldRunTracker.MachineInfo.Exists(NewFcsRunTracker.OldRunTracker.NCIUser)) Then
        '    ' request the run count immediately
        '    If (Not (NewFcsRunTracker.OldRunTracker.AriaFileList.Count = 0)) Then NewFcsRunTracker.OldRunTracker.MachineInfo.RemoveSetting(NewFcsRunTracker.OldRunTracker.NCIUser)
        'End If
        ReserveStatus()
        RunTrackerView.Form.Reflect_AllReserve()

    End Sub

    Private Sub RunTrackerViewChangeReserveEventHandler()

        NewFcsRunTracker.NewReserve = RunTrackerView.NewReserve
        ReserveStatus()
        RunTrackerView.Form.Reflect_AllReserve()

    End Sub

    Private Sub RunTrackerViewRemoveReserveEventHandler()

        NewFcsRunTracker.OldRunTracker.RemoveAriaRun(RunTrackerView.SelectedReserve)

    End Sub

End Class
