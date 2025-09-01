Public Class FullFcsRunReserved

    Private mFcsUser = Nothing
    Public ReadOnly Property FcsUser() As String
        Get
            If mFcsUser Is Nothing Then
                Dim parent = System.IO.Directory.GetParent(FullReservePath)
                mFcsUser = parent.Name
            End If
            Return mFcsUser
        End Get
    End Property

    Private mReserveMachine As String = ""
    Public Property ReserveMachine() As String
        Get
            Return mReserveMachine
        End Get
        Set(value As String)
            mReserveMachine = value
        End Set
    End Property

    Private mReserveDate = Nothing
    Public ReadOnly Property ReserveDate() As DateTime
        Get
            If mReserveDate Is Nothing Then mReserveDate = System.IO.Directory.GetCreationTime(FullReservePath)
            Return mReserveDate
        End Get
    End Property

    Private mReserveRun As String = ""
    Public ReadOnly Property ReserveRun() As String
        Get
            Return mReserveRun
        End Get
    End Property

    Private mFullReservePath As String
    Public ReadOnly Property FullReservePath() As String
        Get
            Return mFullReservePath
        End Get
    End Property

    Private mReservedFlag As Boolean = False
    Public ReadOnly Property ReservedFlag() As String
        Get
            Return mReservedFlag
        End Get
    End Property


    Public Sub New(path As String)

        mFullReservePath = path
        If System.IO.Directory.Exists(path) Then
            Try
                Dim namearr = System.IO.Path.GetFileNameWithoutExtension(path).Split("_")
                mReservedFlag = namearr(0).ToLower = "reserved"
                If mReservedFlag Then mReserveRun = namearr(1)
            Catch ex As Exception

            End Try
        End If

    End Sub

End Class
