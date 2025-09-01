Imports System.Management

Public Class ServerOperators

    Private Shared mCIMV2 As String
    Private Shared mScope As ManagementScope
    Private Shared mPath As String
    Private Shared mClass As Management.ManagementClass

    ' dgp rev 7/1/09 
    Private Shared mAuthorized As Boolean = True
    Public Shared ReadOnly Property Authorized() As Boolean
        Get
            Return mAuthorized
        End Get
    End Property

    '    ' dgp rev 11/19/08 Impersonation memeber
    '    Private Shared mImpersonate As New HelperClasses.RunAs_Impersonator
    '    Public Shared Property Impersonate() As HelperClasses.RunAs_Impersonator
    '        Get
    '            Return mImpersonate
    '        End Get
    '        Set(ByVal value As HelperClasses.RunAs_Impersonator)
    '            mImpersonate = value
    '        End Set
    '    End Property


    ' dgp rev 11/14/08 Verify Authentication
    Public Shared Function Check_Admin() As Boolean

        ' dgp rev 3/27/08 Verify connection to server


        Check_Admin = True

        mCIMV2 = "\\" & ServerConfigLibrary.ServersList.PrimaryServer & "\root\cimv2:Win32_GroupUser"
        mScope = New ManagementScope(mCIMV2)

        '* connect to WMI namespace

        '        mImpersonate.ImpersonateStart()
        Try
            mScope.Connect()
            mAuthorized = True
        Catch ex As Exception
            Check_Admin = False
        End Try
        '        mImpersonate.ImpersonateStop()

    End Function

    Private Shared mServerUsers = Nothing
    Public Shared ReadOnly Property ServerUsers() As ArrayList
        Get
            Dim item
            If mServerUsers Is Nothing Then
                mServerUsers = New ArrayList
                If (Not ServerConfigLibrary.ServerPaths.ServerUserDataInfoRoot = "") Then
                    Try
                        If System.IO.Directory.GetDirectories(ServerConfigLibrary.ServerPaths.ServerUserDataInfoRoot).Length > 0 Then
                            For Each item In System.IO.Directory.GetDirectories(ServerConfigLibrary.ServerPaths.ServerUserDataInfoRoot)
                                mServerUsers.Add(System.IO.Path.GetFileName(item))
                            Next
                        End If
                    Catch ex As Exception

                    End Try
                End If
            End If
            Return mServerUsers
        End Get
    End Property

    ' dgp rev 9/13/2010
    Public Shared Sub GetServerGroups()

        Dim query As ManagementObjectSearcher
        Dim queryCollection As ManagementObjectCollection

        Dim query_command As String = "SELECT PartComponent FROM Win32_GroupUser where GroupComponent=""Name='Flow User'"""""

        For Each server In ServerConfigModel.ServersList.ActiveServerList

            Try
                Dim msc As ManagementScope = New ManagementScope("\\" & server.ToString &
                 "\root\cimv2")

                Dim select_query As SelectQuery = New SelectQuery(query_command)

                query = New ManagementObjectSearcher(msc, select_query)
                queryCollection = query.Get()

                Dim management_object As ManagementObject
                Dim name
                For Each management_object In queryCollection
                    Try
                        name = management_object("Name")
                        If Not name.ToString.EndsWith("$") Then
                            If management_object("Type") = 0 Then
                                Dim info = name
                            End If
                        End If
                    Catch ex As Exception

                    End Try
                Next management_object

            Catch ex As Exception

            End Try

        Next

    End Sub

    Private Shared Sub ScanDrives()

        For Each item In FcsRunConfigModel.FcsRunConfig.ServerFcsRunList
            Try
                For Each user In System.IO.Directory.GetDirectories(item)
                    Try
                        Dim name = System.IO.Path.GetFileNameWithoutExtension(user).ToLower
                        If Not mFlowLabUsers.contains(name) Then mFlowLabUsers.Add(name)
                    Catch ex As Exception

                    End Try
                Next
            Catch ex As Exception

            End Try
        Next

    End Sub

    Private Shared mFlowLabUsers = Nothing
    Public Shared ReadOnly Property FlowLabUsers() As ArrayList
        Get
            If mFlowLabUsers Is Nothing Then
                mFlowLabUsers = WMIQueryLibrary.ServerGroups.FlowLabUsers
                ScanDrives()
                If (mFlowLabUsers.Count > 1) Then mFlowLabUsers.Sort()
            End If
            Return mFlowLabUsers
        End Get
    End Property

    Public Shared wmiOptions As Management.ConnectionOptions

    Private Shared Sub ServerGroupScan(server As String)

        Dim mCIMV2 As String = "\\" & server & "\root\cimv2:Win32_GroupUser"
        Dim mClass As ManagementClass = New ManagementClass("Win32_GroupUser")
        Dim myScope = New ManagementScope(mCIMV2, wmiOptions)

        '        mFlowLabUsers = New ArrayList

        '* connect to WMI namespace
        ' attempt connection
        Try
            myScope.Connect()
        Catch ex As Exception

        End Try

        Dim Parts As New Collection

        If myScope.IsConnected = False Then
            ' connection failed
        Else

            Try

                ' successful connection
                Dim QStr2 As String = String.Format("Select PartComponent from Win32_GroupUser where GroupComponent=""Win32_Group.Domain='{0}',Name='Flow User'""", server)
                Dim mQuery As New ObjectQuery(QStr2)

                Dim mSearcher As New ManagementObjectSearcher(myScope, mQuery)

                mClass.Scope = myScope

                Dim name As String
                Dim PC() As String
                Dim mObj As ManagementObject
                ' loop thru the results and parse out the username without quotes
                For Each mObj In mSearcher.Get
                    PC = mObj("PartComponent").ToString.Split("=")
                    name = PC(2).ToString.Replace("""", "")
                    If Not mFlowLabUsers.contains(name) Then mFlowLabUsers.Add(name)
                Next

            Catch ex As Exception

            End Try

        End If

    End Sub

    ' dgp rev 1/18/07
    Public Shared Sub CheckOperator()

        Get_NCIUsers()

        For Each server In ServerConfigModel.ServersList.ActiveServerList
            ServerGroupScan(server)
        Next

    End Sub


    ' dgp rev 1/18/07
    Public Shared Sub Get_NCIUsers()

        Dim strComputerName = "NCI-01855598.nih.gov"
        Dim strComputerName2 = "NCI-01855598"

        Dim mCIMV2 As String = "\\" & strComputerName & "\root\cimv2:Win32_GroupUser"
        Dim mClass As ManagementClass = New ManagementClass("Win32_GroupUser")
        Dim myScope = New ManagementScope(mCIMV2, wmiOptions)

        Dim UserList = New ArrayList

        '* connect to WMI namespace
        ' attempt connection
        Try
            myScope.Connect()
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information)
            Exit Sub
            ' failure
        End Try

        Dim Parts As New Collection

        If myScope.IsConnected = False Then
            ' connection failed
        Else
            ' successful connection
            Dim QStr2 As String = "Select PartComponent from Win32_GroupUser where GroupComponent=""Win32_Group.Domain='NCI-01855598.nih.gov',Name='Flow User'"""
            Dim mQuery As New ObjectQuery(QStr2)

            Dim mSearcher As New ManagementObjectSearcher(myScope, mQuery)

            mClass.Scope = myScope

            Dim PC() As String
            Dim mObj As ManagementObject
            ' loop thru the results and parse out the username without quotes
            For Each mObj In mSearcher.Get
                PC = mObj("PartComponent").ToString.Split("=")
                UserList.Add(PC(2).ToString.Replace("""", ""))
            Next
            If (UserList.Count > 1) Then UserList.Sort()

        End If

    End Sub


End Class
