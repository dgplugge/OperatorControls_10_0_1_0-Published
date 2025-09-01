Public Class UserInfo

    Private mUsername As String
    Public ReadOnly Property Username() As String
        Get
            Return mUsername
        End Get
    End Property

    Private mFirstname As String
    Public ReadOnly Property Firstname() As String
        Get
            Return mFirstname
        End Get
    End Property

    Private mLastname As String
    Public ReadOnly Property Lastname() As String
        Get
            Return mLastname
        End Get
    End Property

    Private mPIName As String
    Public ReadOnly Property PIName() As String
        Get
            Return mPIName
        End Get
    End Property

    Private mValid As Boolean = True
    Public ReadOnly Property Valid() As Boolean
        Get
            Return mValid
        End Get
    End Property

    Public Sub New(user As String, first As String, last As String, lab As String)

        Try
            If first Is Nothing Then first = ""
            If last Is Nothing Then last = ""
            If lab Is Nothing Then lab = ""
            mUsername = user
            mFirstname = first
            mLastname = last
            mPIName = lab
        Catch ex As Exception
            mValid = False
        End Try

    End Sub

    Public Sub New(info As System.DirectoryServices.PropertyCollection)

        Try
            mUsername = info("sAMAccountName").Value
            mFirstname = info("givenName").Value
            mLastname = info("sn").Value
        Catch ex As Exception
            mValid = False
        End Try

    End Sub

End Class

