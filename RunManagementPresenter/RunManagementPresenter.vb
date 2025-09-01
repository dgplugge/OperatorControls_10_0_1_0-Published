Public Class RunManagementPresenter

    Private mRunManagementView = Nothing
    Public ReadOnly Property RunManagementView() As RunManagementView.RunManagementView
        Get
            If mRunManagementView Is Nothing Then mRunManagementView = New RunManagementView.RunManagementView
            Return mRunManagementView
        End Get
    End Property

    Public Sub OpenPresenter()

        Dim user = "taix"

        'AddHandler FastScanFcsRun.FcsRunScanDoneEvent, AddressOf FastScanFcsRunFcsRunScanDoneEventHandler
        '' xyzzy relaunch after debug
        'FastScanFcsRun.LaunchScanFcsRuns()

        AddHandler RunManagementView.LoadEvent, AddressOf RunManagementViewLoadEventHandler
        'AddHandler RunManagementView.DivaRestoreEvent, AddressOf RunManagementViewDivaRestoreEventHandler

        'RunManagementView.Version = String.Format("{0} - {1}", HelperClasses.VerInfo.AssemblyName, HelperClasses.VerInfo.AssemblyVersion)
        RunManagementView.OpenForm()

    End Sub

    Private Sub RunManagementViewLoadEventHandler()

        RunManagementView.FlowUserPresistentList = FlowLabGroupLibrary.ActiveDirectoryGroup.FlowLabMembershipToList
        RunManagementView.Form.ReflectNCIUsers()

        AddHandler FlowLabGroupLibrary.ActiveDirectoryGroup.RetriveFlowLabGroupListDoneEvent, AddressOf RetriveFlowLabGroupListDoneEventHandler
        FlowLabGroupLibrary.ActiveDirectoryGroup.LaunchRetriveFlowLabGroupList()

    End Sub

    Private mFlowLabUserPresistence = Nothing
    Public ReadOnly Property FlowLabUserPresistence() As FlowLabGroupLibrary.FlowLabUserPersistence
        Get
            If mFlowLabUserPresistence Is Nothing Then mFlowLabUserPresistence = New FlowLabGroupLibrary.FlowLabUserPersistence
            Return mFlowLabUserPresistence
        End Get
    End Property

    Private Sub RetriveFlowLabGroupListDoneEventHandler()

        FlowLabUserPresistence.LoadList(FlowLabGroupLibrary.ActiveDirectoryGroup.FlowLabMembershipToList)

        If RunManagementView.FlowUserPresistentList.Count = 0 Then
            RunManagementView.FlowUserPresistentList = FlowLabGroupLibrary.ActiveDirectoryGroup.FlowLabMembershipToList
        End If
        RunManagementView.Form.ReflectNCIUsers()


    End Sub


End Class
