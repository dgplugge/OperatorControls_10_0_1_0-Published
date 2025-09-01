' dgp rev 1/26/07
Imports System.Security.AccessControl.AuthorizationRule
Imports System.Management

Public Class frmImpersonate

    Dim fso As New Scripting.FileSystemObject
    Dim tDomain As String = "NIH"
    Dim tUsername As String
    Dim tPassWord As String
    Dim mValid As Boolean = False

    ' dgp rev 1/26/07
    Private Sub Form_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        txtUser.Text = tUsername
        txtPass.Text = tPassWord

        Dim objAuth As New System.Net.Security.AuthenticationLevel

        objAuth = Net.Security.AuthenticationLevel.MutualAuthRequested

    End Sub
    ' dgp rev 1/26/07
    Private Sub NCI_Auth(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdLogin.Click

        Try
            FCS_Classes.FCSUpload.objImp.ImpersonateStart("NIH", tUsername, tPassWord) 'creates new context using token for user
            '            Add code to run as UserName here 'everything between ImpersonateStart and ImpersonateStop will be run as the impersonated user
            FCS_Classes.FCSUpload.objImp.ImpersonateStop()
            mValid = True
        Catch ex As Exception 'make sure impersonation is stopped whether code succeeds or not
            MsgBox(ex.Message, MsgBoxStyle.Information)
            FCS_Classes.FCSUpload.objImp.ImpersonateStop()
            mValid = False
        End Try

        If mValid Then
            FCS_Classes.FCSUpload.ServerAccount = txtUser.Text
            FCS_Classes.FCSUpload.ServerPassword = txtPass.Text
            objUpload.FlagServer = True
            Init_Access()
            Get_NCIUsers()
            Me.Close()
        End If

    End Sub


    ' dgp rev 1/18/07
    Private Sub Get_NCIUsers()

        Dim mCIMV2 As String = "\\" & objUpload.DataServer & "\root\cimv2:Win32_GroupUser"
        Dim mClass As ManagementClass = New ManagementClass("Win32_GroupUser")
        Dim myScope = New ManagementScope(mCIMV2, objUpload.wmiOptions)

        '* connect to WMI namespace
        Try
            myScope.Connect()
        Catch ex As Exception
            MsgBox("Connection Error to " + objUpload.DataServer, MsgBoxStyle.Information)
        End Try

        Dim Parts As New Collection

        If myScope.IsConnected Then

            Dim QStr2 As String = String.Format("Select PartComponent from Win32_GroupUser where GroupComponent=""Win32_Group.Domain='{0}',Name='Flow User'""", objUpload.DataServer)
            Dim mQuery As New ObjectQuery(QStr2)
            Dim mSearcher As New ManagementObjectSearcher(myScope, mQuery)

            mClass.Scope = myScope

            Dim PC() As String
            Dim mObj As ManagementObject
            UserList.Clear()
            Dim user As String
            For Each mObj In mSearcher.Get
                PC = mObj("PartComponent").ToString.Split("=")
                user = PC(2).ToString.Replace("""", "")
                UserList.Add(user)
            Next
            UserList.Sort()

        End If

    End Sub

    ' dgp rev 7/10/07
    Private Sub Init_Access()

        objUpload.wmiOptions.Password = FCS_Classes.FCSUpload.ServerPassword
        objUpload.wmiOptions.Username = String.Format("NIH\{0}", FCS_Classes.FCSUpload.ServerAccount) 'Administrator's login and pwd.
        objUpload.wmiOptions.Authentication = AuthenticationLevel.Call
        objUpload.wmiOptions.Impersonation = ImpersonationLevel.Impersonate
        '        wmiOptions.Authority = "ntdlmdomain:NIH"

    End Sub

    ' dgp rev 6/19/07 Change the username
    Private Sub txtUser_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtUser.TextChanged

        tUsername = txtUser.Text

    End Sub

    ' dgp rev 6/19/07 Change the password
    Private Sub txtPass_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtPass.TextChanged

        tPassWord = txtPass.Text

    End Sub
End Class
