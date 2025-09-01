Imports System.Threading
Imports System.IO

Public Class DivaExperMove

    Private mSourcePath As String
    Public Property SourcePath() As String
        Get
            Return mSourcePath
        End Get
        Set(ByVal value As String)
            mSourcePath = value
        End Set
    End Property

    Private mTargetDirectoryPath As String
    Public Property TargetDirectoryPath() As String
        Get
            Return mTargetDirectoryPath
        End Get
        Set(ByVal value As String)
            mTargetDirectoryPath = value
        End Set
    End Property

    Private mTargetSpecification As String
    Public Property TargetSpecification() As String
        Get
            Return mTargetSpecification
        End Get
        Set(ByVal value As String)
            mTargetSpecification = value
        End Set
    End Property

    Private mMessage As String
    Public Property Message() As String
        Get
            Return mMessage
        End Get
        Set(ByVal value As String)
            mMessage = value
        End Set
    End Property

    Private mCurArchive As DivaExperII
    Public Property CurArchive As DivaExperII
        Get
            Return mCurArchive
        End Get
        Set(value As DivaExperII)
            mCurArchive = value
        End Set
    End Property

    Private mXmlStore = Nothing
    Public Property XmlStore() As HelperClasses.Dynamic
        Get
            If mXmlStore Is Nothing Then mXmlStore = New HelperClasses.Dynamic("DivaRestore")
            Return mXmlStore
        End Get
        Set(ByVal value As HelperClasses.Dynamic)
            mXmlStore = value
        End Set
    End Property

    Private Sub RetrieveOriginal()

        mOriginalLocation = ""
        mOriginalFlag = False
        Try
            Dim XMLDoc As XDocument = XDocument.Load(CurArchive.RemoteMachineFile)
            Dim found = From n In XMLDoc.Elements("Experiments").Elements("Experiment")
                        Where n.Element("Date") = CurArchive.XMLExperDate
                        Select n.Element("AbsoluteLocal")
            '                    Dim XMLDoc As XDocument = XDocument.Load(CurArchive.RemoteMachineFile)
            'Dim found = From cytometer In XMLDoc.Descendants("AbsoluteLocal")
            If found Is Nothing Then
                mOriginalLocation = ""
            Else
                If found.Count = 0 Then
                    mOriginalLocation = ""
                Else
                    Dim tmp = found.First.Value
                    Dim arr = tmp.Split(":")
                    mOriginalLocation = String.Format("{0}:{1}", CurrentDisk, arr(1))
                    mOriginalFlag = True
                End If
            End If
        Catch ex As Exception
            mOriginalLocation = ""
        End Try

    End Sub

    Private mOriginalFlag = Nothing
    Public ReadOnly Property OriginalFlag() As Boolean
        Get
            If mOriginalFlag Is Nothing Then RetrieveOriginal()
            Return mOriginalFlag
        End Get
    End Property

    Private mOriginalLocation = Nothing
    Public ReadOnly Property OriginalLocation() As String
        Get
            If mOriginalLocation Is Nothing Then RetrieveOriginal()
            Return mOriginalLocation
        End Get
    End Property

    Private mRestoreRoot = Nothing
    Public Property RestoreRoot() As String
        Get
            If mRestoreRoot Is Nothing Then
                If XmlStore.GetKeys.Contains("RestoreRoot") Then
                    mRestoreRoot = XmlStore.GetSetting("RestoreRoot")
                Else
                    mRestoreRoot = System.IO.Path.Combine(HelperClasses.Utility.LargestDrive, "RestoreDiva")
                    Dim info = XmlStore.PutSetting("RestoreRoot", mRestoreRoot)
                End If
            End If
            Return mRestoreRoot
        End Get
        Set(ByVal value As String)
            If System.IO.Directory.Exists(value) Then
                mRestoreRoot = value
                Dim info = XmlStore.PutSetting("RestoreRoot", mRestoreRoot)
            End If
        End Set
    End Property

    Private mRestoreMachineFlag = Nothing
    Public Property RestoreMachineFlag() As Boolean
        Get
            If mRestoreMachineFlag Is Nothing Then
                If XmlStore.GetKeys.Contains("RestoreMachineFlag") Then
                    mRestoreMachineFlag = XmlStore.GetSetting("RestoreMachineFlag")
                Else
                    mRestoreMachineFlag = False
                    XmlStore.PutSetting("RestoreMachineFlag", CInt(mRestoreMachineFlag))
                End If
            End If
            Return mRestoreMachineFlag
        End Get
        Set(ByVal value As Boolean)
            mRestoreMachineFlag = value
            XmlStore.PutSetting("RestoreMachineFlag", CInt(mRestoreMachineFlag))
        End Set
    End Property

    Private mRestoreYearFlag = Nothing
    Public Property RestoreYearFlag() As Boolean
        Get
            If mRestoreYearFlag Is Nothing Then
                If XmlStore.GetKeys.Contains("RestoreYearFlag") Then
                    mRestoreYearFlag = XmlStore.GetSetting("RestoreYearFlag")
                Else
                    mRestoreYearFlag = True
                    XmlStore.PutSetting("RestoreYearFlag", CInt(mRestoreYearFlag))
                End If
            End If
            Return mRestoreYearFlag
        End Get
        Set(ByVal value As Boolean)
            mRestoreYearFlag = value
            XmlStore.PutSetting("RestoreYearFlag", CInt(mRestoreYearFlag))
        End Set
    End Property

    Private mRestoreDateFlag = Nothing
    Public Property RestoreDateFlag() As Boolean
        Get
            If mRestoreDateFlag Is Nothing Then
                If XmlStore.GetKeys.Contains("RestoreDateFlag") Then
                    mRestoreDateFlag = XmlStore.GetSetting("RestoreDateFlag")
                Else
                    mRestoreDateFlag = True
                    XmlStore.PutSetting("RestoreDateFlag", CInt(mRestoreDateFlag))
                End If
            End If
            Return mRestoreDateFlag
        End Get
        Set(ByVal value As Boolean)
            mRestoreDateFlag = value
            XmlStore.PutSetting("RestoreDateFlag", CInt(mRestoreDateFlag))
        End Set
    End Property

    Private mRestoreUserFlag = Nothing
    Public Property RestoreUserFlag() As Boolean
        Get
            If mRestoreUserFlag Is Nothing Then
                If XmlStore.GetKeys.Contains("RestoreUserFlag") Then
                    mRestoreUserFlag = XmlStore.GetSetting("RestoreUserFlag")
                Else
                    mRestoreUserFlag = False
                    XmlStore.PutSetting("RestoreUserFlag", CInt(mRestoreUserFlag))
                End If
            End If
            Return mRestoreUserFlag
        End Get
        Set(ByVal value As Boolean)
            mRestoreUserFlag = value
            XmlStore.PutSetting("RestoreUserFlag", CInt(mRestoreUserFlag))
        End Set
    End Property

    Private mRestoreRunFlag = Nothing
    Public Property RestoreRunFlag() As Boolean
        Get
            If mRestoreRunFlag Is Nothing Then
                If XmlStore.GetKeys.Contains("RestoreRunFlag") Then
                    mRestoreRunFlag = XmlStore.GetSetting("RestoreRunFlag")
                Else
                    mRestoreRunFlag = False
                    XmlStore.PutSetting("RestoreRunFlag", CInt(mRestoreRunFlag))
                End If
            End If
            Return mRestoreRunFlag
        End Get
        Set(ByVal value As Boolean)
            mRestoreRunFlag = value
            XmlStore.PutSetting("RestoreRunFlag", CInt(mRestoreRunFlag))
        End Set
    End Property

    Public Event TransferEvent(Filename As String, Count As Integer)
    Public Event DoneEvent(Successful As Boolean)

    Private mAllDrives As ArrayList
    Private mLargeDrive

    Private mLocalDrives = Nothing
    Public ReadOnly Property LocalDrives() As ArrayList
        Get
            If mLocalDrives Is Nothing Then ScanDrives()
            Return mLocalDrives
        End Get
    End Property

    ' dgp rev 5/11/09 Scan for Local Fixed drives
    Private Sub ScanDrives()
        mLocalDrives = New ArrayList
        mAllDrives = New ArrayList

        ' dgp rev 2/19/08 scan drives for valid locations
        Dim allDrives() As DriveInfo = DriveInfo.GetDrives()
        Dim drv As DriveInfo

        Dim maxdrive As Long = 0

        For Each drv In allDrives

            If drv.IsReady Then
                If (Not drv.DriveType = DriveType.Removable And drv.DriveType = DriveType.Fixed) Then
                    mLocalDrives.Add(drv.Name)
                    If drv.AvailableFreeSpace > maxdrive Then
                        maxdrive = drv.AvailableFreeSpace
                        mLargeDrive = drv.Name.ToUpper
                    End If
                End If
                If (Not drv.DriveType = DriveType.Removable And (drv.DriveType = DriveType.Fixed Or drv.DriveType = DriveType.Network)) Then
                    mAllDrives.Add(drv.Name)
                End If
            End If
        Next

    End Sub

    ' dgp rev 12/21/2010
    Public ReadOnly Property AllDrives()
        Get
            If mAllDrives Is Nothing Then ScanDrives()
            Return mAllDrives
        End Get
    End Property

    Private mCurrentDisk = Nothing
    Public Property CurrentDisk() As String
        Get
            If mCurrentDisk Is Nothing Then
                Dim tmp = LocalDrives(LocalDrives.Count - 1)
                Dim arr = tmp.split(":")
                mCurrentDisk = arr(0)
            End If
            Return mCurrentDisk
        End Get
        Set(ByVal value As String)
            mCurrentDisk = value
        End Set
    End Property

    Private Function CreateTargetPath() As Boolean

        If Not HelperClasses.Utility.Create_Tree(TargetSpecification) Then
            Dim root = System.IO.Path.GetPathRoot(TargetSpecification)
            Dim local = System.IO.Path.Combine(CurrentDisk, TargetSpecification.Replace(root, ""))
            If HelperClasses.Utility.Create_Tree(local) Then TargetSpecification = local
        End If
        Return System.IO.Directory.Exists(TargetSpecification)

    End Function

    Private Sub RestoreThread()

        Dim FileCnt = System.IO.Directory.GetFiles(SourcePath).Count
        Dim SuccessCnt = 0
        Try
            If CurArchive.ValidDivaXML Then
                If System.IO.Directory.Exists(TargetSpecification) Then
                    MsgBox("Experiment already exists", MsgBoxStyle.Information)
                Else
                    Dim name
                    Dim targetspec
                    If CreateTargetPath() Then
                        For Each fil In System.IO.Directory.GetFiles(SourcePath)
                            Try
                                name = System.IO.Path.GetFileName(fil)
                                targetspec = System.IO.Path.Combine(TargetSpecification, name)
                                System.IO.File.Copy(fil, targetspec, True)
                                SuccessCnt += 1
                                '                                RaiseEvent RestoreTransferEvent(SuccessCnt, fil)
                                RaiseEvent TransferEvent(fil, SuccessCnt)
                            Catch ex As Exception

                            End Try
                        Next
                    Else
                        Message = String.Format("Cannot create target path -- {0}", TargetSpecification)
                        RaiseEvent DoneEvent(False)
                    End If
                End If
            Else
                Message = String.Format("Invalid Experiment -- {0}", SourcePath)
                RaiseEvent DoneEvent(False)
            End If
        Catch ex As Exception

        End Try
        RaiseEvent DoneEvent(FileCnt = SuccessCnt)

    End Sub

    Public Sub LaunchRestore()

        Dim objThread As New Thread(New ThreadStart(AddressOf RestoreThread))
        objThread.Name = "Diva Restore"
        objThread.Start()

    End Sub

    Private mErrorFlag = Nothing
    Public ReadOnly Property ErrorFlag() As Boolean
        Get
            If mErrorFlag Is Nothing Then mErrorFlag = CurArchive.Valid_Exper
            Return mErrorFlag
        End Get
    End Property

    Private mReady As Boolean
    Public ReadOnly Property Ready() As Boolean
        Get
            Return mReady
        End Get
    End Property

    Public Sub New(source As String)

        mErrorFlag = True
        If System.IO.Directory.Exists(source) Then
            SourcePath = source
            CurArchive = New DivaExperII(source)
            mErrorFlag = False
        End If

    End Sub

End Class
