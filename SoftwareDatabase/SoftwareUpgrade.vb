Public Class SoftwareUpgrade

    Private mSoftwareUpgradeLogTableAdapter = Nothing
    Public ReadOnly Property SoftwareUpgradeLogTableAdapter() As SoftwareLogDataSetTableAdapters.SoftwareUpgradeLogTableAdapter
        Get
            If mSoftwareUpgradeLogTableAdapter Is Nothing Then mSoftwareUpgradeLogTableAdapter = New SoftwareLogDataSetTableAdapters.SoftwareUpgradeLogTableAdapter
            Return mSoftwareUpgradeLogTableAdapter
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

    Public Sub RecordRoutine(version As String, assembly As String)

        Try
            OrmSoftwareUsage = New OrmSoftwareRecord(version, assembly)
            SoftwareUpgradeLogTableAdapter.Insert(OrmSoftwareUsage.NihUser, OrmSoftwareUsage.ComputerName, OrmSoftwareUsage.AssemblyName, OrmSoftwareUsage.RoutineName, OrmSoftwareUsage.FinishTimeStamp)
        Catch ex As Exception

        End Try

    End Sub


End Class
