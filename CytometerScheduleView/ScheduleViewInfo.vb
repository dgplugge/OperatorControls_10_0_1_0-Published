Public Class ScheduleViewInfo

    Private mDayIndex As Integer
    Public Property DayColIndex() As Integer
        Get
            Return mDayIndex
        End Get
        Set(ByVal value As Integer)
            mDayIndex = value
        End Set
    End Property

    Private mTimeRowIndex As Integer
    Public Property TimeRowIndex() As Integer
        Get
            Return mTimeRowIndex
        End Get
        Set(ByVal value As Integer)
            mTimeRowIndex = value
        End Set
    End Property

    Private mCellColor As Color
    Public Property CellColor() As Color
        Get
            Return mCellColor
        End Get
        Set(ByVal value As Color)
            mCellColor = value
        End Set
    End Property

    Private mCellText = Nothing
    Public Property CellText() As String
        Get
            If mCellText Is Nothing Then mCellText = AptUser
            Return mCellText
        End Get
        Set(ByVal value As String)
            mCellText = value
        End Set
    End Property


    Private mScheduleDescription As String
    Public Property ScheduleDescription() As String
        Get
            Return mScheduleDescription
        End Get
        Set(ByVal value As String)
            mScheduleDescription = value
        End Set
    End Property

    Private mDescriptionLabel As Label
    Public Property DescriptionLabel() As Label
        Get
            Return mDescriptionLabel
        End Get
        Set(ByVal value As Label)
            mDescriptionLabel = value
        End Set
    End Property

    Private mTimeBlocks As Integer
    Public Property TimeBlocks() As Integer
        Get
            Return mTimeBlocks
        End Get
        Set(ByVal value As Integer)
            mTimeBlocks = value
        End Set
    End Property

    Private mAptUser As String
    Public Property AptUser() As String
        Get
            Return mAptUser
        End Get
        Set(ByVal value As String)
            mAptUser = value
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

    Private mAptOperator = Nothing
    Public Property AptOperator() As String
        Get
            If mAptOperator Is Nothing Then mAptOperator = AptUser
            Return mAptOperator
        End Get
        Set(ByVal value As String)
            mAptOperator = value
        End Set
    End Property

    Private mAptCytometer As String
    Public Property AptCytometer() As String
        Get
            Return mAptCytometer
        End Get
        Set(ByVal value As String)
            mAptCytometer = value
        End Set
    End Property

End Class
