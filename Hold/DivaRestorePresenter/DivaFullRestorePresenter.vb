Imports DivaServerLibrary

Public Class DivaFullRestorePresenter

    Private mFullScanRestoreView = Nothing
    Public Property FullScanRestoreView() As DivaRestoreView.FullScanRestoreView
        Get
            If mFullScanRestoreView Is Nothing Then mFullScanRestoreView = New DivaRestoreView.FullScanRestoreView
            Return mFullScanRestoreView
        End Get
        Set(ByVal value As DivaRestoreView.FullScanRestoreView)
            mFullScanRestoreView = value
        End Set
    End Property

    Public Sub OpenForm()

        AddHandler FullScanRestoreView.LoadEvent, AddressOf LoadEventHandler
        AddHandler FullScanRestoreView.YearEvent, AddressOf YearEventHandler
        AddHandler FullScanRestoreView.YYYYMMDDEvent, AddressOf YYYYMMDDEventHandler
        AddHandler FullScanRestoreView.UserEvent, AddressOf UserEventHandler
        AddHandler FullScanRestoreView.MachineEvent, AddressOf MachineEventHandler
        AddHandler FullScanRestoreView.RestoreEvent, AddressOf RestoreEventHandler

        FullScanRestoreView.OpenForm()

    End Sub

    Public Event DivaDownloadFormEvent()
    Public Sub TriggerDivaDownloadFormEvent()

        RaiseEvent DivaDownloadFormEvent()

    End Sub

    Private mDivaServerScan = Nothing
    Public ReadOnly Property DivaServerScan() As DivaServerLibrary.DivaServerScan
        Get
            If mDivaServerScan Is Nothing Then mDivaServerScan = New DivaServerLibrary.DivaServerScan
            Return mDivaServerScan
        End Get
    End Property

    Private Sub LoadEventHandler()

        FullScanRestoreView.Version = String.Format("{0} - {1}", HelperClasses.VerInfo.AssemblyName, HelperClasses.VerInfo.AssemblyVersion)
        FullScanRestoreView.Form.ReflectVersion()

        FullScanRestoreView.CurrentIndex = -1
        FullScanRestoreView.AllYears = DivaServerScan.AllYears
        FullScanRestoreView.Form.ReflectAllyears()
        FullScanRestoreView.AllMachines = DivaServerScan.AllMachines
        FullScanRestoreView.Form.ReflectAllMachines()

    End Sub

    Private Sub YearEventHandler()

        DivaServerScan.CurrentFilterYear = FullScanRestoreView.CurrentFilterYear
        FullScanRestoreView.CurrentYYYYMMDDList = DivaServerScan.CurrentYYYYMMDDList
        FullScanRestoreView.Form.ReflectYYYYMMDD()

    End Sub

    Private Sub YYYYMMDDEventHandler()

        DivaServerScan.CurrentFilterYYYYMMDD = FullScanRestoreView.CurrentFilterYYYYMMDD
        FullScanRestoreView.Users = DivaServerScan.CurrentUserList
        FullScanRestoreView.Form.ReflectUsers()
        FullScanRestoreView.CurrentRunList = DivaServerScan.CurrentRunList
        FullScanRestoreView.Form.ReflectRuns()

    End Sub

    Private mDivaExperInfo As DivaServerLibrary.DivaExperInfo
    Public Property DivaExperInfo() As DivaServerLibrary.DivaExperInfo
        Get
            Return mDivaExperInfo
        End Get
        Set(ByVal value As DivaServerLibrary.DivaExperInfo)
            mDivaExperInfo = value
        End Set
    End Property

    Private Sub UserEventHandler()

        DivaServerScan.CurrentResultsIndex = FullScanRestoreView.CurrentIndex

        If System.IO.Directory.Exists(DivaServerScan.CurrentResults) Then
            DivaExperInfo = New DivaServerLibrary.DivaExperInfo(DivaServerScan.CurrentResults)
            If Not DivaExperInfo.DivaXmlExperimentList.Count = 0 Then
                FullScanRestoreView.DivaInfoHash = DivaExperInfo.DivaXmlExperimentList(DivaExperInfo.DivaXmlExperimentList.Keys(0))
                FullScanRestoreView.Form.ReflectInfoHash()
            Else
                MsgBox(DivaExperInfo.XmlError, MsgBoxStyle.Information)
            End If
        End If

        FullScanRestoreView.RestoreReady = System.IO.Directory.Exists(DivaServerScan.CurrentResults)
        FullScanRestoreView.Form.ReflectRestoreReady()

    End Sub

    Private Sub MachineEventHandler()

        DivaServerScan.CurrentFilterMachine = FullScanRestoreView.CurrentFilterMachine
        FullScanRestoreView.CurrentYYYYMMDDList = DivaServerScan.CurrentYYYYMMDDList
        FullScanRestoreView.Form.ReflectYYYYMMDD()

    End Sub

    Private mSourcePath As String
    Public Property SourcePath() As String
        Get
            Return mSourcePath
        End Get
        Set(ByVal value As String)
            mSourcePath = value
        End Set
    End Property

    Private Sub RestoreEventHandler()

        SourcePath = DivaServerScan.CurrentResults
        RaiseEvent DivaDownloadFormEvent()

        DivaServerScan.RestorePath = DivaServerScan.CurrentResults

    End Sub

End Class
