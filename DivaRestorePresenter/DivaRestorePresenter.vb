Imports DivaLibrary
Imports HelperClasses

Public Class DivaRestorePresenter

    Private mDivaRestoreView = Nothing
    Public ReadOnly Property DivaRestoreView() As DivaRestoreView.DivaRestoreView
        Get
            If mDivaRestoreView Is Nothing Then mDivaRestoreView = New DivaRestoreView.DivaRestoreView
            Return mDivaRestoreView
        End Get
    End Property

    Private mFullDivaTableAdapter = Nothing
    Public ReadOnly Property FullDivaTableAdapter() As DivaRestoreModel.FCSRunsSamplesDataSetTableAdapters.FullDivaTableTableAdapter
        Get
            If mFullDivaTableAdapter Is Nothing Then mFullDivaTableAdapter = New DivaRestoreModel.FCSRunsSamplesDataSetTableAdapters.FullDivaTableTableAdapter
            Return mFullDivaTableAdapter
        End Get
    End Property

    Public Sub OpenForm()


        DivaRestoreView.CurrentYear = Now.Year
        '        DivaRestoreView.YearsList = DivaRestoreModel.DivaRestoreConstaints.YearsList
        Dim rows = FullDivaTableAdapter.GetDataByYears
        DivaRestoreView.YearsList = (From row In rows Select row.DivaYear).ToList

        AddHandler DivaRestoreView.LoadEvent, AddressOf DivaRestoreViewLoadEventHandler
        AddHandler DivaRestoreView.YearEvent, AddressOf DivaRestoreViewYearEventHandler
        AddHandler DivaRestoreView.YYYYMMDDEvent, AddressOf DivaRestoreViewYYYYMMDDEventHandler
        AddHandler DivaRestoreView.UserEvent, AddressOf DivaRestoreViewUserEventHandler
        AddHandler DivaRestoreView.RunEvent, AddressOf DivaRestoreViewRunEventHandler
        AddHandler DivaRestoreView.RestoreEvent, AddressOf DivaRestoreViewRestoreEventHandler
        AddHandler DivaRestoreView.ScanEvent, AddressOf DivaRestoreViewScanEventHandler
        DivaRestoreView.OpenForm()

    End Sub

    Private Sub DivaRestoreViewScanEventHandler()

        DivaRestoreView.Form.ReflectFormClear()
        DivaUserPaths = New DivaDBRestoreModel.DivaUserPaths(DivaRestoreView.CurrentYear)
        '       AddHandler DivaExperYear.ScanYearEvent, AddressOf DivaExperYearScanYearEventHandler
        '        AddHandler DivaUserPaths.ScanEvent, AddressOf DivaExperYearScanEventHandler
        AddHandler DivaUserPaths.ScanYearDoneEvent, AddressOf DivaExperYearScanYearDoneEventHandler
        DivaUserPaths.LaunchScanYear()

    End Sub

    Private Sub DivaExperYearScanYearDoneEventHandler(cnt As Integer)

        DivaRestoreView.Status = String.Format("{0} year paths found", cnt)
        DivaRestoreView.Form.ReflectScanEvent()

        DivaRestoreView.Form.ReflectFormClear()

        DivaExperYear = New DivaDBRestoreModel.DivaRestoreYear(DivaRestoreView.CurrentYear)
        AddHandler DivaExperYear.ScanEvent, AddressOf DivaExperDatesScanDatesEventHandler
        AddHandler DivaExperYear.ScanYearDoneEvent, AddressOf DivaExperDatesScanYearsDoneEventHandler
        DivaExperYear.LaunchScanYear()

    End Sub

    Private Sub DivaExperDatesScanYearsDoneEventHandler(cnt As Integer)

        DivaRestoreView.Status = String.Format("{0} date paths found", cnt)
        DivaRestoreView.Form.ReflectScanEvent()

        DivaRestoreView.Form.ReflectFormClear()

        DivaExperDates = New DivaDBRestoreModel.DivaRestoreDates(DivaRestoreView.CurrentYear)

        AddHandler DivaExperDates.ScanEvent, AddressOf DivaExperDatesScanDatesEventHandler
        AddHandler DivaExperDates.ScanDatesDoneEvent, AddressOf DivaExperDatesScanDatesDoneEventHandler

        DivaExperDates.LaunchScanDates()

    End Sub

    Private Sub DivaExperDatesScanDatesDoneEventHandler(cnt As Integer)

        DivaRestoreView.UniqueDates = DivaExperDates.UniqueDates
        DivaRestoreView.Form.ReflectRestoreUniqueDatesList()

    End Sub

    Private Sub DivaExperDatesScanDatesEventHandler(status As String)

        DivaRestoreView.Status = status
        DivaRestoreView.Form.ReflectScanEvent()

    End Sub

    Private Sub DivaExperYearScanEventHandler(status As String)

        DivaRestoreView.Status = status
        DivaRestoreView.Form.ReflectScanEvent()

    End Sub

    Private mExperDownloadPresenter = Nothing
    Public Property ExperDownloadPresenter() As ExperDownloadPresenter
        Get
            '            If mExperDownloadPresenter Is Nothing Then mExperDownloadPresenter = New ExperDownloadPresenter
            Return mExperDownloadPresenter
        End Get
        Set(value As ExperDownloadPresenter)
            mExperDownloadPresenter = value
        End Set
    End Property

    Private Sub DivaRestoreViewRestoreEventHandler()

        ExperDownloadPresenter = New ExperDownloadPresenter
        ExperDownloadPresenter.DivaExperInfo = DivaExperInfo
        ExperDownloadPresenter.ExperimentSource = DivaRestoreView.CurrentPath
        ExperDownloadPresenter.OpenForm()

    End Sub

    Private mDivaExperInfo As DivaRestoreModel.DivaRestoreExperInfo
    Public Property DivaExperInfo() As DivaRestoreModel.DivaRestoreExperInfo
        Get
            Return mDivaExperInfo
        End Get
        Set(ByVal value As DivaRestoreModel.DivaRestoreExperInfo)
            mDivaExperInfo = value
        End Set
    End Property

    Private mDivaInfoHash As Hashtable
    Public Property DivaInfoHash() As Hashtable
        Get
            Return mDivaInfoHash
        End Get
        Set(ByVal value As Hashtable)
            mDivaInfoHash = value
        End Set
    End Property

    Private Sub DivaRestoreViewRunEventHandler()


        Dim rows = FullDivaTableAdapter.GetDataByDateUserRun(DivaRestoreView.CurrentUser, DivaRestoreView.CurrentRun, DivaRestoreView.CurrentDate)
        Dim RunInfo = (From row In rows Select row.Cytometer, row.DivaPath, row.DivaYear, row.DivaYYYYMMDD, row.FcsUser, row.RunDate, row.RunNumber, row.Rxxxxx).ToList
        DivaRestoreView.CurrentPath = RunInfo(0).DivaPath

        'DivaRestoreRuns.SetRun(DivaRestoreView.CurrentRun)

        DivaExperInfo = New DivaRestoreModel.DivaRestoreExperInfo(RunInfo(0).DivaPath)
        If Not DivaExperInfo.DivaXmlExperimentList.Count = 0 Then
            DivaInfoHash = DivaExperInfo.DivaXmlExperimentList(DivaExperInfo.DivaXmlExperimentList.Keys(0))
            Dim de As DictionaryEntry
            DivaRestoreView.DivaInfo = New List(Of String)
            For Each de In DivaInfoHash
                DivaRestoreView.DivaInfo.Add(de.Value)
            Next
        Else
            MsgBox(DivaExperInfo.XmlError, MsgBoxStyle.Information)
        End If



        DivaRestoreView.Form.ReflectExperInfo()
        DivaRestoreView.Status = String.Format("{0} files in experiment {1}", DivaExperInfo.FcsFileCount, DivaInfoHash("User"))
        DivaRestoreView.Form.ReflectScanEvent()

    End Sub

    Private mDivaRestoreRuns As DivaDBRestoreModel.DivaRestoreRuns
    Public Property DivaRestoreRuns() As DivaDBRestoreModel.DivaRestoreRuns
        Get
            Return mDivaRestoreRuns
        End Get
        Set(ByVal value As DivaDBRestoreModel.DivaRestoreRuns)
            mDivaRestoreRuns = value
        End Set
    End Property
    Private Sub DivaRestoreViewUserEventHandler()

        'DivaRestoreRuns = New DivaDBRestoreModel.DivaRestoreRuns(DivaRestoreView.CurrentYear)
        'DivaRestoreRuns.SetDate(DivaRestoreView.CurrentDate)
        'DivaRestoreRuns.SetUser(DivaRestoreView.CurrentUser)

        Dim rows = FullDivaTableAdapter.GetDataByUserDateExper(DivaRestoreView.CurrentDate, DivaRestoreView.CurrentUser)
        DivaRestoreView.UserRunList = (From row In rows Select row.Rxxxxx).ToList
        'DivaRestoreView.UserRunList = DivaRestoreRuns.UserRunList
        DivaRestoreView.Form.ReflectUniqueRuns()

    End Sub

    Private mDivaRestoreUsers As DivaDBRestoreModel.DivaRestoreUsers
    Public Property DivaRestoreUsers() As DivaDBRestoreModel.DivaRestoreUsers
        Get
            Return mDivaRestoreUsers
        End Get
        Set(ByVal value As DivaDBRestoreModel.DivaRestoreUsers)
            mDivaRestoreUsers = value
        End Set
    End Property
    Private Sub DivaRestoreViewYYYYMMDDEventHandler()

        'DivaRestoreUsers = New DivaDBRestoreModel.DivaRestoreUsers(DivaRestoreView.CurrentYear)
        'DivaRestoreUsers.SetDate(DivaRestoreView.CurrentDate)

        'DivaRestoreView.UniqueDisplayUsers = DivaRestoreUsers.UniqueDisplayUsers
        Dim rows = FullDivaTableAdapter.GetDataByUsersByDate(DivaRestoreView.CurrentDate)
        DivaRestoreView.UniqueDisplayUsers = (From row In rows Select row.FcsUser).ToList

        DivaRestoreView.Form.ReflectUniqueUsers()

    End Sub

    Private mDivaUserPaths As DivaDBRestoreModel.DivaUserPaths
    Public Property DivaUserPaths() As DivaDBRestoreModel.DivaUserPaths
        Get
            Return mDivaUserPaths
        End Get
        Set(ByVal value As DivaDBRestoreModel.DivaUserPaths)
            mDivaUserPaths = value
        End Set
    End Property

    Private mDivaExperDates As DivaDBRestoreModel.DivaRestoreDates
    Public Property DivaExperDates() As DivaDBRestoreModel.DivaRestoreDates
        Get
            Return mDivaExperDates
        End Get
        Set(ByVal value As DivaDBRestoreModel.DivaRestoreDates)
            mDivaExperDates = value
        End Set
    End Property

    Private mDivaExperYear As DivaDBRestoreModel.DivaRestoreYear
    Public Property DivaExperYear() As DivaDBRestoreModel.DivaRestoreYear
        Get
            Return mDivaExperYear
        End Get
        Set(ByVal value As DivaDBRestoreModel.DivaRestoreYear)
            mDivaExperYear = value
        End Set
    End Property
    Private Sub DivaRestoreViewYearEventHandler()

        DivaRestoreView.Form.ReflectFormClear()

        'DivaExperYear = New DivaDBRestoreModel.DivaRestoreYear(DivaRestoreView.CurrentYear)

        Dim rows = FullDivaTableAdapter.GetDataByDatesYYYYMMDD(DivaRestoreView.CurrentYear)
        DivaRestoreView.UniqueDates = (From row In rows Select row.DivaYYYYMMDD).ToList

        'DivaExperDates = New DivaDBRestoreModel.DivaRestoreDates(DivaRestoreView.CurrentYear)

        'DivaRestoreView.UniqueDates = DivaExperDates.UniqueDates
        DivaRestoreView.Form.ReflectRestoreUniqueDatesList()


    End Sub

    Private Sub DivaRestoreViewLoadEventHandler()

        DivaRestoreView.Form.ReflectYears()

    End Sub

End Class
