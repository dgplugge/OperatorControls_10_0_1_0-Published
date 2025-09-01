Imports HelperClasses

Module MainFlowDataPlot

    '    Private MainPVWaveConfigurationPresenter As PVWaveConfigurationPresenter.PVWaveConfigurationPresenter
    '    Private MainFlowWorkPresenter As FlowWorkPresenter.FlowWorkPresenter
    Private MainDataPresenter As FlowDataPresenter.FlowDataPresenter
    '    Private MainDistributionPresenter As FlowDistributionPresenter.FlowDistributionPresenter
    '    Private MainPVWavePresenter As FlowPVWavePresenter.FlowPVWavePresenter

    '    Private objPVWave As PVWaveLibrary.PVWave
    '
    '    Private Sub TestPVWaveEventHandler()
    '
    '        objPVWave = New PVWaveLibrary.PVWave
    '        objPVWave.UpdateWaveExe(PVWaveLibrary.PVWaveLicense.HighestWavePath())
    '        objPVWave.Start_PVW()
    '
    '    End Sub
    '
    '    Public Sub MainPVWaveTest()
    '
    '        MainPVWavePresenter = New FlowPVWavePresenter.FlowPVWavePresenter
    '        AddHandler MainPVWavePresenter.TestPVWaveEvent, AddressOf TestPVWaveEventHandler
    '
    '        MainPVWavePresenter.DisplayConfiguration()
    '
    '    End Sub
    '
    '
    '    Public Sub MainPVWave()
    '
    '        MainPVWaveConfigurationPresenter = New PVWaveConfigurationPresenter.PVWaveConfigurationPresenter
    '        AddHandler MainPVWaveConfigurationPresenter.TestPVWaveEvent, AddressOf TestPVWaveEventHandler
    '
    '        MainPVWaveConfigurationPresenter.DisplayConfiguration()
    '
    '    End Sub
    '
    '    Private Sub RemoveData()
    '
    '        Try
    '            System.IO.Directory.Delete("D:\FlowRoot\Data", True)
    '            System.IO.Directory.Delete("D:\FlowRoot\Data\E20200198_16-Apr-12_14!28", True)
    '        Catch ex As Exception
    '
    '        End Try
    '
    '    End Sub
    '
    '    Public Sub MainDistribution()
    '
    '        MainDistributionPresenter = New FlowDistributionPresenter.FlowDistributionPresenter
    '        AddHandler MainDistributionPresenter.FlowDistributionAddRunEvent, AddressOf FlowDistributionEventHandler
    '
    '        MainDistributionPresenter.DisplayDistribution()
    '
    '        '        RemoveData()
    '
    '    End Sub
    '
    Public Sub MainData()

        MainDataPresenter = New FlowDataPresenter.FlowDataPresenter
        AddHandler MainDataPresenter.FlowDataAddRunEvent, AddressOf FlowDataEventHandler
        AddHandler MainDataPresenter.LoadEvent, AddressOf LoadEventHandler

        MainDataPresenter.OpenForm()

        '        RemoveData()

    End Sub
    '
    '    Public Sub MainWork()
    '
    '        MainFlowWorkPresenter = New FlowWorkPresenter.FlowWorkPresenter
    '        AddHandler MainFlowWorkPresenter.FlowWorkEvent, AddressOf FlowWorkEventHandler
    '
    '        MainFlowWorkPresenter.DisplayConfiguration()
    '
    '    End Sub
    '
    Public Sub Main()

        UnhandledExceptionManager.AddHandler()

        MainData()
        'MainDistribution()
        '       MainPVWaveTest()
        '      MainWork()

        Application.Exit()

    End Sub

    '    Private Function AddNewRun(path)
    '
    '
    '
    '    End Function
    '
    '    Private Sub FlowDataEventHandler(path As String)
    '
    '        If AddNewRun(path) Then
    '
    '        End If
    '
    '    End Sub
    '
    '
    '    Private Sub FlowWorkEventHandler()
    '
    '

    '
    '    End Sub
    '

    Private Sub FlowDataEventHandler(newrun As String)



    End Sub

    Private Sub LoadEventHandler()



    End Sub


End Module

