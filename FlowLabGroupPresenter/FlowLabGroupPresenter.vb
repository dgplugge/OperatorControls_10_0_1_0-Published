Imports FlowLabGroupDatabase

Public Class FlowLabGroupPresenter

    Private mFlowLabUsersView = Nothing
    Public ReadOnly Property FlowLabUsersView() As FlowLabGroupView.FlowLabUsersView
        Get
            If mFlowLabUsersView Is Nothing Then mFlowLabUsersView = New FlowLabGroupView.FlowLabUsersView
            Return mFlowLabUsersView
        End Get
    End Property


    Public Sub OpenPresenter()

        FlowLabUsersView.AssignedPeeEyeList = FlowLabGroupLibrary.FlowLabUserDatabaseLookup.PeeEyeList
        FlowLabUsersView.UserList = FlowLabGroupLibrary.FlowLabUserDatabaseLookup.UserList
        FlowLabUsersView.UserInfoList = FlowLabGroupLibrary.ActiveDirectoryGroup.UserInfoList

        FlowLabUsersView.PrimaryInvestorsList = FlowLabPrimaryList.PrimaryInvestorsList

        FlowLabUsersView.SavePeeEyeList = New Hashtable

        AddHandler FlowLabUsersView.LoadEvent, AddressOf FlowLabUsersViewLoadEventHandler
        AddHandler FlowLabUsersView.UpdateEvent, AddressOf FlowLabUsersViewUpdateEventHandler
        AddHandler FlowLabUsersView.AssignPeeEyeEvent, AddressOf FlowLabUsersViewAssignPeeEyeEventHandler
        AddHandler FlowLabUsersView.SavePeeEyeEvent, AddressOf FlowLabUsersViewSavePeeEyeEventHandler

        AddHandler FlowLabGroupLibrary.ActiveDirectoryGroup.RetriveFlowLabGroupListDoneEvent, AddressOf RetriveFlowLabGroupListDoneEventHandler

        FlowLabUsersView.OpenForm()

    End Sub

    Private Sub FlowLabUsersViewSavePeeEyeEventHandler()

        FlowLabGroupDatabase.FlowLabGroup.UpdatePrimary(FlowLabUsersView.SavePeeEyeList)
        FlowLabUsersView.Status = String.Format("{0} successful updates", FlowLabUsersView.SavePeeEyeList.Count)
        FlowLabUsersView.Form.ReflectStatus
        FlowLabUsersView.SavePeeEyeList = New Hashtable
        FlowLabUsersView.Form.ReflectPeeEyeSave

    End Sub

    Private Sub FlowLabUsersViewAssignPeeEyeEventHandler()

        ' keep only one list
        FlowLabUsersView.AssignedPeeEyeList(FlowLabUsersView.UserIndex) = FlowLabUsersView.CurrentLabName

        If FlowLabUsersView.SavePeeEyeList.ContainsKey(FlowLabUsersView.CurrentUser) Then
            FlowLabUsersView.SavePeeEyeList(FlowLabUsersView.CurrentUser) = FlowLabUsersView.CurrentLabName
        Else
            FlowLabUsersView.SavePeeEyeList.Add(FlowLabUsersView.CurrentUser, FlowLabUsersView.CurrentLabName)
        End If

        FlowLabUsersView.Status = String.Format("{0} new records", FlowLabUsersView.SavePeeEyeList.Count)
        FlowLabUsersView.Form.ReflectStatus()

        FlowLabUsersView.Form.ReflectAssignedPeeEyeList()
        FlowLabUsersView.Form.ReflectPeeEyeSave()

    End Sub

    Private Sub RetriveFlowLabGroupListDoneEventHandler()

        FlowLabGroupLibrary.FlowLabUserDatabaseLookup.UpdateUserList(
            FlowLabGroupLibrary.ActiveDirectoryGroup.UserInfoList)

        FlowLabUsersView.UserList = (
            From row In FlowLabGroupLibrary.ActiveDirectoryGroup.UserInfoList
            Select row.Username Order By Username).ToList

        FlowLabUsersView.AssignedPeeEyeList = FlowLabGroupLibrary.FlowLabUserDatabaseLookup.PeeEyeList
        FlowLabUsersView.UserList = FlowLabGroupLibrary.FlowLabUserDatabaseLookup.UserList
        FlowLabUsersView.UserInfoList = FlowLabGroupLibrary.ActiveDirectoryGroup.UserInfoList

        FlowLabUsersView.PrimaryInvestorsList = FlowLabPrimaryList.PrimaryInvestorsList

        FlowLabUsersViewLoadEventHandler()

    End Sub

    Private Sub FlowLabUsersViewUpdateEventHandler()

        FlowLabGroupLibrary.ActiveDirectoryGroup.LaunchRetriveFlowLabGroupList()

    End Sub

    Private Sub FlowLabUsersViewLoadEventHandler()

        FlowLabUsersView.InitializeFormFlag = True

        FlowLabUsersView.Form.ReflectAssignedPeeEyeList()
        FlowLabUsersView.Form.ReflectUsersList()
        FlowLabUsersView.Form.ReflectPrimaryInvestorsList()
        FlowLabUsersView.Form.ReflectPeeEyeSave()

        FlowLabUsersView.InitializeFormFlag = False

    End Sub


End Class
