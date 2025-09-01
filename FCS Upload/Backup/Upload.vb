Imports FCS_Classes
Imports HelperClasses

Module Upload

    ' dgp rev 8/1/08 
    Public dyn As New Dynamic("Upload")
    Public Local_Exper As String = "G:\FCS Data\Experiments\Depot"
    Public Local_Files As String = "G:\FCS Data\Aria Data"
    Public Store_Exper_Path As String = "G:\Store\Exper"
    Public Store_Files_Path As String = "G:\Store\Files"

    Public FRTObj As FCS_Classes.FCSRunTracking
    Public BackupFlag As Boolean = True

    Public objDataCache As DataCache

    ' use delegates for Repeat
    Public Delegate Sub RemoteEventHandler(ByVal SomeString As String)
    Public Event RemoteEvent As RemoteEventHandler

    Public fso As New Scripting.FileSystemObject

    Public WebLink As String = "http://flowroot.nci.nih.gov/OpenWiki/ow.asp?FCSUpLoad"

    Public objUpload As New FCS_Classes.FCSUpload
    ' routine can analyze an Experiment or a Run
    ' And distinguish between the two
    Public objCurRun As FCS_Classes.FCSRun
    ' Use selected for Upload
    Public Prev_Path As String

    Public Enum FCSType
        Invalid = -1
        [Nothing] = 0
        Experiment = 1
        Run = 2
    End Enum

    Public UserList As New ArrayList

    ' server
    Public Run_Root As String = "\Upload\FCSRun"
    Public Exper_Root As String = "\Upload\FCSExper"

    Public U_Name As String

    Public EmailFlag As Boolean = True
    Public EmailText As String
    Public EmailRecipient As String

    Public objMess As System.Net.Mail.MailMessage
    Public objMail As System.Net.Mail.SmtpClient

    ' dgp rev 10/12/07 
    ' dgp rev 10/12/07 
    Public Sub Prep_Message()

        If (System.Diagnostics.Debugger.IsAttached) Then
            EmailRecipient = "plugged@mail.nih.gov"
        Else
            If (objDataCache.CashUserExists) Then
                EmailRecipient = objDataCache.CashUser + "@mail.nih.gov"
            Else
                EmailRecipient = "plugged@mail.nih.gov"
            End If
        End If

        objMess = New System.Net.Mail.MailMessage(My.Settings.EMailTo.ToString, EmailRecipient, "FCS Data Ready", EmailText)
        objMail = New System.Net.Mail.SmtpClient(My.Settings.MailServer.ToString, My.Settings.MailPort)

        objMail.UseDefaultCredentials = True

    End Sub

    ' dgp rev 8/2/07 Send the log files in a message
    Public Function Send_Location() As Boolean

        Send_Location = True
        Prep_Message()

        Try
            objMail.Send(objMess)
            'Log_Info("Message Sent to User " + PCUser)
        Catch ex As System.Net.Mail.SmtpException
            Send_Location = False
            'Log_Info("SMTP Error: " + ex.Message)
        Catch ex As Exception
            Send_Location = False
            'Log_Info(ex.Message)
        End Try

    End Function


    ' dgp rev 8/1/08 Initialize variables
    Private Sub Init()

        FlowStructure.Establish_Flow()
        If (dyn.Exists("ExperimentPath")) Then Local_Exper = dyn.GetSetting("ExperimentPath")
        If (dyn.Exists("FilesPath")) Then Local_Files = dyn.GetSetting("FilesPath")
        If (dyn.Exists("StoreExperiment")) Then Store_Exper_Path = dyn.GetSetting("StoreExperiment")
        If (dyn.Exists("StoreFiles")) Then Store_Files_Path = dyn.GetSetting("StoreFiles")
        objUpload.StoreRoot = "G:\Store"

    End Sub

    ' dgp rev 5/28/09 Upload form
    Public Sub Main()

        Init()

        If (objUpload.Init()) Then
            If (Not objUpload.ServerOn) Then
                frmServer.ShowDialog()
            End If

            Dim objUploadfrm As New frmUpload
            objUploadfrm.ShowDialog()
        Else

        End If

    End Sub

End Module
