Public Class DatabaseConfigPresenter

    Private mDatabaseConfigView = Nothing
    Public ReadOnly Property DatabaseConfigView() As AdminView.DatabaseConfigView
        Get
            If mDatabaseConfigView Is Nothing Then mDatabaseConfigView = New AdminView.DatabaseConfigView
            Return mDatabaseConfigView
        End Get
    End Property

    Public Sub OpenManagementForm()

        AddHandler DatabaseConfigView.LoadEvent, AddressOf DatabaseConfigViewLoadEventHandler
        AddHandler DatabaseConfigView.LoadTableEvent, AddressOf DatabaseConfigViewLoadTableEventHandler

        ' xyzzy this form is not needed
        DatabaseConfigView.OpenForm()

    End Sub

    Private Sub DatabaseConfigViewLoadTableEventHandler()

        ' xyzzy 
        OpenPresenter()

    End Sub

    Private mTableThread As Threading.Thread
    Public Property TableThread() As Threading.Thread
        Get
            Return mTableThread
        End Get
        Set(ByVal value As Threading.Thread)
            mTableThread = value
        End Set
    End Property

    Private mDataGridTableView = Nothing
    Public ReadOnly Property DataGridTableView() As AdminView.DataGridTableView
        Get
            If mDataGridTableView Is Nothing Then mDataGridTableView = New AdminView.DataGridTableView
            Return mDataGridTableView
        End Get
    End Property

    Private mDBAllTables As DBMaintenanceModel.DBAllTables
    Public Property DBAllTables() As DBMaintenanceModel.DBAllTables
        Get
            If mDBAllTables Is Nothing Then mDBAllTables = New DBMaintenanceModel.DBAllTables
            Return mDBAllTables
        End Get
        Set(value As DBMaintenanceModel.DBAllTables)
            mDBAllTables = New DBMaintenanceModel.DBAllTables
        End Set
    End Property

    Public Sub OpenPresenter()

        '        If DatabaseConfigView.Form.IsDisposed Then mDatabaseConfigView = New AdminView.DatabaseConfigView
        'mDatabaseConfigView = New AdminView.DatabaseConfigView
        AddHandler DataGridTableView.LoadEvent, AddressOf DataGridTableViewLoadEventHandler
        AddHandler DataGridTableView.ChangeTableEvent, AddressOf DataGridTableViewChangeTableEventHandler
        AddHandler DataGridTableView.UpdateDatabaseEvent, AddressOf DataGridTableViewUpdateDatabaseEventHandler
        AddHandler DataGridTableView.EditTableEvent, AddressOf DataGridTableViewEditTableEventHandler
        AddHandler DataGridTableView.ExportExcelEvent, AddressOf DataGridTableViewExportExcelEventHandler

        ' xyzzy go straight here 
        DataGridTableView.OpenForm()

    End Sub

    Private mDatabaseExport As ExcelModel.DatabaseExport
    Public Property DatabaseExport() As ExcelModel.DatabaseExport
        Get
            Return mDatabaseExport
        End Get
        Set(ByVal value As ExcelModel.DatabaseExport)
            mDatabaseExport = value
        End Set
    End Property

    Private Sub DataGridTableViewExportExcelEventHandler()



    End Sub

    Private mDataGridTableBinding = Nothing
    Public ReadOnly Property DataGridTableBinding() As AdminView.DataGridTableBindingView
        Get
            If mDataGridTableBinding Is Nothing Then mDataGridTableBinding = New AdminView.DataGridTableBindingView
            Return mDataGridTableBinding
        End Get
    End Property

    Private Sub DataGridTableViewEditTableEventHandler()

        DataGridTableBinding.OpenForm()

    End Sub

    Private mOrmFcsRunRootInfo As ORMFcsRunsModel.OrmFcsRunRootInfo
    Public Property OrmFcsRunRootInfo() As ORMFcsRunsModel.OrmFcsRunRootInfo
        Get
            Return mOrmFcsRunRootInfo
        End Get
        Set(ByVal value As ORMFcsRunsModel.OrmFcsRunRootInfo)
            mOrmFcsRunRootInfo = value
        End Set
    End Property

    Private Sub DataGridTableViewUpdateDatabaseEventHandler()

        DBAllTables.MyDataTable = DataGridTableView.MyDataTable
        DBAllTables.UpdateDatabase()

        '        OrmFcsRunRootInfo = New ORMFcsRunsModel.OrmFcsRunRootInfo
        '        OrmFcsRunRootInfo.UpdateDatabase(DataGridTableView.MyDataTable)

    End Sub


    ' xyzzy
    Private Sub DataGridTableViewChangeTableEventHandler()

        DataGridTableView.Status = String.Format("Loading {0}...", DataGridTableView.CurrentTable)
        DataGridTableView.Form.ReflectStatus()
        DBAllTables = New DBMaintenanceModel.DBAllTables
        DBAllTables.CurrentQueryState = DataGridTableView.CurrentQueryState
        DBAllTables.TableName = DataGridTableView.CurrentTable
        DBAllTables.RetrieveCurrentTable()
        DataGridTableView.MyDataTable = DBAllTables.MyDataTable
        DataGridTableView.Form.ReflectDataTable()
        DataGridTableView.Status =
            String.Format("Loaded {0} rows of {1}", DataGridTableView.MyDataTable.Rows.Count, DBAllTables.CurrentRowCount)
        DataGridTableView.Form.ReflectStatus()

    End Sub

    ' xyzzy load database
    Private Sub DataGridTableViewLoadEventHandler()

        DBTables = New DBAccessModel.DBTables

        DataGridTableView.TableList = (From row In DBTables.TableInfoList Order By row.TableSize Descending Select row.TableName).ToList
        Dim info = DBTables.TableInfoList


        DataGridTableView.Form.ReflectTableList()

    End Sub

    Public Sub LaunchTableThread()

        TableThread = New Threading.Thread(New Threading.ThreadStart(AddressOf OpenPresenter))
        TableThread.Name = "Table Form"
        TableThread.Start()

    End Sub

    Private mDBTables As DBAccessModel.DBTables

    Public Sub New()

    End Sub

    Public Property DBTables() As DBAccessModel.DBTables
        Get
            Return mDBTables
        End Get
        Set(ByVal value As DBAccessModel.DBTables)
            mDBTables = value
        End Set
    End Property

    Private Sub DatabaseConfigViewLoadEventHandler()

        DBTables = New DBAccessModel.DBTables
        DatabaseConfigView.TableList = DBTables.DBTableList
        DatabaseConfigView.Form.ReflectTableList()


    End Sub

End Class
