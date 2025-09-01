Imports System.Security.Policy
Imports FastScanModel

Public Class FcsFileInfoPresenter

    Private mFcsFileInfoView = Nothing
    Public ReadOnly Property FcsFileInfoView() As FcsFileInfoView.FcsFileInfoView
        Get
            If mFcsFileInfoView Is Nothing Then mFcsFileInfoView = New FcsFileInfoView.FcsFileInfoView
            Return mFcsFileInfoView
        End Get
    End Property

    Public Sub OpenPresenter()

        AddHandler FcsFileInfoView.LoadEvent, AddressOf FcsFileInfoViewLoadEventHandler
        AddHandler FcsFileInfoView.SelectLocalRun, AddressOf FcsFileInfoViewSelectLocalRunHandler
        AddHandler FcsFileInfoView.SelectLocalFile, AddressOf FcsFileInfoViewSelectLocalFileHandler

        AddHandler FcsFileInfoView.DisplayFileEvent, AddressOf FcsFileInfoViewDisplayFileEventHandler

        AddHandler FcsFileInfoView.ChangeUserServerEvent, AddressOf FcsFileInfoViewChangeUserServerEventHandler

        AddHandler FcsFileInfoView.SelectServerRunEvent, AddressOf FcsFileInfoViewSelectServerRunEventHandler
        AddHandler FcsFileInfoView.SelectServerFileEvent, AddressOf FcsFileInfoViewSelectServerFileEventHandler

        AddHandler FcsFileInfoView.DataPlotRunEvent, AddressOf FcsFileInfoViewDataPlotRunEventHandler

        FcsFileInfoView.OpenForm()

    End Sub

    Private mFlowDataPresenter As FlowDataPresenter.FlowDataPresenter = New FlowDataPresenter.FlowDataPresenter
    Public ReadOnly Property FlowDataPresenter() As FlowDataPresenter.FlowDataPresenter
        Get
            Return mFlowDataPresenter
        End Get
    End Property

    Private Sub FcsFileInfoViewDataPlotRunEventHandler()

        If FlowDataPresenter.InitialPresenter Then
            AddHandler FlowDataPresenter.FlowDataAddRunEvent, AddressOf FlowDataEventHandler
            AddHandler FlowDataPresenter.LoadEvent, AddressOf LoadEventHandler
        End If

        FlowDataPresenter.CurrentRunList.Add(FcsFileInfoView.CurrentServerRun)
        FlowDataPresenter.OpenForm()

    End Sub

    Private Sub LoadEventHandler()



    End Sub

    Private Sub FlowDataEventHandler(newrun As String)



    End Sub

    Private Sub FcsFileInfoViewSelectServerFileEventHandler()

        FcsFileInfoView.CurrentServerFile = FcsFileInfoView.ServerFileSpecList(FcsFileInfoView.CurrentServerFileIndex)
        If FcsFileInfoView.LocalFlag Then
            FcsFileInfoView.Form.SetServerFlag()
        Else
            DisplayCurrentFile(FcsFileInfoView.CurrentServerFile)
        End If

    End Sub

    Private Sub FcsFileInfoViewSelectServerRunEventHandler()

        FcsFileInfoView.CurrentServerRun = FcsFileInfoView.ServerPathList(FcsFileInfoView.CurrentServerRunIndex)
        If System.IO.Directory.Exists(FcsFileInfoView.CurrentServerRun) Then
            FcsFileInfoView.ServerFileSpecList = New List(Of String)
            FcsFileInfoView.ServerFileNameList = New List(Of String)
            For Each item In System.IO.Directory.GetFiles(FcsFileInfoView.CurrentServerRun)
                FcsFileInfoView.ServerFileSpecList.Add(item)
                FcsFileInfoView.ServerFileNameList.Add(System.IO.Path.GetFileName(item))
            Next
            FcsFileInfoView.Form.ReflectServerFileList()
        End If


    End Sub

    Private mFcsRunsUserServer As FcsUploadLogDatabase.FcsRunsUserServer
    Public Property FcsRunsUserServer() As FcsUploadLogDatabase.FcsRunsUserServer
        Get
            Return mFcsRunsUserServer
        End Get
        Set(ByVal value As FcsUploadLogDatabase.FcsRunsUserServer)
            mFcsRunsUserServer = value
        End Set
    End Property

    Private Sub FcsFileInfoViewChangeUserServerEventHandler()

        If FcsFileInfoView.UpdatingUniqueServerListFlag Then Exit Sub

        If FcsFileInfoView.CurrentUser = "" Then Return
        If FcsFileInfoView.UniqueServer = "" Then Return

        FcsRunsUserServer = New FcsUploadLogDatabase.FcsRunsUserServer(FcsFileInfoView.UniqueServer, FcsFileInfoView.CurrentUser)
        FcsFileInfoView.ServerPathList = FcsRunsUserServer.ServerPathList

        FcsFileInfoView.UniqueServers = FcsRunsUserServer.UniqueServerList

        FcsFileInfoView.ServerRunList = FcsRunsUserServer.ServerRunList

        FcsFileInfoView.Form.ReflectServerRuns()

        FcsFileInfoView.UpdatingUniqueServerListFlag = True

        FcsFileInfoView.Form.ReflectUniqueServers()

        FcsFileInfoView.UpdatingUniqueServerListFlag = False

    End Sub

    Private Sub FcsFileInfoViewDisplayFileEventHandler()

        If FcsFileInfoView.LocalFlag Then
            FcsFileInfoView.CurrentLocalFile = FcsFileInfoView.LocalFileSpecList(FcsFileInfoView.CurrentLocalFileIndex)
            DisplayCurrentFile(FcsFileInfoView.CurrentLocalFile)
        Else
            FcsFileInfoView.CurrentServerFile = FcsFileInfoView.ServerFileSpecList(FcsFileInfoView.CurrentServerFileIndex)
            DisplayCurrentFile(FcsFileInfoView.CurrentServerFile)
        End If

    End Sub

    Private Sub FcsFileInfoViewSelectLocalFileHandler()

        FcsFileInfoView.CurrentLocalFile = FcsFileInfoView.LocalFileSpecList(FcsFileInfoView.CurrentLocalFileIndex)

        If Not FcsFileInfoView.LocalFlag Then
            FcsFileInfoView.Form.SetLocalFlag()
        Else
            DisplayCurrentFile(FcsFileInfoView.CurrentLocalFile)
        End If

    End Sub

    Private Sub FcsFileInfoViewSelectLocalRunHandler()

        FcsFileInfoView.CurrentLocalRunPath = FcsFileInfoView.LocalRunPathList(FcsFileInfoView.CurrentLocalRunIndex)
        If System.IO.Directory.Exists(FcsFileInfoView.CurrentLocalRunPath) Then
            FcsFileInfoView.LocalFileSpecList = New List(Of String)
            FcsFileInfoView.LocalFileNameList = New List(Of String)
            For Each item In System.IO.Directory.GetFiles(FcsFileInfoView.CurrentLocalRunPath)
                FcsFileInfoView.LocalFileSpecList.Add(item)
                FcsFileInfoView.LocalFileNameList.Add(System.IO.Path.GetFileName(item))
            Next
            FcsFileInfoView.Form.ReflectLocalFileList()
        End If

    End Sub

    Private mFcsFileInfo As FcsFileInfo.FcsFileInfo
    Public Property FcsFileInfo() As FcsFileInfo.FcsFileInfo
        Get
            Return mFcsFileInfo
        End Get
        Set(ByVal value As FcsFileInfo.FcsFileInfo)
            mFcsFileInfo = value
        End Set
    End Property

    Private Sub DisplayHeaderInfo()

        If FcsFileInfoView.ValidFCSFlag Then
            FcsFileInfoView.Prefix = FcsFileInfo.FcsFilePrefix.PrefixString
            If FcsFileInfoView.ValidFCSFlag Then
                FcsFileInfoView.Form.ReflectPrefix()

                FcsFileInfoView.Version = FcsFileInfo.FcsFilePrefix.Version
                FcsFileInfoView.Form.ReflectVersion()

                FcsFileInfoView.PointerList = FcsFileInfo.FcsFilePrefix.PointerList
                If FcsFileInfoView.ValidFCSFlag Then
                    FcsFileInfoView.Form.ReflectPointerList()
                    FcsFileInfoView.BeginData = -1
                    FcsFileInfoView.EndData = -1
                    If Not FcsFileInfo.FcsFilePrefix.Version = "2.0" Then
                        FcsFileInfoView.BeginData = CLng(FcsFileInfo.FcsFileHeader.Header("$BEGINDATA"))
                        FcsFileInfoView.EndData = CLng(FcsFileInfo.FcsFileHeader.Header("$ENDDATA"))
                    End If
                    FcsFileInfoView.Form.Reflect3Data()
                    FcsFileInfoView.Header = FcsFileInfo.FcsFileHeader.Header
                    FcsFileInfoView.Form.ReflectHeader()
                Else
                    FcsFileInfoView.StatusMessage = FcsFileInfo.FcsFilePrefix.StatusMessage
                    FcsFileInfoView.Form.ReflectStatus()
                End If
            Else
                FcsFileInfoView.StatusMessage = FcsFileInfo.FcsFilePrefix.StatusMessage
                FcsFileInfoView.Form.ReflectStatus()
            End If
        Else
            FcsFileInfoView.StatusMessage = FcsFileInfo.FcsFilePrefix.StatusMessage
            FcsFileInfoView.Form.ReflectStatus()
        End If


    End Sub

    Private mFcsFile As FcsFileInfo.FCS_File
    Public Property FcsFile() As FcsFileInfo.FCS_File
        Get
            Return mFcsFile
        End Get
        Set(ByVal value As FcsFileInfo.FCS_File)
            mFcsFile = value
        End Set
    End Property

    Private mFlowDataOptimizeFile As FlowDataOptimizeModel.FlowDataOptimizeFile
    Public Property FlowDataOptimizeFile() As FlowDataOptimizeModel.FlowDataOptimizeFile
        Get
            Return mFlowDataOptimizeFile
        End Get
        Set(ByVal value As FlowDataOptimizeModel.FlowDataOptimizeFile)
            mFlowDataOptimizeFile = value
        End Set
    End Property

    Private Sub DisplayDataInfo()

        FlowDataOptimizeFile = New FlowDataOptimizeModel.FlowDataOptimizeFile(FcsFileInfoView.CurrentDisplayFcsSpec)

        FcsFileInfoView.ByteStringArray = FlowDataOptimizeFile.ByteStringArray
        FcsFileInfoView.DataArray = FlowDataOptimizeFile.SingleArray

        '        Dim info = FlowDataOptimizeFile.FsFcsFile.

        'Dim ParCnt = FcsFile.Header("$PAR")
        'Dim info1 = FcsFile.Header("$BYTEORD")
        'Dim DataType = FcsFile.Header("$DATATYPE")
        'Dim ByteCnt = FcsFile.Header("$P1B") / 8
        'Dim info4 = FcsFile.Header("$P1R")

        'FcsFileInfoView.ByteStringArray = New List(Of String)
        'FcsFileInfoView.DataArray = New List(Of Object)

        'Dim mybyteArray = FcsFile.Datablock

        'If DataType = "F" And ByteCnt = 4 Then
        '    For startIndex = 0 To ((ParCnt - 1) * ByteCnt) Step ByteCnt
        '        Try
        '            FcsFileInfoView.ByteStringArray.Add(String.Format("{0} {1} {2} {3}",
        '                        String.Format("{0:X2}", mybyteArray(startIndex)),
        '                        String.Format("{0:X2}", mybyteArray(startIndex + 1)),
        '                        String.Format("{0:X2}", mybyteArray(startIndex + 2)),
        '                        String.Format("{0:X2}", mybyteArray(startIndex + 3))))
        '            FcsFileInfoView.DataArray.Add(System.BitConverter.ToSingle(mybyteArray.Reverse.ToArray, startIndex))
        '        Catch ex As Exception

        '        End Try
        '    Next
        'ElseIf DataType = "I" And ByteCnt = 2 Then
        '    For startIndex = 0 To ((ParCnt - 1) * ByteCnt) Step ByteCnt
        '        Try
        '            FcsFileInfoView.ByteStringArray.Add(String.Format("{0} {1}",
        '                        String.Format("{0:X2}", mybyteArray(startIndex)),
        '                        String.Format("{0:X2}", mybyteArray(startIndex + 1))))
        '            FcsFileInfoView.DataArray.Add(System.BitConverter.ToInt16(mybyteArray.Reverse.ToArray, startIndex))
        '        Catch ex As Exception

        '        End Try
        '    Next
        'End If


    End Sub

    Private Sub DisplayCurrentFile(spec As String)

        FcsFileInfoView.CurrentDisplayFcsSpec = spec
        FcsFileInfo = New FcsFileInfo.FcsFileInfo(FcsFileInfoView.CurrentDisplayFcsSpec)

        FcsFileInfoView.Form.ReflectFileSpec()

        FcsFileInfoView.ValidFCSFlag = FcsFileInfo.FcsFilePrefix.ValidFCSFlag
        FcsFileInfoView.StatusMessage = FcsFileInfo.FcsFilePrefix.StatusMessage
        FcsFileInfoView.Form.ReflectStatus()

        If FcsFileInfoView.ValidFCSFlag Then
            DisplayHeaderInfo()
        End If

        If FcsFileInfoView.ValidFCSFlag Then
            DisplayDataInfo()
            FcsFileInfoView.Form.ReflectFcsData
        End If

    End Sub

    Private mFcsRunRootInfoTableAdapter = Nothing
    Public ReadOnly Property FcsRunRootInfoTableAdapter() As FcsUploadLogDatabase.FcsUploadLogDataSet.FcsRunRootInfoDataTable
        Get
            If mFcsRunRootInfoTableAdapter Is Nothing Then mFcsRunRootInfoTableAdapter = New FcsUploadLogDatabase.FcsUploadLogDataSet.FcsRunRootInfoDataTable
            Return mFcsRunRootInfoTableAdapter
        End Get
    End Property


    Private mCurrentUsername As String = Environment.UserName
    Public Property CurrentUsername() As String
        Get
            Return mCurrentUsername
        End Get
        Set(ByVal value As String)
            mCurrentUsername = value
        End Set
    End Property

    Private Sub SetLocalRuns()

        FcsFileInfoView.LocalRunPathList = New List(Of String)
        FcsFileInfoView.LocalRunPathList.Add("D:\FcsRunsHold\LennikovM")
        FcsFileInfoView.LocalRunPathList.Add("D:\FcsRuns\H47100178_01-MAY-2019_15!34_prakharp2_R00110")
        FcsFileInfoView.LocalRunPathList.Add("C:\FlowRoot\Data\R66096400135_01-FEB-2023_15!00_newenam_R00018")

        FcsFileInfoView.LocalRxxxxxList = New List(Of String)
        For Each item In FcsFileInfoView.LocalRunPathList
            FcsFileInfoView.LocalRxxxxxList.Add(System.IO.Path.GetFileNameWithoutExtension(item))
        Next

    End Sub


    Private Sub FcsFileInfoViewLoadEventHandler()

        FcsFileInfoView.UserList = FlowLabGroupLibrary.FlowLabUserDatabaseLookup.UserList

        SetLocalRuns()

        FcsFileInfoView.UniqueServers = FcsUploadLogDatabase.FcsRunsServerRoots.FcsRunUniqueServerList

        FcsFileInfoView.Form.ReflectLocalRunList()

        FcsFileInfoView.Form.ReflectUniqueServers()

        FcsFileInfoView.Form.ReflectUsers()

    End Sub

End Class
