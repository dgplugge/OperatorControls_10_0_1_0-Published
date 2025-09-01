Public Class DayCellInfo

    Public Sub New()

    End Sub

    Private mNumericLabel As Label
    Public Property NumericLabel() As Label
        Get
            Return mNumericLabel
        End Get
        Set(ByVal value As Label)
            mNumericLabel = value
        End Set
    End Property

    Private mDayPanel As TableLayoutPanel
    Public Property DayPanel() As TableLayoutPanel
        Get
            Return mDayPanel
        End Get
        Set(ByVal value As TableLayoutPanel)
            mDayPanel = value
        End Set
    End Property

    Private mNumericValue As Integer
    Public Property NumericValue() As Integer
        Get
            Return mNumericValue
        End Get
        Set(ByVal value As Integer)
            mNumericValue = value
        End Set
    End Property

    Private mCellDate As Date
    Public Property CellDate() As Date
        Get
            Return mCellDate
        End Get
        Set(ByVal value As Date)
            mCellDate = value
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

End Class
