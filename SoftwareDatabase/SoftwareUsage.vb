Public Class SoftwareUsage

    Private mSoftwareUsageLogTableAdapter = Nothing
    Public ReadOnly Property SoftwareUsageLogTableAdapter() As SoftwareLogDataSetTableAdapters.SoftwareUsageLogTableAdapter
        Get
            If mSoftwareUsageLogTableAdapter Is Nothing Then mSoftwareUsageLogTableAdapter = New SoftwareLogDataSetTableAdapters.SoftwareUsageLogTableAdapter
            Return mSoftwareUsageLogTableAdapter
        End Get
    End Property

    Private mOrmSoftwareUsage As OrmSoftwareRecord
    Public Property OrmSoftwareUsage() As OrmSoftwareRecord
        Get
            Return mOrmSoftwareUsage
        End Get
        Set(ByVal value As OrmSoftwareRecord)
            mOrmSoftwareUsage = value
        End Set
    End Property

    Public Sub RecordRoutine(routine As String, assembly As String)

        Try
            OrmSoftwareUsage = New OrmSoftwareRecord(routine, assembly)
            SoftwareUsageLogTableAdapter.Insert(OrmSoftwareUsage.NihUser, OrmSoftwareUsage.ComputerName, OrmSoftwareUsage.AssemblyName, OrmSoftwareUsage.RoutineName, OrmSoftwareUsage.FinishTimeStamp)
        Catch ex As Exception

        End Try

    End Sub


End Class
