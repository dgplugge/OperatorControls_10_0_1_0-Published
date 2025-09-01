Public Class AppointmentScheduler

    Private mAppointmentInfo As CytometerScheduleDatabase.AppointmentInfo
    Public Property AppointmentInfo() As CytometerScheduleDatabase.AppointmentInfo
        Get
            Return mAppointmentInfo
        End Get
        Set(ByVal value As CytometerScheduleDatabase.AppointmentInfo)
            mAppointmentInfo = value
        End Set
    End Property

    Public Sub New(apt As CytometerScheduleDatabase.AppointmentInfo)

        AppointmentInfo = apt

    End Sub

End Class
