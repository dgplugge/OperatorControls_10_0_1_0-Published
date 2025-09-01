Public Class DivaScanXmlLists

    Private mPersistentList As PersistentXmlList
    Public Property PersistentList() As PersistentXmlList
        Get
            Return mPersistentList
        End Get
        Set(ByVal value As PersistentXmlList)
            mPersistentList = value
        End Set
    End Property

    Private mExperServerRoots = Nothing
    Public ReadOnly Property ExperServerRoots() As DBAccessModel.DBExperPaths
        Get
            If mExperServerRoots Is Nothing Then mExperServerRoots = New DBAccessModel.DBExperPaths
            Return mExperServerRoots
        End Get
    End Property


    Private Function ReturnListFiles() As List(Of String)

        ReturnListFiles = New List(Of String)
        For Each item In ExperServerRoots.PathList
            Dim info = String.Format("\\ncifs-eib-p.nci.nih.gov\Group04\EIB\NCIEIBFlowlabRoot\Databases\FcsRuns\{0}.xml", item.GetHashCode)
            ReturnListFiles.Add(info)
        Next

    End Function

    Private Function LoadAllDirectScans() As List(Of String)

            Dim filelist = ReturnListFiles()

            PersistentList = New PersistentXmlList(filelist(0))
            LoadAllDirectScans = PersistentList.PathList
            For idx = 1 To filelist.Count - 1
                PersistentList = New PersistentXmlList(filelist(idx))
                LoadAllDirectScans = PersistentList.PathList.Concat(LoadAllDirectScans).ToList
            Next

        End Function

        Private mAllDirectScanList = Nothing
        Public ReadOnly Property AllDirectScanList() As List(Of String)
            Get
                If mAllDirectScanList Is Nothing Then mAllDirectScanList = LoadAllDirectScans()
                Return mAllDirectScanList
            End Get
        End Property


    End Class

