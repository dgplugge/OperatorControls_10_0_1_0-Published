Public Class LeaveInfoList

    Private mLeaveScheduleTableAdapter = Nothing
    Public ReadOnly Property LeaveScheduleTableAdapter() As LabLeaveDataSetTableAdapters.LeaveScheduleTableAdapter
        Get
            If mLeaveScheduleTableAdapter Is Nothing Then mLeaveScheduleTableAdapter = New LabLeaveDataSetTableAdapters.LeaveScheduleTableAdapter
            Return mLeaveScheduleTableAdapter
        End Get
    End Property

    Private mLabLeaveInfoList = Nothing
    Public ReadOnly Property LabLeaveInfoList() As List(Of LabLeaveInfo)
        Get
            If mLabLeaveInfoList Is Nothing Then RetrieveLeaveInfo()
            Return mLabLeaveInfoList
        End Get
    End Property

    Private Sub RetrieveLeaveInfo()

        mLabLeaveInfoList = (From row In LeaveScheduleTableAdapter.GetData Order By row.LeaveDate
                             Select New LabLeaveInfo(row.LeaveNihUser.Trim, row.LeaveDate,
                        row.LeaveTimeIn, row.LeaveTimeOut,
                        row.LeaveEntireDayFlag, row.LeaveMultiDayFlag,
                        row.FirstDay, row.LeaveDays, If(row.IsLeaveDescriptionNull, "", row.LeaveDescription))).ToList

    End Sub

End Class
