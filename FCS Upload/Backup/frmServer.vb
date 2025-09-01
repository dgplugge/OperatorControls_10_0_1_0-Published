Imports System.Security.AccessControl.AuthorizationRule

Public Class frmServer

    Dim tDomain As String = objUpload.DataServer
    Dim tUsername As String = "Administrator"
    Dim tPassWord As String
    Dim mValid As Boolean = False

    Private Sub Prep()

        txtServer.Text = tDomain
        txtUser.Text = tUsername
        txtPass.Text = tPassWord

        Dim objAuth As New System.Net.Security.AuthenticationLevel

        objAuth = Net.Security.AuthenticationLevel.MutualAuthRequested

    End Sub

    Private Sub frmServer_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Prep()

        If (objUpload.ServerOn) Then
            lblStatus.Text = objUpload.DataServer + " is active"
        Else
            lblStatus.Text = "No active server -- " + objUpload.DataServer
        End If

        txtServer.Text = objUpload.DataServer

    End Sub
    ' dgp rev 7/9/07 test and set current server
    Private Sub cmdValidate_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdValidate.Click

        Dim testserver As String = txtServer.Text
        Dim bull As Boolean = False

        Try
            bull = My.Computer.Network.Ping(testserver)
        Catch ex As Exception
            bull = False
        End Try

        If (bull) Then
            objUpload.DataServer = testserver
            objUpload.ServerOn = True
            objUpload.Dyn.PutSetting("DataServer", testserver)

            Try
                FCS_Classes.FCSUpload.objImp.ImpersonateStart(tDomain, tUsername, tPassWord) 'creates new context using token for user
                '            Add code to run as UserName here 'everything between ImpersonateStart and ImpersonateStop will be run as the impersonated user
                FCS_Classes.FCSUpload.objImp.ImpersonateStop()
                mValid = True
            Catch ex As Exception 'make sure impersonation is stopped whether code succeeds or not
                lblStatus.Text = ex.Message
                FCS_Classes.FCSUpload.objImp.ImpersonateStop()
                mValid = False
            End Try

            If mValid Then
                objUpload.DataServer = txtServer.Text
                FCS_Classes.FCSUpload.ServerAccount = txtUser.Text
                FCS_Classes.FCSUpload.ServerPassword = txtPass.Text
                Me.Close()
            End If

        Else
            lblStatus.Text = "Server not accessible"
        End If

    End Sub
    ' dgp rev 7/9/07 Change Test Username
    Private Sub txtUser_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtUser.TextChanged

        tUsername = txtUser.Text

    End Sub

    ' dgp rev 7/9/07 Change Test Password
    Private Sub txtPass_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtPass.TextChanged

        tPassWord = txtPass.Text

    End Sub

    ' dgp rev 7/9/07 Change Test Username
    Private Sub txtServer_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtServer.TextChanged

        tDomain = txtServer.Text

    End Sub
End Class