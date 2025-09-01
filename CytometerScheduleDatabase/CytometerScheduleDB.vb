Public Class CytometerScheduleDB

    Private Shared mAppointmentScheduleTableAdapter = Nothing
    Public Shared ReadOnly Property AppointmentScheduleTableAdapter() As AppointmentScheduleDataSetTableAdapters.CytometerInfoTableAdapter
        Get
            If mAppointmentScheduleTableAdapter Is Nothing Then mAppointmentScheduleTableAdapter = New AppointmentScheduleDataSetTableAdapters.CytometerInfoTableAdapter
            Return mAppointmentScheduleTableAdapter
        End Get
    End Property

    Private Shared mCytometerList = Nothing
    Public Shared ReadOnly Property CytometerList() As AppointmentScheduleDataSet.CytometerInfoDataTable
        Get
            If mCytometerList Is Nothing Then mCytometerList = AppointmentScheduleTableAdapter.GetData
            Return mCytometerList
        End Get
    End Property


End Class
