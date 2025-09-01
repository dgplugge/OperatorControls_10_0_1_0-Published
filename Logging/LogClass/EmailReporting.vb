' dgp rev 9/26/08 Email Reporting of Errors and Feedback
Imports System.Net.Mail
'Imports Microsoft.Office.Interop

' dgp rev 9/26/08
Public Class EmailReporting

    Private EmailFlag As Boolean = True
    Private EmailSender As String

    Private mAttachFlag As Boolean
    Private mAttachError As Boolean

    Private mMessage As String = ""
    Public Property Message() As String
        Get
            Return mMessage
        End Get
        Set(ByVal value As String)
            mMessage = value
        End Set
    End Property

    ' dgp rev 9/26/08
    Private mEmailText As String
    Public Property EmailText() As String
        Get
            Return mEmailText
        End Get
        Set(ByVal value As String)
            mEmailText = value
        End Set
    End Property

    Private objMess As MailMessage
    Private objAttach As Attachment
    Private objMail As SmtpClient

    Private mAttachList As ArrayList
    Public Property AttachList() As ArrayList
        Get
            Return mAttachList
        End Get
        Set(ByVal value As ArrayList)
            mAttachList = value
        End Set
    End Property

    Private TextFlag As Boolean = False
    Private UserName As String = Environment.GetEnvironmentVariable("Username")
    Private MachineName As String = Environment.MachineName
    Private file_list As ArrayList
    Private mExcept As Exception
    Public ReadOnly Property EmailException() As Exception
        Get
            Return mExcept
        End Get
    End Property

    ' dgp rev 10/12/07 
    Private Function PrepNewFormat(ByVal keyword) As Boolean

        EmailSender = UserName + "@mail.nih.gov"

        mAttachError = False
        mAttachFlag = False
        PrepNewFormat = True
        objMess = New MailMessage
        objMess.To.Add(New MailAddress("plugged@mail.nih.gov"))
        objMess.From = New MailAddress(EmailSender)
        objMess.Subject = "EIB: " + keyword
        objMess.Body = mEmailText + vbCrLf + "From: " + MachineName + vbCrLf

        objMail = New SmtpClient("mailfwd.nih.gov", 25)
        objMail.UseDefaultCredentials = True

        If (mAttachList Is Nothing) Then Exit Function
        mAttachFlag = True
        Dim item
        For Each item In mAttachList
            Try
                objMess.Attachments.Add(New Attachment(item))
            Catch ex As Exception
                mExcept = ex
                mAttachError = True
                Err.Clear()
            End Try
        Next

    End Function



    ' dgp rev 10/12/07 
    Private Function Prep_Message() As Boolean

        EmailSender = UserName + "@mail.nih.gov"

        mAttachError = False
        mAttachFlag = False
        Prep_Message = True
        objMess = New MailMessage
        objMess.To.Add(New MailAddress("plugge@usa.net"))
        objMess.To.Add(New MailAddress("plugged@mail.nih.gov"))
        objMess.From = New MailAddress(EmailSender)
        objMess.Subject = "Report from " + UserName
        objMess.Body = mEmailText + vbCrLf + "From: " + MachineName + vbCrLf

        objMail = New SmtpClient("mailfwd.nih.gov", 25)
        objMail.UseDefaultCredentials = True

        If (mAttachList Is Nothing) Then Exit Function
        mAttachFlag = True
        Dim item
        For Each item In mAttachList
            Try
                objMess.Attachments.Add(New Attachment(item))
            Catch ex As Exception
                mExcept = ex
                mAttachError = True
                Err.Clear()
            End Try
        Next

    End Function

    ' dgp rev 9/26/08 
    Private Function mSend()

        mSend = True
        Try
            objMail.Send(objMess)
        Catch ex As System.Net.Mail.SmtpException
            mExcept = ex
            mSend = False
        Catch ex As Exception
            mExcept = ex
            mSend = False
        End Try

    End Function

    Private mSubject As String = ""

    ' dgp rev 8/2/07 Send the log files in a message
    Public Function SendAttach(ByVal file As String) As Boolean

        EmailSender = UserName + "@mail.nih.gov"

        mAttachError = False
        mAttachFlag = False
        objMess = New MailMessage
        objMess.To.Add(New MailAddress("plugge@usa.net"))
        objMess.To.Add(New MailAddress("plugged@mail.nih.gov"))
        objMess.From = New MailAddress(EmailSender)
        objMess.Subject = "Report from " + UserName
        objMess.Body = mEmailText + vbCrLf + "From: " + MachineName + vbCrLf

        objMail = New SmtpClient("mailfwd.nih.gov", 25)
        objMail.UseDefaultCredentials = True

        If (Not System.IO.File.Exists(file)) Then Exit Function
        mAttachFlag = True
        Try
            objMess.Attachments.Add(New Attachment(file))
        Catch ex As Exception
            mExcept = ex
            mAttachError = True
            Err.Clear()
            Exit Function
        End Try

        SendAttach = mSend()

    End Function

    ' dgp rev 9/20/2011 Send Version information
    Public Function SendVersionLog(ByVal ver As String) As Boolean

        Dim name = System.IO.Path.GetFileName(ver)
        EmailSender = UserName + "@mail.nih.gov"
        objMess = New MailMessage
        objMess.To.Add(New MailAddress("plugged@mail.nih.gov"))
        objMess.From = New MailAddress(EmailSender)
        objMess.Subject = String.Format("Version {0} for {1}", name, UserName)

        Dim body = Now.Date.ToLongDateString + vbCrLf + "From: " + UserName + vbCrLf
        body = body + String.Format("Version: {0}", ver)
        objMess.Body = body

        objMail = New SmtpClient("mailfwd.nih.gov", 25)
        objMail.UseDefaultCredentials = True

        SendVersionLog = mSend()

    End Function

    ' dgp rev 9/26/08 
    Private Function SendNewFormat() As Boolean

        SendNewFormat = False
        Try
            objMail.Send(objMess)
            SendNewFormat = True
        Catch ex As System.Net.Mail.SmtpException
            mExcept = ex
        Catch ex As Exception
            mExcept = ex
        End Try

    End Function



    ' dgp rev 8/2/07 Send the log files in a message
    Public Function SendReport(ByVal keyword) As Boolean

        PrepNewFormat(keyword)

        SendReport = mSend()

    End Function



    ' dgp rev 8/2/07 Send the log files in a message
    Public Function SendReport() As Boolean

        Prep_Message()

        SendReport = mSend()

    End Function

End Class
