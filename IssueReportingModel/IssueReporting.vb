Public Class IssueReporting

    Private mTitle As String
    Public ReadOnly Property Title() As String
        Get
            Return mInitialDateTime
        End Get
    End Property

    Private mInitiator As String
    Public ReadOnly Property Initiator() As String
        Get
            Return mInitiator
        End Get
    End Property

    Private mInitialDateTime As DateTime = Now
    Public ReadOnly Property InitialDateTime() As DateTime
        Get
            Return mInitialDateTime
        End Get
    End Property

    Private mDescription As String = ""
    Public Property Description() As String
        Get
            Return mDescription
        End Get
        Set(ByVal value As String)
            mDescription = value
        End Set
    End Property

    Private mXXX As String
    Public ReadOnly Property XXX() As String
        Get
            Return mXXX
        End Get
    End Property

    Public Sub New(user As String, title As String)

        mInitiator = user
        mTitle = title

    End Sub

End Class
