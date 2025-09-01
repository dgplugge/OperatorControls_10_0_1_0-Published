' Author:  Donald G Plugge
' Date:    8/1/08 
' Purpose: Setting information display and modify
Imports FCS_Classes

Public Class frmSettings

    Dim tmpExper As String
    Dim tmpFiles As String
    Dim tmpStoreExper As String
    Dim tmpStoreFiles As String

    ' dgp rev 8/1/08 
    Private Sub cmdExper_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdExper.Click

        fbdExper.SelectedPath = tmpExper
        If (fbdExper.ShowDialog = Windows.Forms.DialogResult.OK) Then
            tmpExper = fbdExper.SelectedPath
        End If
        Reflect_Info()

    End Sub

    ' dgp rev 8/1/08 
    Private Sub Reflect_Info()

        txtExper.Text = tmpExper
        txtFiles.Text = tmpFiles
        txtStoreExper.Text = tmpStoreExper
        txtStoreFiles.Text = tmpStoreFiles

    End Sub

    ' dgp rev 8/1/08 Load Form and initialize temporary variables
    Private Sub frmSettings_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        tmpExper = Local_Exper
        tmpFiles = Local_Files
        tmpStoreExper = Store_Exper_Path
        tmpStoreFiles = Store_Files_Path
        lblXML.Text = objUpload.PCtoVMS.XMLPath

        Reflect_Info()

    End Sub
    ' dgp rev 8/1/08 Apply Settings
    Private Sub cmdApply_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdApply.Click

        Local_Exper = tmpExper
        Local_Files = tmpFiles
        Store_Exper_Path = tmpStoreExper
        Store_Files_Path = tmpStoreFiles
        Me.Close()

    End Sub
    ' dgp rev 8/1/08
    Private Sub cmdCancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdCancel.Click

        Me.Close()

    End Sub
    ' dgp rev 8/1/08
    Private Sub cmdFiles_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdFiles.Click

        fbdExper.SelectedPath = tmpFiles
        If (fbdExper.ShowDialog = Windows.Forms.DialogResult.OK) Then
            tmpFiles = fbdExper.SelectedPath
        End If
        Reflect_Info()

    End Sub

    ' dgp rev 8/1/08
    Private Sub cmdXExper_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdXExper.Click

        Dim results = Shell("explorer " & Local_Exper, vbNormalFocus)

    End Sub

    ' dgp rev 8/1/08
    Private Sub cmdXFiles_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdXFiles.Click

        Dim results = Shell("explorer " & Local_Files, vbNormalFocus)

    End Sub

    ' dgp rev 8/1/08
    Private Sub cmdStoreExper_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdStoreExper.Click

        fbdExper.SelectedPath = tmpStoreExper
        If (fbdExper.ShowDialog = Windows.Forms.DialogResult.OK) Then
            tmpStoreExper = fbdExper.SelectedPath
        End If
        Reflect_Info()

    End Sub

    ' dgp rev 8/1/08
    Private Sub cmdStoreFiles_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdStoreFiles.Click

        fbdExper.SelectedPath = tmpStoreFiles
        If (fbdExper.ShowDialog = Windows.Forms.DialogResult.OK) Then
            tmpStoreFiles = fbdExper.SelectedPath
        End If
        Reflect_Info()

    End Sub
End Class