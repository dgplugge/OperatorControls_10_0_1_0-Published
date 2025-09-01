Public Class MaintenanceLog

    'Private mMaintenanceLogTableAdapter = Nothing
    'Public ReadOnly Property MaintenanceLogTableAdapter() As SoftwareLogDataSetTableAdapters.MaintenanceLogTableAdapter
    '    Get
    '        If mMaintenanceLogTableAdapter Is Nothing Then mMaintenanceLogTableAdapter = New SoftwareLogDataSetTableAdapters.MaintenanceLogTableAdapter
    '        Return mMaintenanceLogTableAdapter
    '    End Get
    'End Property

    Private mOrmSoftwareUsage As OrmSoftwareRecord
    Public Property OrmSoftwareUsage() As OrmSoftwareRecord
        Get
            Return mOrmSoftwareUsage
        End Get
        Set(ByVal value As OrmSoftwareRecord)
            mOrmSoftwareUsage = value
        End Set
    End Property

    Public Sub New(routine As String, assembly As String)

        OrmSoftwareUsage = New OrmSoftwareRecord(routine, assembly, Now)

    End Sub

End Class
