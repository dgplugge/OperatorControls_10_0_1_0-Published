Public Class RunTrackerLogInfo

    Private mReserveRun As String
    Public Property ReserveRun() As String
        Get
            Return mReserveRun
        End Get
        Set(ByVal value As String)
            mReserveRun = value
        End Set
    End Property

    Private mReserveDate As DateTime
    Public Property ReserveDate() As DateTime
        Get
            Return mReserveDate
        End Get
        Set(ByVal value As DateTime)
            mReserveDate = value
        End Set
    End Property

    Private mReserveMachine As String
    Public Property ReserveMachine() As String
        Get
            Return mReserveMachine
        End Get
        Set(ByVal value As String)
            mReserveMachine = value
        End Set
    End Property

    Private Sub ParseRunNum()

        mReserveRunNum = 0
        If ReserveRun.Substring(0, 1).ToLower = "r" Then
            If Long.TryParse(ReserveRun.Substring(1, 5), mReserveRunNum) Then

            End If
        End If

    End Sub

    Private mReserveRunNum = Nothing
    Public ReadOnly Property ReserveRunNum() As Integer
        Get
            If mReserveRunNum Is Nothing Then ParseRunNum
            Return mReserveRunNum
        End Get
    End Property

    Public Sub New()

    End Sub

    Public Sub New(r As String, d As DateTime, m As String)

        mReserveDate = d
        mReserveRun = r
        mReserveMachine = m

    End Sub

End Class
