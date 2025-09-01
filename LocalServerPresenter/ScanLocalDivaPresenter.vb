Imports System.IO
Imports DivaXmlModel
Imports ServerDataStorageModel
Imports UNCPathModel

Public Class ScanLocalDivaPresenter

    Private mDivaLocalScanView = Nothing
    Public ReadOnly Property DivaLocalScanView() As LocalServerView.DivaLocalScanView
        Get
            If mDivaLocalScanView Is Nothing Then mDivaLocalScanView = New LocalServerView.DivaLocalScanView
            Return mDivaLocalScanView
        End Get
    End Property

    Private Shared mComputer As String = Environment.MachineName
    Public Shared ReadOnly Property Computer() As String
        Get
            Return mComputer
        End Get
    End Property

    Public Sub OpenPresenter()

        AddHandler DivaLocalScanView.LoadEvent, AddressOf DivaLocalScanViewLoadEventHandler
        AddHandler DivaLocalScanView.ScanDriveEvent, AddressOf DivaLocalScanViewScanDriveEventHandler
        AddHandler DivaLocalScanView.RecordPathOnlyEvent, AddressOf DivaLocalScanViewRecordPathOnlyEventHandler
        AddHandler DivaLocalScanView.RecordInfoEvent, AddressOf DivaLocalScanViewRecordInfoEventHandler
        AddHandler DivaLocalScanView.RecordChecksumEvent, AddressOf DivaLocalScanViewRecordChecksumEventHandler
        AddHandler DivaLocalScanView.AbortEvent, AddressOf DivaLocalScanViewAbortEventHandler
        AddHandler DivaLocalScanView.DriveEvent, AddressOf DivaLocalScanViewDriveEventHandler
        AddHandler DivaLocalScanView.ReadXmlEvent, AddressOf DivaLocalScanViewReadXmlEventHandler
        AddHandler DivaLocalScanView.CalcChecksumEvent, AddressOf DivaLocalScanViewCalcChecksumEventHandler
        AddHandler DivaLocalScanView.ScanUNCEvent, AddressOf DivaLocalScanViewScanUNCEventHandler
        AddHandler DivaLocalScanView.RecordUNCEvent, AddressOf DivaLocalScanViewRecordUNCEventHandler
        DivaLocalScanView.Computer = Computer

        DivaLocalScanView.OpenForm()

    End Sub

    Private mUNCDivaRecord As UNCDivaRecord
    Public Property UNCDivaRecord() As UNCDivaRecord
        Get
            Return mUNCDivaRecord
        End Get
        Set(ByVal value As UNCDivaRecord)
            mUNCDivaRecord = value
        End Set
    End Property

    Private Sub DivaLocalScanViewRecordUNCEventHandler()

        UNCDivaRecord = New UNCPathModel.UNCDivaRecord(UNCDivaScan.DivaPathOnlyList)
        AddHandler UNCDivaRecord.PathInsertedEvent, AddressOf UNCDivaRecordPathInsertedEventHandler
        AddHandler UNCDivaRecord.RecordDoneEvent, AddressOf UNCDivaRecordRecordDoneEventHandler

        DivaLocalScanView.Status = String.Format("Recording {0} experiments", UNCDivaScan.DivaPathOnlyList.Count)
        DivaLocalScanView.Form.ReflectStatus()

        UNCDivaRecord.LaunchRecordDivaInfoList()


    End Sub

    Private Sub UNCDivaRecordRecordDoneEventHandler(cnt As Integer)

        DivaLocalScanView.Status = String.Format("Done recording {0}", cnt)
        DivaLocalScanView.Form.ReflectStatus()

    End Sub

    Private Sub UNCDivaRecordPathInsertedEventHandler(path As String)

        DivaLocalScanView.Status = String.Format("Recording {0}", path)
        DivaLocalScanView.Form.ReflectStatus()

    End Sub

    Private mUNCDivaScan As UNCPathModel.UNCDivaScan
    Public Property UNCDivaScan() As UNCPathModel.UNCDivaScan
        Get
            Return mUNCDivaScan
        End Get
        Set(ByVal value As UNCPathModel.UNCDivaScan)
            mUNCDivaScan = value
        End Set
    End Property

    Private Sub DivaLocalScanViewScanUNCEventHandler()

        UNCDivaScan = New UNCPathModel.UNCDivaScan(DivaLocalScanView.UNCPathRoot)

        AddHandler UNCDivaScan.CurrentScanEvent, AddressOf UNCDivaScanCurrentScanEventHandler
        AddHandler UNCDivaScan.ScanDoneEvent, AddressOf UNCDivaScanScanDoneEventHandler

        CurrentProcessThread = ProcessThreads.UNCDivaScan
        UNCDivaScan.LaunchDivaScanPathOnly()

    End Sub

    Private Sub UNCDivaScanScanDoneEventHandler(cnt As Integer)

        CurrentProcessThread = ProcessThreads.NoThreads

        DivaLocalScanView.Status = String.Format("{0} Paths Found", cnt)
        DivaLocalScanView.Form.ReflectStatus()

    End Sub

    Private Sub UNCDivaScanCurrentScanEventHandler(path As String)

        DivaLocalScanView.Status = String.Format("{0}", path)
        DivaLocalScanView.Form.ReflectStatus()

    End Sub

    Private mServerDivaRecordChecksum As ServerDivaRecordChecksum
    Public Property ServerDivaRecordChecksum() As ServerDivaRecordChecksum
        Get
            Return mServerDivaRecordChecksum
        End Get
        Set(ByVal value As ServerDivaRecordChecksum)
            mServerDivaRecordChecksum = value
        End Set
    End Property

    Private Sub DivaLocalScanViewRecordChecksumEventHandler()

        ServerDivaRecordChecksum = New ServerDivaRecordChecksum(LocalServerDivaCalcChecksum.UpdateDivaChecksumList)

        AddHandler ServerDivaRecordChecksum.PathInsertedEvent, AddressOf ServerDivaRecordChecksumPathInsertedEventHandler
        AddHandler ServerDivaRecordChecksum.RecordDoneEvent, AddressOf ServerDivaRecordChecksumRecordDoneEventHandler

        DivaLocalScanView.Status = String.Format("Recording {0} experiments", ServerDivaRecordChecksum.DivaChecksumInfoList.Count)
        DivaLocalScanView.Form.ReflectStatus()

        ServerDivaRecordChecksum.LaunchRecordChecksumList()

    End Sub

    Private Sub ServerDivaRecordChecksumRecordDoneEventHandler(cnt As Integer)

        DivaInfoFlagsList = New DivaInfoFlagsList

        ReflectCommands()

        DivaLocalScanView.Status = String.Format("{0} Recorded", cnt)
        DivaLocalScanView.Form.ReflectStatus()

        LocalServerDivaInfoList = New LocalServerDivaInfoList

    End Sub

    Private Sub ServerDivaRecordChecksumPathInsertedEventHandler(path As String)

        DivaLocalScanView.Status = String.Format("{0} checksum record", path)
        DivaLocalScanView.Form.ReflectStatus()

    End Sub

    Private mLocalServerDivaCalcChecksum As LocalServerDivaCalcChecksum
    Public Property LocalServerDivaCalcChecksum() As LocalServerDivaCalcChecksum
        Get
            Return mLocalServerDivaCalcChecksum
        End Get
        Set(ByVal value As LocalServerDivaCalcChecksum)
            mLocalServerDivaCalcChecksum = value
        End Set
    End Property

    Private Sub DivaLocalScanViewCalcChecksumEventHandler()

        LocalServerDivaCalcChecksum = New LocalServerDivaCalcChecksum(DivaLocalScanView.DivaPathList)

        AddHandler LocalServerDivaCalcChecksum.DivaPathEvent, AddressOf LocalServerCalcChecksumDivaPathEventHandler
        AddHandler LocalServerDivaCalcChecksum.DivaProcessDoneEvent, AddressOf LocalServerCalcChecksumDivaProcessDoneEventHandler

        DivaLocalScanView.Status = String.Format("Calculate {0} checksums", DivaLocalScanView.DivaPathList.Count)
        DivaLocalScanView.Form.ReflectStatus()

        LocalServerDivaCalcChecksum.LaunchExperCalcThread()

    End Sub

    Private Sub LocalServerCalcChecksumDivaProcessDoneEventHandler(cnt As Integer)

        DivaLocalScanView.Status = String.Format("{0} checksums calculated", cnt)
        DivaLocalScanView.Form.ReflectStatus()

        DivaLocalScanView.RecordChecksumFlag = Not LocalServerDivaCalcChecksum.UpdateDivaChecksumList.Count = 0
        DivaLocalScanView.Form.ReflectRecordChecksum()

    End Sub

    Private Sub LocalServerCalcChecksumDivaPathEventHandler(path As String)

        DivaLocalScanView.Status = String.Format("{0} checksum", path)
        DivaLocalScanView.Form.ReflectStatus()

    End Sub

    Private mServerDivaRecordDivaInfo As ServerDivaRecordDivaInfo
    Public Property ServerDivaRecordDivaInfo() As ServerDivaRecordDivaInfo
        Get
            Return mServerDivaRecordDivaInfo
        End Get
        Set(ByVal value As ServerDivaRecordDivaInfo)
            mServerDivaRecordDivaInfo = value
        End Set
    End Property

    Private Sub DivaLocalScanViewRecordInfoEventHandler()

        ServerDivaRecordDivaInfo = New ServerDivaRecordDivaInfo(LocalServerReadXml.UpdateDivaInfoList)
        AddHandler ServerDivaRecordDivaInfo.PathInsertedEvent, AddressOf ServerDivaRecordDivaInfoPathInsertedEventHandler
        AddHandler ServerDivaRecordDivaInfo.RecordDoneEvent, AddressOf ServerDivaRecordDivaInfoRecordDoneEventHandler

        DivaLocalScanView.Status = String.Format("Recording {0} experiments", ServerDivaRecordDivaInfo.DivaInfoList.Count)
        DivaLocalScanView.Form.ReflectStatus()

        ServerDivaRecordDivaInfo.LaunchRecordDivaInfoList()

    End Sub

    Private Sub ServerDivaRecordDivaInfoRecordDoneEventHandler(cnt As Integer)

        DivaInfoFlagsList = New DivaInfoFlagsList

        ReflectCommands()

        DivaLocalScanView.Status = String.Format("Done: {0} Xml Files Read", cnt)
        DivaLocalScanView.Form.ReflectStatus()

        DivaLocalScanView.CalcChecksumFlag = Not cnt = 0
        DivaLocalScanView.Form.ReflectCalcChecksumFlag()

        DivaLocalScanView.RecordFlag = False
        DivaLocalScanView.Form.ReflectRecordFlag()

    End Sub

    Private Sub ServerDivaRecordDivaInfoPathInsertedEventHandler(path As String)

        DivaLocalScanView.Status = String.Format("{0}", path)
        DivaLocalScanView.Form.ReflectStatus()

    End Sub

    Private mLocalServerReadXml As LocalServerReadXml
    Public Property LocalServerReadXml() As LocalServerReadXml
        Get
            Return mLocalServerReadXml
        End Get
        Set(ByVal value As LocalServerReadXml)
            mLocalServerReadXml = value
        End Set
    End Property
    Private Sub DivaLocalScanViewReadXmlEventHandler()

        LocalServerReadXml = New LocalServerReadXml(DivaLocalScanView.DivaPathList)

        AddHandler LocalServerReadXml.DivaPathEvent, AddressOf LocalServerReadXmlDivaPathEventHandler
        AddHandler LocalServerReadXml.DivaProcessDoneEvent, AddressOf LocalServerReadXmlDivaProcessDoneEventHandler

        DivaLocalScanView.Status = String.Format("Reading {0} Xml Files", DivaLocalScanView.DivaPathList.Count)
        DivaLocalScanView.Form.ReflectStatus()

        LocalServerReadXml.LaunchExperReaderThread()

    End Sub

    Private Sub LocalServerReadXmlDivaProcessDoneEventHandler(cnt As Integer)

        DivaLocalScanView.Status = String.Format("Done: {0} Diva Experiments Processed", cnt)
        DivaLocalScanView.Form.ReflectStatus()

        DivaLocalScanView.RecordFlag = Not cnt = 0
        DivaLocalScanView.Form.ReflectRecordFlag()

    End Sub

    Private Sub LocalServerReadXmlDivaPathEventHandler(path As String)

        DivaLocalScanView.Status = String.Format("{0}", path)
        DivaLocalScanView.Form.ReflectStatus()

    End Sub

    Private mLocalServerDivaInfoList = Nothing
    Public Property LocalServerDivaInfoList() As LocalServerDivaInfoList
        Get
            If mLocalServerDivaInfoList Is Nothing Then mLocalServerDivaInfoList = New LocalServerDivaInfoList
            Return mLocalServerDivaInfoList
        End Get
        Set(value As LocalServerDivaInfoList)
            mLocalServerDivaInfoList = value
        End Set
    End Property

    Private mLocalServerDriveDivaInfoList = Nothing
    Public Property LocalServerDriveDivaInfoList() As List(Of LocalServerDivaInfo)
        Get
            Return mLocalServerDriveDivaInfoList
        End Get
        Set(value As List(Of LocalServerDivaInfo))
            mLocalServerDriveDivaInfoList = value
        End Set
    End Property


    Private mDivaInfoFlagsList As DivaInfoFlagsList = New DivaInfoFlagsList
    Public Property DivaInfoFlagsList() As DivaInfoFlagsList
        Get
            Return mDivaInfoFlagsList
        End Get
        Set(ByVal value As DivaInfoFlagsList)
            mDivaInfoFlagsList = value
        End Set
    End Property

    Private Sub DivaLocalScanViewDriveEventHandler()

        If DivaLocalScanView.DivaFlag Then
            DivaLocalScanView.DivaPathList = DivaInfoFlagsList.NullDivaInfoList(DivaLocalScanView.CurrentDrive)
        Else
            DivaLocalScanView.DivaPathList = DivaInfoFlagsList.NullChecksumList(DivaLocalScanView.CurrentDrive)
        End If

        DivaLocalScanView.Form.ReflectDivaPathList()

        DivaLocalScanView.Status = String.Format("{0} recorded on drive {1} - {2} to process",
                                           DivaInfoFlagsList.DivaPathFlagList.Count, DivaLocalScanView.CurrentDrive, DivaLocalScanView.DivaPathList.Count)
        DivaLocalScanView.Form.ReflectStatus()

        ReflectCommands()

    End Sub

    Private Sub ReflectCommands()

        DivaLocalScanView.NullList = DivaInfoFlagsList.NullList(DivaLocalScanView.CurrentDrive)

        DivaLocalScanView.ReadXmlFlag = Not DivaLocalScanView.NullList.Count = 0 And DivaLocalScanView.DivaFlag
        DivaLocalScanView.CalcChecksumFlag = Not DivaLocalScanView.NullList.Count = 0 And Not DivaLocalScanView.DivaFlag

        DivaLocalScanView.Form.ReflectReadXmlFlag()
        DivaLocalScanView.Form.ReflectCalcChecksumFlag()

    End Sub

    Public Enum ProcessThreads

        NoThreads = 0
        LocalServerScan = 1
        UNCDivaScan = 2

    End Enum

    Private mCurrentProcessThread As ProcessThreads = ProcessThreads.NoThreads
    Public Property CurrentProcessThread() As ProcessThreads
        Get
            Return mCurrentProcessThread
        End Get
        Set(ByVal value As ProcessThreads)
            mCurrentProcessThread = value
        End Set
    End Property


    Private Sub DivaLocalScanViewAbortEventHandler()

        Select Case CurrentProcessThread
            Case ProcessThreads.UNCDivaScan
                UNCDivaScan.AbortScanFlag = True

            Case ProcessThreads.LocalServerScan
                ServerDivaStorage.AbortScanFlag = True

        End Select

    End Sub

    Private mServerDivaRecordPath As ServerDivaRecordPath
    Public Property ServerDivaRecordPath() As ServerDivaRecordPath
        Get
            Return mServerDivaRecordPath
        End Get
        Set(ByVal value As ServerDivaRecordPath)
            mServerDivaRecordPath = value
        End Set
    End Property

    '    Private mUNCPathRoot As String = "\\nciis-p001.nci.nih.gov\Project04\EIB"
    Private mUNCPathRoot As String = "\\ncifs-eib-p.nci.nih.gov\Group04\EIB\NCIEIBFlowlabRoot\GlobalUserRoot\Users"
    Public Property UNCPathRoot() As String
        Get
            Return mUNCPathRoot
        End Get
        Set(ByVal value As String)
            mUNCPathRoot = value
        End Set
    End Property

    Private Sub DivaLocalScanViewRecordPathOnlyEventHandler()

        ServerDivaRecordPath = New ServerDivaRecordPath(ServerDivaStorage.DivaPathOnlyList)

        AddHandler ServerDivaRecordPath.PathInsertedEvent, AddressOf ServerDivaRecordPathInsertedEventHandler
        AddHandler ServerDivaRecordPath.RecordDoneEvent, AddressOf ServerDivaRecordRecordDoneEventHandler

        If ServerDivaRecordPath.MissingList.Count = 0 Then
            DivaLocalScanView.Status = String.Format("Nothing to record")
            DivaLocalScanView.Form.ReflectStatus()
        Else
            DivaLocalScanView.Status = String.Format("{0} paths to record", ServerDivaRecordPath.MissingList.Count)
            DivaLocalScanView.Form.ReflectStatus()
            ServerDivaRecordPath.LaunchRecordPathList()
        End If

    End Sub

    Private Sub ServerDivaRecordRecordDoneEventHandler(cnt As Integer)

        DivaInfoFlagsList = New DivaInfoFlagsList

        ReflectCommands()

        DivaLocalScanView.DivaPathList = ServerDivaStorage.DivaPathOnlyList
        DivaLocalScanView.Form.ReflectDivaPathList()

        DivaLocalScanView.Status = "Record Done"
        DivaLocalScanView.Form.ReflectStatus()

        DivaLocalScanView.EnableRecordFlag = False
        DivaLocalScanView.Form.ReflectRecordButton()

        DivaLocalScanView.EnableAbortFlag = False
        DivaLocalScanView.Form.ReflectEnableAbortFlag()

        LocalServerDivaInfoList = New LocalServerDivaInfoList

    End Sub

    Private Sub ServerDivaRecordPathInsertedEventHandler(path As String)

        DivaLocalScanView.Status = path
        DivaLocalScanView.Form.ReflectStatus()

    End Sub

    Private mServerDivaStorage As ServerDataStorageModel.ServerDivaStorage
    Public Property ServerDivaStorage() As ServerDataStorageModel.ServerDivaStorage
        Get
            Return mServerDivaStorage
        End Get
        Set(ByVal value As ServerDataStorageModel.ServerDivaStorage)
            mServerDivaStorage = value
        End Set
    End Property

    Private Sub DivaLocalScanViewScanDriveEventHandler()

        DivaLocalScanView.Form.ReflectClearExperiments()

        DivaLocalScanView.EnableRecordFlag = False
        DivaLocalScanView.Form.ReflectRecordButton()

        DivaLocalScanView.EnableAbortFlag = True
        DivaLocalScanView.Form.ReflectEnableAbortFlag()

        If Computer = "NCIDT-P180-V" Then
            ServerDivaStorage = New ServerDataStorageModel.ServerDivaStorage("D:\DivaExper")
        Else
            ServerDivaStorage = New ServerDataStorageModel.ServerDivaStorage(String.Format("{0}:\", DivaLocalScanView.CurrentDrive))
        End If
        AddHandler ServerDivaStorage.FcsXmlFoundEvent, AddressOf ServerDivaStorageFcsXmlFoundEventHandle
        AddHandler ServerDivaStorage.CurrentScanEvent, AddressOf ServerDivaStorageCurrentScanEventHandle
        AddHandler ServerDivaStorage.ScanDoneEvent, AddressOf ServerDivaStorageScanDoneEventHandle

        CurrentProcessThread = ProcessThreads.LocalServerScan
        ServerDivaStorage.LaunchDivaScanPathOnly()

    End Sub

    Private Sub ServerDivaStorageScanDoneEventHandle(cnt As Integer)

        CurrentProcessThread = ProcessThreads.NoThreads

        DivaLocalScanView.Status = String.Format("Scan Done - found {0} paths", cnt)
        DivaLocalScanView.Form.ReflectStatus()

        ServerDivaRecordPath = New ServerDivaRecordPath(ServerDivaStorage.DivaPathOnlyList)

        If ServerDivaRecordPath.MissingList.Count = 0 Then
            DivaLocalScanView.Status = String.Format("{0} found, Nothing to record", cnt)
            DivaLocalScanView.Form.ReflectStatus()
            DivaLocalScanView.EnableRecordFlag = False
            DivaLocalScanView.EnableAbortFlag = False
        Else
            DivaLocalScanView.Status = String.Format("{0} found {1} to record", cnt, ServerDivaRecordPath.MissingList.Count)
            DivaLocalScanView.Form.ReflectStatus()
            DivaLocalScanView.EnableRecordFlag = True
            DivaLocalScanView.EnableAbortFlag = False
        End If
        DivaLocalScanView.Form.ReflectRecordButton()
        DivaLocalScanView.Form.ReflectEnableAbortFlag()

    End Sub

    Private Sub ServerDivaStorageCurrentScanEventHandle(path As String)

        DivaLocalScanView.Status = path
        DivaLocalScanView.Form.ReflectStatus()

    End Sub

    Private Sub ServerDivaStorageFcsXmlFoundEventHandle(path As String)

        DivaLocalScanView.DivaPath = path
        DivaLocalScanView.Form.ReflectDivaPath()

    End Sub

    Private Sub DivaLocalScanViewLoadEventHandler()

        DivaLocalScanView.UNCPathRoot = UNCPathRoot
        DivaLocalScanView.Form.ReflectUNCPathRoot()

        DivaLocalScanView.DriveList = ServerDataStorageModel.ServerDataStorage.LocalDrives
        DivaLocalScanView.Form.ReflectDrives()

    End Sub

End Class
