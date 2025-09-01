Public Class EmailRunInfo

    Private mEmailText As String
    Public Property EmailText() As String
        Get
            Return mEmailText
        End Get
        Set(ByVal value As String)
            mEmailText = value
        End Set
    End Property

    Private mEmailRecipient As String
    Public Property EmailRecipient() As String
        Get
            Return mEmailRecipient
        End Get
        Set(ByVal value As String)
            mEmailRecipient = value
        End Set
    End Property


    Public objMess As System.Net.Mail.MailMessage
    Public objMail As System.Net.Mail.SmtpClient

    Private mEMailTo As String = "aria@mail.nih.gov"
    Public Property EMailTo() As String
        Get
            Return mEMailTo
        End Get
        Set(value As String)
            mEMailTo = value
        End Set
    End Property

    Private mMailServer As String = "mailfwd.nih.gov"
    Public Property MailServer() As String
        Get
            Return mMailServer
        End Get
        Set(ByVal value As String)
            mMailServer = value
        End Set
    End Property

    Private mMailPort As Integer = 25
    Public Property MailPort() As Integer
        Get
            Return mMailPort
        End Get
        Set(ByVal value As Integer)
            mMailPort = value
        End Set
    End Property

End Class
