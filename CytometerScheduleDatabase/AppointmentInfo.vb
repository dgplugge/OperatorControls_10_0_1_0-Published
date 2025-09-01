Public Class AppointmentInfo

    Public Sub New()

    End Sub

    Public Sub New(cyt As String, expdate As Date, expdesc As String, usr As String, op As String, tim As DateTime, range As Integer, flg As Boolean)

        mOriginalCyto = cyt
        mAptDate = expdate
        mAptDescription = expdesc
        mAptUser = usr
        mAptOperator = op
        mAptTime = tim
        mAptLength = range
        mAptSterile = flg

    End Sub

    Private mAptDate As Date
    Public Property AptDate() As Date
        Get
            Return mAptDate
        End Get
        Set(ByVal value As Date)
            mAptDate = value
        End Set
    End Property

    Private mAptTime As DateTime
    Public Property AptTime() As DateTime
        Get
            Return mAptTime
        End Get
        Set(ByVal value As DateTime)
            mAptTime = value
        End Set
    End Property

    Private mOriginalTime As DateTime
    Public Property OriginalTime() As DateTime
        Get
            Return mOriginalTime
        End Get
        Set(ByVal value As DateTime)
            mOriginalTime = value
        End Set
    End Property

    Private mAptSterile As Boolean
    Public Property AptSterile() As Boolean
        Get
            Return mAptSterile
        End Get
        Set(ByVal value As Boolean)
            mAptSterile = value
        End Set
    End Property

    Private mAptLength As Integer
    Public Property AptLength() As Integer
        Get
            Return mAptLength
        End Get
        Set(ByVal value As Integer)
            mAptLength = value
        End Set
    End Property

    Private mAptCyto As String
    Public Property AptCyto() As String
        Get
            Return mAptCyto.Trim
        End Get
        Set(ByVal value As String)
            mAptCyto = value
        End Set
    End Property

    Private mOriginalCyto As String
    Public Property OriginalCyto() As String
        Get
            Return mOriginalCyto.Trim
        End Get
        Set(ByVal value As String)
            mOriginalCyto = value
        End Set
    End Property

    Private mAptUser As String
    Public Property AptUser() As String
        Get
            Return mAptUser.Trim
        End Get
        Set(ByVal value As String)
            mAptUser = value
        End Set
    End Property

    Private mAptOperator As String
    Public Property AptOperator() As String
        Get
            Return mAptOperator.Trim
        End Get
        Set(ByVal value As String)
            mAptOperator = value
        End Set
    End Property

    Private mAptDescription As String
    Public Property AptDescription() As String
        Get
            Return mAptDescription.Trim
        End Get
        Set(ByVal value As String)
            mAptDescription = value
        End Set
    End Property

End Class
