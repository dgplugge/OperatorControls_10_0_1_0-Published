Public Class DivaRestoreYear

    Private mCurrentYear As String
    Public ReadOnly Property CurrentYear() As String
        Get
            Return mCurrentYear
        End Get
    End Property

    Public Sub New(year As String)

        mCurrentYear = year

    End Sub

    Private mDivaScanThread As Threading.Thread
    Public Property DivaScanThread() As Threading.Thread
        Get
            Return mDivaScanThread
        End Get
        Set(ByVal value As Threading.Thread)
            mDivaScanThread = value
        End Set
    End Property
    ' dgp rev 8/31/2010 
    Public Sub LaunchScanYear()

        DivaScanThread = New Threading.Thread(New Threading.ThreadStart(AddressOf ScanForYear))
        DivaScanThread.Name = "Scan Year"
        DivaScanThread.Start()

    End Sub

    Public Event ScanEvent(status As String)
    Public Event ScanYearEvent(status As String)
    Public Event ScanYearDoneEvent(cnt As Integer)

    Private mDivaRestoreXMLStore As DivaRestoreXMLStore
    Public Property DivaRestoreXMLStore() As DivaRestoreXMLStore
        Get
            Return mDivaRestoreXMLStore
        End Get
        Set(ByVal value As DivaRestoreXMLStore)
            mDivaRestoreXMLStore = value
        End Set
    End Property

    Private mDivaRestoreConfigInfo = Nothing
    Public Property DivaRestoreConfigInfo() As DivaRestoreConfigInfo
        Get
            If mDivaRestoreConfigInfo Is Nothing Then mDivaRestoreConfigInfo = New DivaRestoreConfigInfo("YearList", DivaRestoreByYearPathList)
            Return mDivaRestoreConfigInfo
        End Get
        Set(ByVal value As DivaRestoreConfigInfo)
            mDivaRestoreConfigInfo = value
        End Set
    End Property

    Public Sub SaveYearList()

        '        FcsRunConfig = New FcsRunConfigModel.FcsRunConfig
        If HelperClasses.Utility.Create_Tree(YearListPath) Then
            DivaRestoreXMLStore = New DivaRestoreXMLStore(YearListFileSpec)
            DivaRestoreXMLStore.ConfigInfoList = New List(Of DivaRestoreConfigInfo)
            DivaRestoreXMLStore.ConfigInfoList.Add(DivaRestoreConfigInfo)
            DivaRestoreXMLStore.Serializing()
        End If

        Dim info = DivaExperConfigModel.DivaExperListConfig.ServerDivaExperListRoot

    End Sub

    Private Sub LoadYearList()

        mDivaRestoreByYearPathList = New List(Of String)
        If HelperClasses.Utility.Create_Tree(YearListPath) Then
            If System.IO.File.Exists(YearListFileSpec) Then
                DivaRestoreXMLStore = New DivaRestoreXMLStore(YearListFileSpec)
                DivaRestoreXMLStore.Deserialize()
                If DivaRestoreXMLStore.ConfigInfoList IsNot Nothing Then
                    mDivaRestoreByYearPathList = DivaRestoreXMLStore.ConfigInfoList(0).ValueList
                End If
            End If
        End If

    End Sub

    Private mDivaRestoreByYearPathList = Nothing
    Public ReadOnly Property DivaRestoreByYearPathList() As List(Of String)
        Get
            If mDivaRestoreByYearPathList Is Nothing Then LoadYearList()
            Return mDivaRestoreByYearPathList
        End Get
    End Property

    Private mYearListFileSpec = Nothing
    Public ReadOnly Property YearListFileSpec() As String
        Get
            If mYearListFileSpec Is Nothing Then mYearListFileSpec = System.IO.Path.Combine(YearListPath, String.Format("{0}.xml", CurrentYear.ToString))
            Return mYearListFileSpec
        End Get
    End Property

    Private mYearListPath = Nothing
    Public ReadOnly Property YearListPath() As String
        Get
            If mYearListPath Is Nothing Then
                mYearListPath = System.IO.Path.Combine(DivaExperConfigModel.DivaExperListConfig.ServerDivaExperListRoot, "Years")
                mYearListPath = System.IO.Path.Combine(mYearListPath, CurrentYear.ToString)
            End If
            Return mYearListPath
        End Get
    End Property


    Public Sub ScanForYear()

        mDivaRestoreByYearPathList = New List(Of String)
        For Each root In DivaExperConfigModel.DivaExperConfig.ServerDivaExperList
            For Each machine In System.IO.Directory.GetDirectories(root)
                For Each YearPath In System.IO.Directory.GetDirectories(machine)
                    RaiseEvent ScanEvent(YearPath)
                    Try
                        If System.IO.Path.GetFileNameWithoutExtension(YearPath) = CurrentYear Then
                            mDivaRestoreByYearPathList.Add(YearPath)
                            RaiseEvent ScanYearEvent(YearPath)
                        End If
                    Catch ex As Exception

                    End Try
                Next
            Next
        Next
        SaveYearList()
        RaiseEvent ScanYearDoneEvent(mDivaRestoreByYearPathList.Count)

    End Sub

End Class
