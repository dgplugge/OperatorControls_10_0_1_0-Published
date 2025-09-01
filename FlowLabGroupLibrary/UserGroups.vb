Imports System.Management

Public Class UserGroups

    Public Class WMIStructClass

        ' dgp rev 1/18/07
        Public Sub Get_NCIUsers()

            mServerGroupList = New ArrayList
            Try

                '* connect to WMI namespace
                ' attempt connection
                ManScope.Connect()

                Dim Parts As New Collection

                If ManScope.IsConnected = False Then
                    ' connection failed
                Else
                    ' successful connection
                    Dim DomainQueryString As String = "SELECT * FROM Win32_ComputerSystem"
                    Dim DomainQuery As New ObjectQuery(DomainQueryString)
                    Dim DomainSearch As New ManagementObjectSearcher(ManScope, DomainQuery)

                    Dim SearchItem As ManagementObject
                    ' loop thru the results and parse out the username without quotes

                    Dim Domain = ""
                    For Each SearchItem In DomainSearch.Get
                        Domain = SearchItem("Name")
                    Next

                    Dim GroupQueryString As String = String.Format("Select PartComponent from Win32_GroupUser where GroupComponent=""Win32_Group.Domain='{0}',Name='Flow User'""", Domain)
                    Dim GroupQuery As New ObjectQuery(GroupQueryString)
                    Dim GroupSearch As New ManagementObjectSearcher(ManScope, GroupQuery)

                    ManClassComputer.Scope = ManScope

                    Dim PC() As String
                    ' loop thru the results and parse out the username without quotes
                    For Each SearchItem In GroupSearch.Get
                        PC = SearchItem("PartComponent").ToString.Split("=")
                        mServerGroupList.Add(PC(2).ToString.Replace("""", ""))
                    Next

                End If
            Catch ex As Exception
            End Try

        End Sub

        Public Sub New(server As String)

            mstrComputerName = server

        End Sub

        Private mstrComputerName As String
        '    Private  mstrComputerName As String = "NCI-01855598.nih.gov"
        Public ReadOnly Property strComputerName() As String
            Get
                Return mstrComputerName
            End Get
        End Property

        Private mServerGroupList = Nothing
        Public ReadOnly Property ServerGroupList() As ArrayList
            Get
                If mServerGroupList Is Nothing Then Get_NCIUsers()
                Return mServerGroupList
            End Get
        End Property

        Private mwmiOptions As System.Management.ConnectionOptions
        Public ReadOnly Property wmiOptions() As System.Management.ConnectionOptions
            Get
                Return mwmiOptions
            End Get
        End Property

        Private mCIMV2 = Nothing
        Public ReadOnly Property CIMV2 As String
            Get
                '            If mCIMV2 Is Nothing Then mCIMV2 = String.Format("\\" & strComputerName & "\root\cimv2:Win32_GroupUser")
                If mCIMV2 Is Nothing Then mCIMV2 = String.Format("\\" & strComputerName & "\root\cimv2")
                Return mCIMV2
            End Get
        End Property

        Private mManClassComputer = Nothing
        Public ReadOnly Property ManClassComputer() As System.Management.ManagementClass
            Get
                If mManClassComputer Is Nothing Then mManClassComputer = New ManagementClass("Win32_ComputerSystem")
                Return mManClassComputer
            End Get
        End Property

        Private mManClassGroup = Nothing
        Public ReadOnly Property ManClassGroup() As System.Management.ManagementClass
            Get
                If mManClassGroup Is Nothing Then mManClassGroup = New ManagementClass("Win32_GroupUser")
                Return mManClassGroup
            End Get
        End Property

        Private mManScope = Nothing
        Public ReadOnly Property ManScope() As System.Management.ManagementScope
            Get
                If mManScope Is Nothing Then mManScope = New ManagementScope(CIMV2, wmiOptions)
                Return mManScope
            End Get
        End Property

    End Class

    Private Shared mFlowLabUsers = Nothing
    Public Shared ReadOnly Property FlowLabUsers() As ArrayList
        Get
            If mFlowLabUsers Is Nothing Then ScanServers()
            Return mFlowLabUsers
        End Get
    End Property

    Private Shared mServerList = Nothing
    Public Shared Property ServerList() As ArrayList
        Get
            If mServerList Is Nothing Then
                mServerList = New ArrayList
                mServerList.Add("NCI-01855598.nih.gov")
                mServerList.Add("NCI-02041777.nci.nih.gov")
                mServerList.Add("NT-EIB-10-6B1.nih.gov")
            End If
            Return mServerList
        End Get
        Set(value As ArrayList)
            mServerList = value
        End Set
    End Property

    Private Shared Sub ScanServers()

        mFlowLabUsers = New ArrayList

        For Each server In ServerList

            Dim info = New WMIStructClass(server)
            For Each user In info.ServerGroupList
                If Not mFlowLabUsers.contains(user) Then mFlowLabUsers.add(user)
            Next

        Next

        If mFlowLabUsers.Count = 0 Then
            mFlowLabUsers.Add(Environment.UserName)
        Else
            If (mFlowLabUsers.Count > 1) Then mFlowLabUsers.Sort()
        End If

    End Sub


End Class
