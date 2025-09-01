Imports System.Management

Public Class ServerInfo

    Private Shared mUploadServer As String = "NCI-01855598.nih.gov"
    Public Shared ReadOnly Property UploadServer() As String
        Get
            Return mUploadServer
        End Get
    End Property

    Private Shared mCIMV2 As String = "\\" & UploadServer & "\root\cimv2:Win32_GroupUser"
    Public Shared ReadOnly Property CIMV2() As String
        Get
            Return mCIMV2
        End Get
    End Property

    Private Shared mManClass As ManagementClass = New ManagementClass("Win32_GroupUser")
    Public Shared ReadOnly Property ManClass() As ManagementClass
        Get
            Return mManClass
        End Get
    End Property

    Private Shared mWMIOptions = Nothing
    Public Shared ReadOnly Property WMIOptions() As ConnectionOptions
        Get
            If mWMIOptions Is Nothing Then
                mWMIOptions = New ConnectionOptions
                mWMIOptions.Timeout = New TimeSpan(5000)
            End If
            Return mWMIOptions
        End Get
    End Property

    Private Shared mMyScope As ManagementScope = New ManagementScope(CIMV2, WMIOptions)
    Public Shared ReadOnly Property MyScope() As ManagementScope
        Get
            Return mMyScope
        End Get
    End Property

    Private Shared Sub CheckUploadServerOneTime()

        mServerUp = True

        '* connect to WMI namespace
        Try
            MyScope.Connect()
        Catch ex As Exception
            mServerUp = False
        End Try

    End Sub

    Private Shared mServerUp = Nothing
    Public Shared ReadOnly Property UploadServerUp() As Boolean
        Get
            If mServerUp Is Nothing Then CheckUploadServerOneTime()
            Return mServerUp
        End Get
    End Property

    ' dgp rev 1/18/07
    Public Shared Sub Get_NCIUsers()

        mFlowLabUsers = New ArrayList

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

            Dim PC() As String
            Dim mObj As ManagementObject
            ' loop thru the results and parse out the username without quotes
            For Each mObj In mSearcher.Get
                PC = mObj("PartComponent").ToString.Split("=")
                mFlowLabUsers.Add(PC(2).ToString.Replace("""", ""))
            Next
            If (mFlowLabUsers.Count > 1) Then mFlowLabUsers.Sort()

        End If

    End Sub

    ' dgp rev 9/28/2010 Flow Lab Users
    Private Shared mFlowLabUsers As ArrayList = Nothing
    Public Shared ReadOnly Property FlowLabUsers As ArrayList
        Get
            If mFlowLabUsers Is Nothing Then Get_NCIUsers()
            Return mFlowLabUsers
        End Get
    End Property

    Public Shared XMLSettings As New HelperClasses.Dynamic("FlowServer")

    ' dgp rev 11/17/08 location on the server for user data
    Private Shared mUsersShare As String = ""
    Public Shared ReadOnly Property UsersShare() As String
        Get
            If (Not mUsersShare = "") Then Return mUsersShare
            If (XMLSettings.Exists("ShareFlow")) Then
                mUsersShare = XMLSettings.GetSetting("Users")
            Else
                mUsersShare = "Users"
            End If
            Return mUsersShare
        End Get
    End Property

    ' dgp rev 11/17/08 location on the server for user data
    Private Shared mUsersPath As String = ""
    Public Shared ReadOnly Property UsersPath() As String
        Get
            Return String.Format("\\{0}\{1}\", UploadServer, UsersShare)
        End Get
    End Property

    Private Shared mServerUsers = Nothing
    Public Shared ReadOnly Property ServerUsers() As ArrayList
        Get
            Dim item
            If mServerUsers Is Nothing Then
                mServerUsers = New ArrayList
                If (UploadServerUp) Then
                    Try
                        If System.IO.Directory.GetDirectories(UsersPath).Length > 0 Then
                            For Each item In System.IO.Directory.GetDirectories(UsersPath)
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


End Class
