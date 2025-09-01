Public Class DivaRestoreDates

    Private mCurrentYear As String
    Public ReadOnly Property CurrentYear() As String
        Get
            Return mCurrentYear
        End Get
    End Property

    Public Sub New(year As String)

        mCurrentYear = year
        mDivaRestoreYear = New DivaRestoreYear(year)

    End Sub

    Public Class DateInfoComparer

        Implements IComparer(Of DateInfo)

        Public Function Compare(x As DateInfo, y As DateInfo) As Integer Implements IComparer(Of DateInfo).Compare
            Return New CaseInsensitiveComparer().Compare(
                         y.ExperDate, x.ExperDate)
        End Function
    End Class

    Public Class DateInfo

        Private mFullPath As String
        Public ReadOnly Property FullPath As String
            Get
                Return mFullPath
            End Get
        End Property

        Private mExperDate As String
        Public ReadOnly Property ExperDate As String
            Get
                Return mExperDate
            End Get
        End Property
        Public Sub New(path As String)

            mFullPath = path
            mExperDate = System.IO.Path.GetFileNameWithoutExtension(path)

        End Sub

    End Class


    Private mUniqueDates = Nothing
    Public ReadOnly Property UniqueDates As List(Of String)
        Get
            If mUniqueDates Is Nothing Then SortByDate()
            Return mUniqueDates
        End Get
    End Property

    Private Sub SortByDate()

        Dim tmp = New List(Of String)
        mUniqueDates = New List(Of String)
        For Each newitem In DateInfoList
            If Not mUniqueDates.Contains(newitem.ExperDate) Then mUniqueDates.Add(newitem.ExperDate)
            tmp.Add(newitem.FullPath)
        Next

        mDivaRestoreDatePathList = New List(Of String)
        For Each sorteditem In tmp
            mDivaRestoreDatePathList.add(sorteditem)
        Next

    End Sub

    Public Sub LoadDataInfoList()

        mDateInfoList = New List(Of DateInfo)

        For Each item In DivaRestoreDatePathList
            mDateInfoList.Add(New DateInfo(item))
        Next
        mDateInfoList.Sort(New DateInfoComparer)

    End Sub

    Private mDateInfoList = Nothing
    Public ReadOnly Property DateInfoList() As List(Of DateInfo)
        Get
            If mDateInfoList Is Nothing Then LoadDataInfoList()
            Return mDateInfoList
        End Get
    End Property

    Private mDivaRestoreYear As DivaRestoreYear
    Public ReadOnly Property DivaRestoreYear() As DivaRestoreYear
        Get
            Return mDivaRestoreYear
        End Get
    End Property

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
    Public Sub LaunchScanDates()

        DivaScanThread = New Threading.Thread(New Threading.ThreadStart(AddressOf ScanDates))
        DivaScanThread.Name = "Scan Year"
        DivaScanThread.Start()

    End Sub

    Public Event ScanEvent(status As String)
    Public Event ScanDateEvent(status As String)
    Public Event ScanDatesDoneEvent(cnt As Integer)

    Private Sub LoadDatesList()

        mDivaRestoreDatePathList = New List(Of String)
        If HelperClasses.Utility.Create_Tree(DatesFileServerRoot) Then
            If System.IO.File.Exists(DatesXmlFileSpec) Then
                DivaRestoreXMLStore = New DivaRestoreXMLStore(DatesXmlFileSpec)
                DivaRestoreXMLStore.Deserialize()
                If DivaRestoreXMLStore.ConfigInfoList IsNot Nothing Then
                    mDivaRestoreDatePathList = DivaRestoreXMLStore.ConfigInfoList(0).ValueList
                End If
            End If
        End If

    End Sub

    Private mDivaRestoreDatePathList = Nothing
    Public ReadOnly Property DivaRestoreDatePathList() As List(Of String)
        Get
            If mDivaRestoreDatePathList Is Nothing Then LoadDatesList()
            Return mDivaRestoreDatePathList
        End Get
    End Property
    Private mDatesFileServerRoot = Nothing
    Public ReadOnly Property DatesFileServerRoot() As String
        Get
            If mDatesFileServerRoot Is Nothing Then mDatesFileServerRoot = System.IO.Path.Combine(DivaRestoreYear.YearListPath, "Dates")
            Return mDatesFileServerRoot
        End Get
    End Property

    Private mDatesXmlFileSpec = Nothing
    Public ReadOnly Property DatesXmlFileSpec() As String
        Get
            If mDatesXmlFileSpec Is Nothing Then mDatesXmlFileSpec = System.IO.Path.Combine(DatesFileServerRoot, String.Format("Dates.xml"))
            Return mDatesXmlFileSpec
        End Get
    End Property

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
            If mDivaRestoreConfigInfo Is Nothing Then mDivaRestoreConfigInfo = New DivaRestoreConfigInfo("DateList", DivaRestoreDatePathList)
            Return mDivaRestoreConfigInfo
        End Get
        Set(ByVal value As DivaRestoreConfigInfo)
            mDivaRestoreConfigInfo = value
        End Set
    End Property

    Public Sub SaveDateList()

        '        FcsRunConfig = New FcsRunConfigModel.FcsRunConfig
        If HelperClasses.Utility.Create_Tree(DatesFileServerRoot) Then
            DivaRestoreXMLStore = New DivaRestoreXMLStore(DatesXmlFileSpec)
            DivaRestoreXMLStore.ConfigInfoList = New List(Of DivaRestoreConfigInfo)
            DivaRestoreXMLStore.ConfigInfoList.Add(DivaRestoreConfigInfo)
            DivaRestoreXMLStore.Serializing()
        End If

        Dim info = DivaExperConfigModel.DivaExperListConfig.ServerDivaExperListRoot

    End Sub

    Public Sub ScanDates()

        mDivaRestoreDatePathList = New List(Of String)
        For Each root In DivaRestoreYear.DivaRestoreByYearPathList
            For Each user In System.IO.Directory.GetDirectories(root)
                RaiseEvent ScanEvent(user)
                Try
                    mDivaRestoreDatePathList.Add(user)
                    RaiseEvent ScanDateEvent(user)
                Catch ex As Exception

                End Try
            Next
        Next
        SortByDate()
        SaveDateList()
        RaiseEvent ScanDatesDoneEvent(mDivaRestoreDatePathList.Count)

    End Sub



End Class
