' Name:     FlowServer
' Author:   Donald G Plugge
' Date:     11/14/08
' Purpose:  Class for interacting with the NT-EIB-10-6B16 Flow Lab Server

Imports System.IO
Imports HelperClasses
Imports System.Management

Public Class FlowServer

    Public Shared XMLSettings As New Dynamic("FlowServer")

    Private Shared mServerOn As Boolean = False

    ' dgp rev 12/10/08 setup handles for event monitoring
    Public Delegate Sub FSSRemoteEventHandler(ByVal SomeString As String)
    Public Shared Event FSSRemoteEvent As FSSRemoteEventHandler

    Private Shared m_Remote_Registery As String = "\\nt-eib-10-6b16\upload\"
    Private Shared m_ManagementPath As String = "\\NT-EIB-10-6B16\root\cimv2:Win32_Group.Domain='NT-EIB-10-6B16'"

    ' dgp rev 7/1/09 
    Private Shared mAuthorized As Boolean = True
    Public Shared ReadOnly Property Authorized() As Boolean
        Get
            Return mAuthorized
        End Get
    End Property

    ' dgp rev 11/19/08 Impersonation memeber
    Private Shared mImpersonate As New HelperClasses.RunAs_Impersonator
    Public Shared Property Impersonate() As HelperClasses.RunAs_Impersonator
        Get
            Return mImpersonate
        End Get
        Set(ByVal value As HelperClasses.RunAs_Impersonator)
            mImpersonate = value
        End Set
    End Property

    Private Shared mFlowServer As String = "NT-EIB-10-6B16"
    Private Shared mCIMV2 As String
    Private Shared mScope As ManagementScope

    ' dgp rev 7/1/09 
    Public Shared ReadOnly Property FlowServer() As String
        Get
            Return mFlowServer
        End Get
    End Property
    ' dgp rev 11/14/08 Is the server up?
    Public Shared Function Server_Up() As Boolean

        If (mServerOn) Then Return True

        If (XMLSettings.Exists("FlowServer")) Then
            mFlowServer = XMLSettings.GetSetting("FlowServer")
        Else
            mFlowServer = "NT-EIB-10-6B16"
        End If

        Try
            mServerOn = My.Computer.Network.Ping(FlowServer, 1000)
        Catch ex As Exception
            mServerOn = False
        End Try

        Return mServerOn

    End Function

    ' dgp rev 12/5/08 Verified alternate username
    Private Shared mImperson As String = ""
    Public Shared Property Imperson() As String
        Get
            If (mImperson = "") Then mImperson = mUsername
            Return mImperson
        End Get
        Set(ByVal value As String)
            mImperson = value
        End Set
    End Property

    ' dgp rev 12/5/08 Actual logged on username
    Private Shared mUsername As String = ""
    Public Shared ReadOnly Property Username() As String
        Get
            If (mUsername = "") Then mUsername = Environment.GetEnvironmentVariable("username")
            Return mUsername
        End Get
    End Property
    ' dgp rev 11/17/08 Flow Root on the Flow Lab Server
    Private Shared mShareFlow As String = ""
    Public Shared ReadOnly Property ShareFlow() As String
        Get
            If (Not mShareFlow = "") Then Return mShareFlow
            If (XMLSettings.Exists("ShareFlow")) Then
                mShareFlow = XMLSettings.GetSetting("ShareFlow")
            Else
                mShareFlow = "root2"
            End If
            Return mShareFlow
        End Get
    End Property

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
            Return String.Format("\\{0}\{1}\", FlowServer, UsersShare)
        End Get
    End Property

    ' dgp rev 11/17/08 location on the server for user data
    Private Shared mUsersExists As Boolean = False
    Public Shared ReadOnly Property UsersExists() As Boolean
        Get
            mImpersonate.ImpersonateStart()
            Dim val = System.IO.Directory.exists(UsersPath)
            mImpersonate.ImpersonateStop()
            Return val
        End Get
    End Property

    ' dgp rev 11/17/08 location on the server for user data
    Private Shared mUserExists As Boolean = False
    Public Shared ReadOnly Property UserExists() As Boolean
        Get
            mImpersonate.ImpersonateStart()
            Dim val = System.IO.Directory.Exists(System.IO.Path.Combine(UsersPath, Username))
            mImpersonate.ImpersonateStop()
            Return val
        End Get
    End Property

    ' dgp rev 11/17/08 location on the server for user data
    Private Shared mUserPath As String
    Public Shared ReadOnly Property UserPath() As String
        Get
            ' dgp rev 6/15/09 Remote user path
            Return System.IO.Path.Combine(UsersPath, Username)
        End Get
    End Property

    ' dgp rev 11/17/08 location on the server for user data
    Private Shared mCreateUser As Boolean
    Public Shared ReadOnly Property CreateUser() As Boolean
        Get
            mImpersonate.ImpersonateStart()
            RaiseEvent FSSRemoteEvent("Check User Path")
            Dim val = Utility.Create_Tree(system.io.path.combine(UsersPath, Username))
            RaiseEvent FSSRemoteEvent("User Path Valid")
            mImpersonate.ImpersonateStop()
            Return val
        End Get
    End Property

    ' dgp rev 3/27/08 login information incase of priviledge issues
    Private Shared mwmiOptions As New ConnectionOptions

    ' dgp rev 7/1/09 
    Public Shared Property wmiOptions() As ConnectionOptions
        Get
            Return mwmiOptions
        End Get
        Set(ByVal value As ConnectionOptions)
            mwmiOptions = value
        End Set
    End Property

    ' dgp rev 11/14/08 Verify Authentication
    Public Shared Function Check_Admin() As Boolean

        ' dgp rev 3/27/08 Verify connection to server

        Check_Admin = True

        mCIMV2 = "\\" & FlowServer & "\root\cimv2:Win32_GroupUser"
        mScope = New ManagementScope(mCIMV2)

        '* connect to WMI namespace

        mImpersonate.ImpersonateStart()
        Try
            mScope.Connect()
            mAuthorized = True
        Catch ex As Exception
            Check_Admin = False
        End Try
        mImpersonate.ImpersonateStop()

    End Function

    ' dgp rev 7/1/09 
    Public Shared Property ManagementPath() As String
        Get
            Return m_ManagementPath
        End Get
        Set(ByVal value As String)
            m_ManagementPath = value
        End Set
    End Property

    ' dgp rev 7/1/09 
    Public Shared Property Remote_Registery() As String
        Get
            Return m_Remote_Registery
        End Get
        Set(ByVal value As String)
            m_Remote_Registery = value
        End Set
    End Property

    ' dgp rev 2/13/07 onetime routine, scan users on server
    ' xyzzy scan server for initial user data
    Private Shared mServerUsers = Nothing
    Public Shared ReadOnly Property ServerUsers() As ArrayList
        Get
            Dim item
            If mServerUsers Is Nothing Then
                mServerUsers = New ArrayList
                If (Server_Up()) Then
                    If System.IO.Directory.GetDirectories(UsersPath).Length > 0 Then
                        For Each item In System.IO.Directory.GetDirectories(UsersPath)
                            mServerUsers.Add(System.IO.Path.GetFileName(item))
                        Next
                    End If
                End If
            End If
            Return mServerUsers
        End Get
    End Property

    ' dgp rev 2/13/07 Scan files based upon current user and current run
    Public Shared ReadOnly Property UserRunExits(ByVal user, ByVal run) As Boolean
        Get
            Dim path = System.IO.Path.Combine(Server, "Upload")
            If (System.IO.Directory.Exists(path)) Then
                path = System.IO.Path.Combine(path, "FCSRun")
                If (System.IO.Directory.Exists(path)) Then
                    path = System.IO.Path.Combine(path, user)
                    If (System.IO.Directory.Exists(path)) Then
                        path = System.IO.Path.Combine(path, run)
                        If (System.IO.Directory.Exists(path)) Then Return True
                    End If
                End If
            End If
            Return False
        End Get
    End Property

    ' dgp rev 2/13/07 Scan files based upon current user and current run
    Public Shared ReadOnly Property UserRunPath(ByVal user, ByVal run) As String
        Get
            Dim path = System.IO.Path.Combine(Server, "Upload")
            If (System.IO.Directory.Exists(path)) Then
                path = System.IO.Path.Combine(path, "FCSRun")
                If (System.IO.Directory.Exists(path)) Then
                    path = System.IO.Path.Combine(path, user)
                    If (System.IO.Directory.Exists(path)) Then
                        path = System.IO.Path.Combine(path, run)
                        If (System.IO.Directory.Exists(path)) Then Return path
                    End If
                End If
            End If
            Return Nothing
        End Get
    End Property

    ' dgp rev 2/13/07 download the selected run
    Public Shared Sub Download_Run(ByVal user, ByVal run)

        If (UserRunExits(user, run)) Then

            Dim target_path As String
            target_path = System.IO.Path.Combine(FlowStructure.Data_Root, run)
            If (System.IO.Directory.Exists(target_path)) Then
                If (MsgBox("Overwrite", vbYesNo, "Run Exists") <> vbYes) Then Exit Sub
            Else
                If Not Utility.Create_Tree(target_path) Then
                    MsgBox("Failed to create local run - " + run, MsgBoxStyle.Information)
                    Exit Sub
                End If
            End If

            Dim file
            Dim objFile
            Dim target_spec
            ' loop thru folder
            Dim source_file
            Dim source_path = UserRunPath(user, run)
            For Each file In ServerUserRun(user, run)
                ' create an FCS run object
                source_file = System.IO.Path.Combine(source_path, file)
                objFile = New FCS_Classes.FCS_File(source_file)
                If (objFile.Valid) Then
                    Try
                        ' dgp rev 7/12/07 rename the FCS files to standard format
                        target_spec = System.IO.Path.Combine(target_path, file)
                        System.IO.File.Copy(source_file, target_spec, True)
                        RaiseEvent FSSRemoteEvent(file)
                    Catch ex As Exception
                        RaiseEvent FSSRemoteEvent("Failure: " + file)
                    End Try
                End If
            Next

            ' make instance of run object as target
            Dim objRun = New FCS_Classes.FCSRun(target_path)

            If (objRun.Valid_Run) Then
                FlowStructure.BrowseRun = objRun
            Else
            End If

        Else
            MsgBox(user + " no run found - " + run, MsgBoxStyle.Information)
        End If

    End Sub


    ' dgp rev 2/13/07 Scan files based upon current user and current run
    Public Shared ReadOnly Property ServerUserRun(ByVal user, ByVal run) As ArrayList
        Get
            ServerUserRun = New ArrayList

            Dim path = System.IO.Path.Combine(Server, "Upload")
            If (System.IO.Directory.Exists(path)) Then
                path = System.IO.Path.Combine(path, "FCSRun")
                If (System.IO.Directory.Exists(path)) Then
                    path = System.IO.Path.Combine(path, user)
                    If (System.IO.Directory.Exists(path)) Then
                        path = System.IO.Path.Combine(path, run)
                        If (System.IO.Directory.Exists(path)) Then
                            Dim fcs
                            For Each fcs In System.IO.Directory.GetFiles(path)
                                ServerUserRun.Add(System.IO.Path.GetFileName(fcs))
                            Next
                        End If
                    End If
                End If
            End If
        End Get
    End Property

    ' dgp rev 7/1/09 
    Private Shared mServer As String = "NT-EIB-10-6B16"
    Public Shared Function ServerUserRuns() As ArrayList

        ServerUserRuns = ServerUserRuns(mUsername)

    End Function

    Public Shared Function ServerUserRuns(ByVal user) As ArrayList

        ServerUserRuns = New ArrayList

        Dim path = System.IO.Path.Combine(Server, "Upload")
        If (System.IO.Directory.Exists(path)) Then
            path = System.IO.Path.Combine(path, "FCSRun")
            If (System.IO.Directory.Exists(path)) Then
                path = System.IO.Path.Combine(path, user)
                If (System.IO.Directory.Exists(path)) Then
                    Dim run
                    For Each run In System.IO.Directory.GetDirectories(path)
                        ServerUserRuns.Add(System.IO.Path.GetFileNameWithoutExtension(run))
                    Next
                End If
            End If
        End If

    End Function

    ' dgp rev 7/1/09 
    Public Shared ReadOnly Property Server()
        Get
            Return String.Format("\\{0}", mServer)
        End Get
    End Property
    ' dgp rev 7/1/09 
    Public Shared Function ServerUserDataExists() As Boolean

        ServerUserDataExists = False

        Dim path = System.IO.Path.Combine(Server, "Upload")
        If (System.IO.Directory.Exists(path)) Then
            path = System.IO.Path.Combine(path, "FCSRun")
            If (System.IO.Directory.Exists(path)) Then
                path = System.IO.Path.Combine(path, mUsername)
                If (System.IO.Directory.Exists(path)) Then ServerUserDataExists = (System.IO.Directory.GetDirectories(path).Length > 0)
            End If
        End If

    End Function

End Class
