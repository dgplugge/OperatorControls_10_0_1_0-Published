Public Class OrmFcsRunRootInfo

    Private mFcsRunRootPath As String
    Public ReadOnly Property FcsRunRootPath() As String
        Get
            Return mFcsRunRootPath
        End Get
    End Property
    Public Sub New()

    End Sub

    Public Sub New(path As String)

        mFcsRunRootPath = path
        mFcsRunRootInfo = New DBTableClasses.FcsRunRootInfo(mFcsRunRootPath)

    End Sub

    Private mFcsRunRootInfo As DBTableClasses.FcsRunRootInfo
    Public Property FcsRunRootInfo() As DBTableClasses.FcsRunRootInfo
        Get
            Return mFcsRunRootInfo
        End Get
        Set(ByVal value As DBTableClasses.FcsRunRootInfo)
            mFcsRunRootInfo = value
        End Set
    End Property

    Private mFcsRunRootInsert As DBFcsRunsModel.DBInsertFcsRunRootInfo
    Public Property FcsRunRootInsert() As DBFcsRunsModel.DBInsertFcsRunRootInfo
        Get
            Return mFcsRunRootInsert
        End Get
        Set(ByVal value As DBFcsRunsModel.DBInsertFcsRunRootInfo)
            mFcsRunRootInsert = value
        End Set
    End Property

    Private mMyDataTable As DataTable
    Public Property MyDataTable() As DataTable
        Get
            Return mMyDataTable
        End Get
        Set(ByVal value As DataTable)
            mMyDataTable = value
        End Set
    End Property


    Public Sub UpdateDatabase(tbl As DataTable)

        mMyDataTable = tbl


    End Sub

    Public Sub InsertFcsRunRootInfo()

        FcsRunRootInsert = New DBFcsRunsModel.DBInsertFcsRunRootInfo()
        FcsRunRootInsert.InsertUserPath(FcsRunRootInfo)

    End Sub

End Class
