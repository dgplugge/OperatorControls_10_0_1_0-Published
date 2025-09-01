Public Class RunTrackerServerRoots


    Private mDBFcsRunPaths As DBAccessModel.DBFcsRunPaths
    Public Property DBFcsRunPaths() As DBAccessModel.DBFcsRunPaths
        Get
            Return mDBFcsRunPaths
        End Get
        Set(ByVal value As DBAccessModel.DBFcsRunPaths)
            mDBFcsRunPaths = value
        End Set
    End Property


    Private mFcsRunRoots = Nothing
    Public ReadOnly Property FcsRunRoots() As List(Of String)
        Get
            If mFcsRunRoots Is Nothing Then
                DBFcsRunPaths = New DBAccessModel.DBFcsRunPaths
                mFcsRunRoots = DBFcsRunPaths.PathList
            End If
            Return mFcsRunRoots
        End Get
    End Property


    Private mOrmFcsRunRootInfo As ORMFcsRunsModel.OrmFcsRunRootInfo
    Public Property OrmFcsRunRootInfo() As ORMFcsRunsModel.OrmFcsRunRootInfo
        Get
            Return mOrmFcsRunRootInfo
        End Get
        Set(ByVal value As ORMFcsRunsModel.OrmFcsRunRootInfo)
            mOrmFcsRunRootInfo = value
        End Set
    End Property

    Public Sub InitializeFcsRunRoots()

        Dim item = "\\ncifs-eib-p.nci.nih.gov\Group04\EIB\NCIEIBFlowlabRoot\GlobalUserRoot\Users"
        OrmFcsRunRootInfo = New ORMFcsRunsModel.OrmFcsRunRootInfo(item)
        OrmFcsRunRootInfo.FcsRunRootInfo.SearchFlag = True
        OrmFcsRunRootInfo.FcsRunRootInfo.UploadFlag = False
        OrmFcsRunRootInfo.FcsRunRootInfo.FormatString = DBTableClasses.FormatString.FcsRunFormat.Isilon
        OrmFcsRunRootInfo.InsertFcsRunRootInfo()

        For Each item In FcsRunRoots
            OrmFcsRunRootInfo = New ORMFcsRunsModel.OrmFcsRunRootInfo(item)
            OrmFcsRunRootInfo.FcsRunRootInfo.SearchFlag = True
            OrmFcsRunRootInfo.FcsRunRootInfo.UploadFlag = False
            OrmFcsRunRootInfo.FcsRunRootInfo.FormatString = DBTableClasses.FormatString.FcsRunFormat.FlowServer
            OrmFcsRunRootInfo.InsertFcsRunRootInfo()
        Next

    End Sub

End Class
