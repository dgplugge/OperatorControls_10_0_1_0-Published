Public Class NciDivaXmlInfo

    Public Sub New()

    End Sub

    Public Sub New(cyt As String, start As DateTime, finish As DateTime, user As String, run As String, chk As String, dur As Integer)

        mCytometer = cyt
        mStartDateTime = start
        mFinishDateTime = finish
        mNciUser = user
        mRxxxx = run
        mChecksum = chk
        mDuration = dur

    End Sub

    Private mNciUser As String
    Public Property NciUser() As String
        Get
            Return mNciUser
        End Get
        Set(ByVal value As String)
            mNciUser = value
        End Set
    End Property

    Private mRxxxx As String
    Public Property Rxxxxx() As String
        Get
            Return mRxxxx
        End Get
        Set(ByVal value As String)
            mRxxxx = value
        End Set
    End Property

    Private mStartDateTime As DateTime
    Public Property StartDateTime() As DateTime
        Get
            Return mStartDateTime
        End Get
        Set(ByVal value As DateTime)
            mStartDateTime = value
        End Set
    End Property

    Private mFinishDateTime As DateTime
    Public Property FinishDateTime() As DateTime
        Get
            Return mFinishDateTime
        End Get
        Set(ByVal value As DateTime)
            mFinishDateTime = value
        End Set
    End Property

    Private mDuration As Integer
    Public Property Duration() As Integer
        Get
            Return mDuration
        End Get
        Set(ByVal value As Integer)
            mDuration = value
        End Set
    End Property

    Private mCytometer As String
    Public Property Cytometer() As String
        Get
            Return mCytometer
        End Get
        Set(ByVal value As String)
            mCytometer = value
        End Set
    End Property

    Private mChecksum As String
    Public Property Checksum() As String
        Get
            Return mChecksum
        End Get
        Set(ByVal value As String)
            mChecksum = value
        End Set
    End Property

End Class
