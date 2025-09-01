
Imports System.Net.Mail
Imports Scripting

Public Class EmailNotification

    Private mUsername As String = Environment.GetEnvironmentVariable("Username")
    Public ReadOnly Property Username() As String
        Get
            Return mUsername
        End Get
    End Property

    Private mSentFromName As String = Environment.MachineName
    Public ReadOnly Property SentFromName() As String
        Get
            Return mSentFromName
        End Get
    End Property

    Private mEmailSender = Nothing
    Public ReadOnly Property EmailSender() As String
        Get
            If mEmailSender Is Nothing Then mEmailSender = String.Format("{0}@mail.nih.gov", Username)
            Return mEmailSender
        End Get
    End Property

    Private mCurrentMailBody As String = ""
    Public Property CurrentMailBody() As String
        Get
            Return mCurrentMailBody
        End Get
        Set(ByVal value As String)
            mCurrentMailBody = value
        End Set
    End Property

    Private mCurrentSubject As String = ""
    Public Property CurrentSubject() As String
        Get
            Return mCurrentSubject
        End Get
        Set(ByVal value As String)
            mCurrentSubject = value
        End Set
    End Property

    Private mCurrentMailMessage = Nothing
    Public ReadOnly Property CurrentMailMessage() As MailMessage
        Get
            If mCurrentMailMessage Is Nothing Then
                mCurrentMailMessage = New MailMessage
                mCurrentMailMessage.To.Add(New MailAddress("plugged@mail.nih.gov"))
                mCurrentMailMessage.From = New MailAddress(EmailSender)
                mCurrentMailMessage.Subject = CurrentSubject
                mCurrentMailMessage.Body = CurrentMailBody
            End If
            Return mCurrentMailMessage
        End Get
    End Property

    Private mCurrentSmtpClient As SmtpClient
    Public Property CurrentSmtpClient() As SmtpClient
        Get
            If mCurrentSmtpClient Is Nothing Then
                mCurrentSmtpClient = New SmtpClient("mailfwd.nih.gov", 25)
                mCurrentSmtpClient.UseDefaultCredentials = True
            End If
            Return mCurrentSmtpClient
        End Get
        Set(value As SmtpClient)
            mCurrentSmtpClient = value
        End Set
    End Property

    Private mCurrentException As System.Net.Mail.SmtpException
    Public Property CurrentException() As System.Net.Mail.SmtpException
        Get
            Return mCurrentException
        End Get
        Set(ByVal value As System.Net.Mail.SmtpException)
            mCurrentException = value
        End Set
    End Property

    Private mLocationFlag As Boolean = True
    Public Property LocationFlag() As Boolean
        Get
            Return mLocationFlag
        End Get
        Set(ByVal value As Boolean)
            mLocationFlag = value
        End Set
    End Property

    ' dgp rev 9/26/08 
    Public Sub SendCurrentMessage()

        Try
            If LocationFlag Then CurrentMailBody = CurrentMailBody + vbCrLf + vbCrLf + vbCrLf + vbCrLf + vbCrLf + SentFromName + vbCrLf
            CurrentSmtpClient.Send(CurrentMailMessage)
        Catch ex As System.Net.Mail.SmtpException
            CurrentException = ex
        Catch ex As Exception
            CurrentException = ex
        End Try

    End Sub

End Class
