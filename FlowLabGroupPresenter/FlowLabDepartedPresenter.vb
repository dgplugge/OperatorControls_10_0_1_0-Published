Imports FlowLabGroupDatabase

Public Class FlowLabDepartedPresenter

    Private mFlowLabDepartedView = Nothing
    Public ReadOnly Property FlowLabDepartedView() As FlowLabGroupView.FlowLabDepartedView
        Get
            If mFlowLabDepartedView Is Nothing Then mFlowLabDepartedView = New FlowLabGroupView.FlowLabDepartedView
            Return mFlowLabDepartedView
        End Get
    End Property


    Public Sub OpenPresenter()

        FlowLabDepartedView.UserInfoDepartedList = (New FlowLabGroupDatabase.FlowLabDeparted).UserInfoList
        FlowLabDepartedView.AssignedPeeEyeList =
            (From row In FlowLabDepartedView.UserInfoDepartedList Select row.PIName.Trim).ToList
        '        FlowLabDepartedView.UserList = FlowLabGroupLibrary.FlowLabUserDatabaseLookup.UserList
        FlowLabDepartedView.UserInfoList = FlowLabGroupLibrary.ActiveDirectoryGroup.UserInfoList

        FlowLabDepartedView.PrimaryInvestorsList = FlowLabPrimaryList.PrimaryInvestorsList

        FlowLabDepartedView.SavePeeEyeList = New Hashtable

        AddHandler FlowLabDepartedView.LoadEvent, AddressOf FlowLabUsersViewLoadEventHandler
        AddHandler FlowLabDepartedView.UpdateEvent, AddressOf FlowLabUsersViewUpdateEventHandler
        AddHandler FlowLabDepartedView.AssignPeeEyeEvent, AddressOf FlowLabUsersViewAssignPeeEyeEventHandler
        AddHandler FlowLabDepartedView.SavePeeEyeEvent, AddressOf FlowLabUsersViewSavePeeEyeEventHandler
        AddHandler FlowLabDepartedView.UpdateDatabaseEvent, AddressOf FlowLabUsersViewUpdateDatabaseEventHandler
        AddHandler FlowLabDepartedView.DeleteDepartedEvent, AddressOf FlowLabUsersViewDeleteDepartedEventHandler

        AddHandler FlowLabGroupLibrary.ActiveDirectoryGroup.RetriveFlowLabGroupListDoneEvent, AddressOf RetriveFlowLabGroupListDoneEventHandler

        FlowLabDepartedView.OpenForm()

    End Sub

    Private Sub FlowLabUsersViewDeleteDepartedEventHandler()

        FlowLabGroupDatabase.FlowLabDeparted.DeleteUser(FlowLabDepartedView.CurrentUser)
        FlowLabDepartedView.UserInfoDepartedList = (New FlowLabGroupDatabase.FlowLabDeparted).UserInfoList
        FlowLabDepartedView.AssignedPeeEyeList =
            (From row In FlowLabDepartedView.UserInfoDepartedList Select row.PIName.Trim).ToList
        FlowLabDepartedView.InitializeFormFlag = True
        FlowLabDepartedView.Form.ReflectUsersList()
        FlowLabDepartedView.Form.ReflectAssignedPeeEyeList()
        FlowLabDepartedView.InitializeFormFlag = False

    End Sub

    Private Sub FlowLabUsersViewUpdateDatabaseEventHandler()

        FlowLabGroupDatabase.FlowLabDeparted.UpdatePrimary(FlowLabDepartedView.SavePeeEyeList)
        FlowLabDepartedView.SavePeeEyeList = New Hashtable

        FlowLabDepartedView.UserInfoDepartedList = (New FlowLabGroupDatabase.FlowLabDeparted).UserInfoList
        FlowLabDepartedView.AssignedPeeEyeList =
            (From row In FlowLabDepartedView.UserInfoDepartedList Select row.PIName.Trim).ToList

        FlowLabDepartedView.Form.ReflectAssignedPeeEyeList()
        FlowLabDepartedView.Form.ReflectUpdateCommand()

        If Not FlowLabDepartedView.UserInfoDepartedList(FlowLabDepartedView.UserIndex).Lastname = FlowLabDepartedView.LastName Or
            Not FlowLabDepartedView.UserInfoDepartedList(FlowLabDepartedView.UserIndex).Firstname = FlowLabDepartedView.FirstName Then

            Dim cur = FlowLabDepartedView.UserInfoDepartedList(FlowLabDepartedView.UserIndex)
            Dim newinfo = New UserInfo(FlowLabDepartedView.CurrentUser, FlowLabDepartedView.FirstName, FlowLabDepartedView.LastName, FlowLabDepartedView.CurrentPIName)
            FlowLabDeparted.UpdateEntry(newinfo)

            FlowLabDepartedView.UserInfoDepartedList = (New FlowLabGroupDatabase.FlowLabDeparted).UserInfoList
            FlowLabDepartedView.AssignedPeeEyeList =
            (From row In FlowLabDepartedView.UserInfoDepartedList Select row.PIName.Trim).ToList

            FlowLabDepartedView.Form.ReflectUsersList()
            FlowLabDepartedView.Form.ReflectAssignedPeeEyeList()

        End If

    End Sub

    Private Sub FlowLabUsersViewSavePeeEyeEventHandler()

        Dim UserInfo = New UserInfo(FlowLabDepartedView.NewUser,
                                    FlowLabDepartedView.FirstName,
                                    FlowLabDepartedView.LastName,
                                    FlowLabDepartedView.CurrentPIName)
        Dim departed = New FlowLabGroupDatabase.FlowLabDeparted
        departed.ChangeUser(UserInfo)

        FlowLabDepartedView.UserInfoDepartedList = (New FlowLabGroupDatabase.FlowLabDeparted).UserInfoList
        FlowLabDepartedView.AssignedPeeEyeList =
            (From row In FlowLabDepartedView.UserInfoDepartedList Select row.PIName.Trim).ToList

        FlowLabDepartedView.Form.ReflectUsersList()
        FlowLabDepartedView.Form.ReflectAssignedPeeEyeList()

        FlowLabDepartedView.Status = String.Format("{0} successful updates", FlowLabDepartedView.SavePeeEyeList.Count)
        FlowLabDepartedView.Form.ReflectStatus()
        FlowLabDepartedView.SavePeeEyeList = New Hashtable
        FlowLabDepartedView.Form.ReflectUpdateCommand()

    End Sub

    Private Sub FlowLabUsersViewAssignPeeEyeEventHandler()

        ' keep only one list

        FlowLabDepartedView.AssignedPeeEyeList(FlowLabDepartedView.UserIndex) = FlowLabDepartedView.CurrentPIName

        If FlowLabDepartedView.SavePeeEyeList.ContainsKey(FlowLabDepartedView.CurrentUser) Then
            FlowLabDepartedView.SavePeeEyeList(FlowLabDepartedView.CurrentUser) = FlowLabDepartedView.CurrentPIName
        Else
            FlowLabDepartedView.SavePeeEyeList.Add(FlowLabDepartedView.CurrentUser, FlowLabDepartedView.CurrentPIName)
        End If

        FlowLabDepartedView.Status = String.Format("{0} new records", FlowLabDepartedView.SavePeeEyeList.Count)
        FlowLabDepartedView.Form.ReflectStatus()

        FlowLabDepartedView.Form.ReflectAssignedPeeEyeList()
        FlowLabDepartedView.Form.ReflectUpdateCommand()

    End Sub

    Private Sub RetriveFlowLabGroupListDoneEventHandler()

        FlowLabGroupLibrary.FlowLabUserDatabaseLookup.UpdateUserList(
            FlowLabGroupLibrary.ActiveDirectoryGroup.UserInfoList)

        'FlowLabDepartedView.UserList = (
        '    From row In FlowLabGroupLibrary.ActiveDirectoryGroup.UserInfoList
        '    Select row.Username Order By Username).ToList

        FlowLabDepartedView.UserInfoDepartedList = (New FlowLabGroupDatabase.FlowLabDeparted).UserInfoList
        FlowLabDepartedView.AssignedPeeEyeList =
            (From row In FlowLabDepartedView.UserInfoDepartedList Select row.PIName.Trim).ToList
        'FlowLabDepartedView.AssignedPeeEyeList = FlowLabGroupLibrary.FlowLabUserDatabaseLookup.PeeEyeList
        '        FlowLabDepartedView.UserList = FlowLabGroupLibrary.FlowLabUserDatabaseLookup.UserList
        FlowLabDepartedView.UserInfoList = FlowLabGroupLibrary.ActiveDirectoryGroup.UserInfoList

        FlowLabDepartedView.PrimaryInvestorsList = FlowLabPrimaryList.PrimaryInvestorsList

        FlowLabUsersViewLoadEventHandler()

    End Sub

    Private Sub FlowLabUsersViewUpdateEventHandler()

        FlowLabGroupLibrary.ActiveDirectoryGroup.LaunchRetriveFlowLabGroupList()

    End Sub

    Private Sub FlowLabUsersViewLoadEventHandler()

        FlowLabDepartedView.InitializeFormFlag = True

        FlowLabDepartedView.Form.ReflectAssignedPeeEyeList()
        FlowLabDepartedView.Form.ReflectUsersList()
        FlowLabDepartedView.Form.ReflectPrimaryInvestorsList()
        '        FlowLabDepartedView.Form.ReflectPeeEyeSave()

        FlowLabDepartedView.InitializeFormFlag = False

    End Sub


End Class
