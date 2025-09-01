Imports System.Net.Mail

Public Class EMailClass

    Private mMyMailMessage As MailMessage
    Public Property MyMailMessage() As MailMessage
        Get
            Return mMyMailMessage
        End Get
        Set(ByVal value As MailMessage)
            mMyMailMessage = value
        End Set
    End Property

    Private mMySmtpClient As SmtpClient
    Public Property MySmtpClient() As SmtpClient
        Get
            Return mMySmtpClient
        End Get
        Set(ByVal value As SmtpClient)
            mMySmtpClient = value
        End Set
    End Property

    Private mErrorMessage As String
    Public Property ErrorMessage() As String
        Get
            Return mErrorMessage
        End Get
        Set(ByVal value As String)
            mErrorMessage = value
        End Set
    End Property

    Private mCurrentUser As String
    Public ReadOnly Property CurrentUser() As String
        Get
            Return mCurrentUser
        End Get
    End Property

    Public Sub New(user As String)

        mCurrentUser = user

    End Sub

    Private mCurrentUserAddress = Nothing
    Public ReadOnly Property CurrentUserAddress() As String
        Get
            If mCurrentUserAddress Is Nothing Then mCurrentUserAddress = String.Format("{0}@mail.nih.gov", CurrentUser)
            Return mCurrentUserAddress
        End Get
    End Property

    Private mCurrentOperator As String = Environment.UserName
    Public ReadOnly Property CurrentOperator() As String
        Get
            Return mCurrentOperator
        End Get
    End Property

    Private mCurrentOperatorAddress = Nothing
    Public ReadOnly Property CurrentOperatorAddress() As String
        Get
            If mCurrentOperatorAddress Is Nothing Then mCurrentOperatorAddress = String.Format("{0}@mail.nih.gov", CurrentOperator)
            Return mCurrentOperatorAddress
        End Get
    End Property

    Private mSubjectText As String = "Data Sent"
    Public Property SubjectText() As String
        Get
            Return mSubjectText
        End Get
        Set(ByVal value As String)
            mSubjectText = value
        End Set
    End Property

    Private mBodyText As String = "Logging Upload"
    Public Property BodyText() As String
        Get
            Return mBodyText
        End Get
        Set(ByVal value As String)
            mBodyText = value
        End Set
    End Property

    Private mBranch99_Path As String
    Public Property Branch99_Path() As String
        Get
            Return mBranch99_Path
        End Get
        Set(ByVal value As String)
            mBranch99_Path = value
        End Set
    End Property

    Private mBranch99_Alias As String
    Public Property Branch99_Alias() As String
        Get
            Return mBranch99_Alias
        End Get
        Set(ByVal value As String)
            mBranch99_Alias = value
        End Set
    End Property

    Private mIsilon_Path As String
    Public Property Isilon_Path() As String
        Get
            Return mIsilon_Path
        End Get
        Set(ByVal value As String)
            mIsilon_Path = value
        End Set
    End Property

    Private mIsilon_Alias As String
    Public Property Isilon_Alias() As String
        Get
            Return mIsilon_Alias
        End Get
        Set(ByVal value As String)
            mIsilon_Alias = value
        End Set
    End Property

    Private mRunName As String
    Public Property RunName() As String
        Get
            Return mRunName
        End Get
        Set(ByVal value As String)
            mRunName = value
        End Set
    End Property

    ' dgp rev 8/29/2011 Remote Message
    Public Sub CreateBody()

        Dim EmailText As String = "Your data has been copied to a network drive."
        EmailText = EmailText + vbCrLf + CurrentUser
        ' dgp rev 9/16/2011  cache run is gone by this point
        EmailText = EmailText + vbCrLf + RunName
        EmailText = EmailText + vbCrLf
        EmailText = EmailText + vbCrLf + String.Format("Location <file://{0}>", Isilon_Alias)
        'EmailText = EmailText + vbCrLf + "Location file:" + Isilon_Path
        EmailText = EmailText + vbCrLf + String.Format("Location <file://{0}>", Branch99_Alias)
        EmailText = EmailText + vbCrLf + String.Format("Location file:<{0}>", Branch99_Path)
        mBodyText = EmailText

    End Sub

    Public Sub SendEmail()

        ' Create the message
        MyMailMessage = New MailMessage()
        MyMailMessage.To.Add(New MailAddress(CurrentUserAddress))
        MyMailMessage.To.Add(New MailAddress(CurrentOperatorAddress))
        MyMailMessage.From = New MailAddress("ncieibflowlab@mail.nih.gov")
        MyMailMessage.Subject = SubjectText
        MyMailMessage.Body = BodyText

        MySmtpClient = New SmtpClient("mailfwd.nih.gov", 25)
        MySmtpClient.UseDefaultCredentials = True

        ' Set delivery notifications for success and failed messages
        '        MyMailMessage.DeliveryNotificationOptions = DeliveryNotificationOptions.OnSuccess Or DeliveryNotificationOptions.OnFailure
        MyMailMessage.DeliveryNotificationOptions = DeliveryNotificationOptions.OnFailure
        ' Add the MIME headers
        '        MyMailMessage.Headers.Add("Read-Receipt-To", "plugge@usa.net")
        MyMailMessage.Headers.Add("Disposition-Notification-To", "plugged@mail.nih.gov")

        Try
            MySmtpClient.Send(MyMailMessage)
        Catch ex As System.Net.Mail.SmtpException
            ErrorMessage = ex.InnerException.ToString
        Catch ex As Exception
            ErrorMessage = ex.InnerException.ToString
        End Try

    End Sub


End Class
