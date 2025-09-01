Imports System.Net.Mail
Imports FluentEmail

Public Class FluentEmail

    Private mMySender As Smtp.SmtpSender
    Public Property MySender() As Smtp.SmtpSender
        Get
            Return mMySender
        End Get
        Set(ByVal value As Smtp.SmtpSender)
            mMySender = value
        End Set
    End Property

    Public Sub CreateEmail()

        MySender = New Smtp.SmtpSender(New SmtpClient("mailfwd.nih.gov", 25))


    End Sub


End Class
