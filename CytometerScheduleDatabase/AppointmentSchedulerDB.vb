Imports System.Data.SqlClient

Public Class AppointmentSchedulerDB


    Private mAppointmentInfo As AppointmentInfo
    Public Property AppointmentInfo() As AppointmentInfo
        Get
            Return mAppointmentInfo
        End Get
        Set(ByVal value As AppointmentInfo)
            mAppointmentInfo = value
        End Set
    End Property
    Public Sub New(apt As AppointmentInfo)

        AppointmentInfo = apt

    End Sub

    Private mAppointmentScheduleTableAdapter = Nothing
    Public ReadOnly Property AppointmentScheduleTableAdapter() As AppointmentScheduleDataSetTableAdapters.CytometerScheduleTableAdapter
        Get
            If mAppointmentScheduleTableAdapter Is Nothing Then mAppointmentScheduleTableAdapter = New AppointmentScheduleDataSetTableAdapters.CytometerScheduleTableAdapter
            Return mAppointmentScheduleTableAdapter
        End Get
    End Property


    Private Function DateAndTime(dat As DateTime, tim As DateTime) As DateTime

        DateAndTime = dat.Date + tim.TimeOfDay

    End Function

    Public Sub UpdateAppointment()

        Dim rows = AppointmentScheduleTableAdapter.GetDataByDateTimeCytometer(AppointmentInfo.OriginalTime, AppointmentInfo.OriginalCyto)
        Dim found = (From row In rows).ToList
        If Not found.Count = 0 Then
            Try
                AppointmentScheduleTableAdapter.DeleteQueryCytometerDateTime(AppointmentInfo.OriginalTime, AppointmentInfo.OriginalCyto)
                AppointmentScheduleTableAdapter.Insert(AppointmentInfo.AptCyto, AppointmentInfo.AptUser, AppointmentInfo.AptDate,
                AppointmentInfo.AptTime, AppointmentInfo.AptLength, AppointmentInfo.AptOperator, AppointmentInfo.AptDescription, AppointmentInfo.AptSterile, False)
            Catch ex As Exception

            End Try
        End If

    End Sub

    Public Sub RecordAppointment()

        AppointmentScheduleTableAdapter.Insert(AppointmentInfo.AptCyto, AppointmentInfo.AptUser, AppointmentInfo.AptDate,
                AppointmentInfo.AptTime, AppointmentInfo.AptLength, AppointmentInfo.AptOperator, AppointmentInfo.AptDescription, AppointmentInfo.AptSterile, False)

    End Sub

    Public Sub DeleteAppointment()

        AppointmentScheduleTableAdapter.DeleteQueryCytometerDateTime(AppointmentInfo.AptTime, AppointmentInfo.AptCyto)

    End Sub

    Public Sub CancelUpdateAppointment()

        AppointmentScheduleTableAdapter.UpdateQueryCancelFlag(AppointmentInfo.AptCyto, AppointmentInfo.AptTime)

    End Sub


End Class
