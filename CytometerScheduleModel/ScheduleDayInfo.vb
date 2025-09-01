Public Class ScheduleDayInfo

    Private mScheduleDate As Date
    Public Property ScheduleDate() As Date
        Get
            Return mScheduleDate
        End Get
        Set(ByVal value As Date)
            mScheduleDate = value
        End Set
    End Property

    Private mScheduleIndex As Integer
    Public Property ScheduleIndex() As Integer
        Get
            Return mScheduleIndex
        End Get
        Set(ByVal value As Integer)
            mScheduleIndex = value
        End Set
    End Property

    Private mAptList As List(Of CytometerScheduleDatabase.AppointmentInfo)
    Public Property AptList() As List(Of CytometerScheduleDatabase.AppointmentInfo)
        Get
            Return mAptList
        End Get
        Set(ByVal value As List(Of CytometerScheduleDatabase.AppointmentInfo))
            mAptList = value
        End Set
    End Property

    Public Sub New(dat As Date)

        mScheduleDate = dat

    End Sub

End Class
