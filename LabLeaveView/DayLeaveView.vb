Public Class DayLeaveView

    Private mForm As frmDayLeave
    Public ReadOnly Property Form() As frmDayLeave
        Get
            Return mForm
        End Get
    End Property

    Private mActiveFlag As Boolean
    Public Property ActiveFlag() As Boolean
        Get
            Return mActiveFlag
        End Get
        Set(ByVal value As Boolean)
            mActiveFlag = value
        End Set
    End Property

    Public Property CurrentDate As Date
    Public Property CurrentColor As Color
    Public Property Operators As List(Of String)
    Public Property TimeSlotList As List(Of String)
    Public Property InSelectedFlag As Boolean
    Public Property RowIn As Integer
    Public Property RowOut As Integer
    Public Property AllDayFlag As Boolean
    Public Property MultiDayFlag As Boolean
    Public Property DayCount As Decimal
    Public Property CurrentOperator As String
    Public Property StatusMessage As String
    Public Property Description As String
    Private mUserIndex As Integer
    Public Property UserIndex() As Integer
        Get
            Return mUserIndex
        End Get
        Set(ByVal value As Integer)
            mUserIndex = value
        End Set
    End Property

    Public Sub OpenForm()

        Form.ShowDialog()

    End Sub

    Public Sub New()

        mForm = New frmDayLeave(Me)

    End Sub

    Public Event LoadEvent()
    Public Sub TriggerLoadEvent()

        RaiseEvent LoadEvent()

    End Sub

    Public Event RecordEvent()
    Friend Sub TriggerRecordEvent()

        RaiseEvent RecordEvent()

    End Sub

End Class
