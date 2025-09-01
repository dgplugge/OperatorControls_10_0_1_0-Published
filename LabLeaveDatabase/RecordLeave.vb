Public Class RecordLeave

    Private mLeaveScheduleTableAdapter = Nothing
    Public ReadOnly Property LeaveScheduleTableAdapter() As LabLeaveDataSetTableAdapters.LeaveScheduleTableAdapter
        Get
            If mLeaveScheduleTableAdapter Is Nothing Then mLeaveScheduleTableAdapter = New LabLeaveDataSetTableAdapters.LeaveScheduleTableAdapter
            Return mLeaveScheduleTableAdapter
        End Get
    End Property

    Private mLabLeaveInfo As LabLeaveInfo
    Public ReadOnly Property LabLeaveInfo() As LabLeaveInfo
        Get
            Return mLabLeaveInfo
        End Get
    End Property

    Public Sub New(info As LabLeaveInfo)

        mLabLeaveInfo = info

    End Sub

    Private mErrorMessage As String
    Public Property ErrorMessage() As String
        Get
            Return mErrorMessage
        End Get
        Set(ByVal value As String)
            mErrorMessage = value
        End Set
    End Property

    Public Function RecordLeaveInfo() As Boolean

        RecordLeaveInfo = True
        Try
            LeaveScheduleTableAdapter.InsertQueryAll(LabLeaveInfo.Username, LabLeaveInfo.LeaveDate,
                                             LabLeaveInfo.TimeIn, LabLeaveInfo.TimeOut,
                                             LabLeaveInfo.AllDayFlag, LabLeaveInfo.MultiDayFlag,
                                             LabLeaveInfo.FirstDate, LabLeaveInfo.DayCount, LabLeaveInfo.Description)
        Catch ex As Exception
            RecordLeaveInfo = False
            mErrorMessage = ex.Message
        End Try

    End Function


End Class
