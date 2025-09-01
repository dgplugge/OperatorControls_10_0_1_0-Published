Imports SoftwareDatabase

Public Class FastScanDatabaseAccess

    Private mMaintenanceLogTableAdapter = Nothing
    Public ReadOnly Property MaintenanceLogTableAdapter() As FastScanDataSetTableAdapters.MaintenanceLogTableAdapter
        Get
            If mMaintenanceLogTableAdapter Is Nothing Then mMaintenanceLogTableAdapter = New FastScanDataSetTableAdapters.MaintenanceLogTableAdapter
            Return mMaintenanceLogTableAdapter
        End Get
    End Property

    Private mFullFcsRunsTableTableAdapter = Nothing
    Public ReadOnly Property FullFcsRunsTableTableAdapter() As FastScanDataSetTableAdapters.FullFcsRunsTableTableAdapter
        Get
            If mFullFcsRunsTableTableAdapter Is Nothing Then mFullFcsRunsTableTableAdapter = New FastScanDataSetTableAdapters.FullFcsRunsTableTableAdapter
            Return mFullFcsRunsTableTableAdapter
        End Get
    End Property

    Private mFcsRunRootInfoTableAdapter = Nothing
    Public ReadOnly Property FcsRunRootInfoTableAdapter() As FastScanDataSetTableAdapters.FcsRunRootInfoTableAdapter
        Get
            If mFcsRunRootInfoTableAdapter Is Nothing Then mFcsRunRootInfoTableAdapter = New FastScanDataSetTableAdapters.FcsRunRootInfoTableAdapter
            Return mFcsRunRootInfoTableAdapter
        End Get
    End Property

    Private mFcsRunRootList = Nothing
    Public ReadOnly Property FcsRunRootList() As List(Of String)
        Get
            If mFcsRunRootList Is Nothing Then
                mFcsRunRootList = (From row In FcsRunRootInfoTableAdapter.GetDataBySearchFlag().ToList
                                   Select row.FcsRunRootPath.Trim).ToList
            End If
            Return mFcsRunRootList
        End Get
    End Property

    Private mCutoffDate As DateTime = Now.AddDays(-3).Date
    Public ReadOnly Property CutoffDate() As DateTime
        Get
            Return mCutoffDate
        End Get
    End Property

    Private mFullFcsRunsTableRows = Nothing
    Public ReadOnly Property FullFcsRunsTableRows() As List(Of NameAndPathInfo)
        Get
            If mFullFcsRunsTableRows Is Nothing Then
                mFullFcsRunsTableRows = (From row In FullFcsRunsTableTableAdapter.GetDataDateAndAfter(CutoffDate)
                                         Select New NameAndPathInfo(row.FcsRunPath)).ToList
            End If
            Return mFullFcsRunsTableRows
        End Get
    End Property

    Public Sub RecheckDatabase()

        mFullFcsRunsTableRows = (From row In FullFcsRunsTableTableAdapter.GetDataDateAndAfter(CutoffDate)
                                 Select New NameAndPathInfo(row.FcsRunPath)).ToList

    End Sub

    Public Sub Insert(fullFcsRunsTable As Global.DBTableClasses.FullFcsRunsTable)

        Try
            FullFcsRunsTableTableAdapter.Insert(fullFcsRunsTable.FcsUser, fullFcsRunsTable.Rxxxxx,
                                             fullFcsRunsTable.CreationDate, fullFcsRunsTable.FcsRunPath)

        Catch ex As Exception

        End Try

    End Sub

    Public Sub RecordRoutine(OrmSoftwareUsage As OrmSoftwareRecord)

        Try
            MaintenanceLogTableAdapter.Insert(
                OrmSoftwareUsage.NihUser, OrmSoftwareUsage.ComputerName,
                OrmSoftwareUsage.AssemblyName, OrmSoftwareUsage.RoutineName,
                OrmSoftwareUsage.StartTimeStamp, OrmSoftwareUsage.FinishTimeStamp)
        Catch ex As Exception

        End Try

    End Sub


End Class
