Imports System.Management

Public Class ServerGroups

    'Private Shared mstrComputerName As String = "NCI-02041777.nci.nih.gov"
    Private Shared mstrComputerName As String = "NCI-01855598.nih.gov"
    Public Shared ReadOnly Property strComputerName() As String
        Get
            Return mstrComputerName
        End Get
    End Property

    Private Shared mFlowLabUsers = Nothing
    Public Shared ReadOnly Property FlowLabUsers() As ArrayList
        Get
            If mFlowLabUsers Is Nothing Then Get_NCIUsers()
            Return mFlowLabUsers
        End Get
    End Property

    Private Shared mwmiOptions As System.Management.ConnectionOptions
    Public Shared ReadOnly Property wmiOptions() As System.Management.ConnectionOptions
        Get
            Return mwmiOptions
        End Get
    End Property

    Private Shared mCIMV2 = Nothing
    Public Shared ReadOnly Property CIMV2 As String
        Get
            '            If mCIMV2 Is Nothing Then mCIMV2 = String.Format("\\" & strComputerName & "\root\cimv2:Win32_GroupUser")
            If mCIMV2 Is Nothing Then mCIMV2 = String.Format("\\" & strComputerName & "\root\cimv2")
            Return mCIMV2
        End Get
    End Property

    Private Shared mManClassComputer As System.Management.ManagementClass = New ManagementClass("Win32_ComputerSystem")
    Public Shared ReadOnly Property ManClassComputer() As System.Management.ManagementClass
        Get
            Return mManClassComputer
        End Get
    End Property

    Private Shared mManClassGroup As System.Management.ManagementClass = New ManagementClass("Win32_GroupUser")
    Public Shared ReadOnly Property ManClassGroup() As System.Management.ManagementClass
        Get
            Return mManClassGroup
        End Get
    End Property

    Private Shared mManScope As System.Management.ManagementScope = New ManagementScope(CIMV2, wmiOptions)
    Public Shared ReadOnly Property ManScope() As System.Management.ManagementScope
        Get
            Return mManScope
        End Get
    End Property


    ' dgp rev 1/18/07
    Public Shared Sub Get_NCIUsers()

        mFlowLabUsers = New ArrayList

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
                    mFlowLabUsers.Add(PC(2).ToString.Replace("""", ""))
                Next
                If (mFlowLabUsers.Count > 1) Then mFlowLabUsers.Sort()

            End If
        Catch ex As Exception
            mFlowLabUsers.Add(Environment.UserName)
        End Try

    End Sub


End Class
