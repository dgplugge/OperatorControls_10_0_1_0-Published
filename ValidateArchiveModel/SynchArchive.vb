Imports HelperClasses
Imports ValidateArchiveDatabase
Public Class SynchArchive

    Private mNIHUser = Nothing
    Public ReadOnly Property NIHUser() As String
        Get
            Return mNIHUser
        End Get
    End Property

    Private mRxxxxx = Nothing
    Public ReadOnly Property Rxxxxx() As String
        Get
            Return mRxxxxx
        End Get
    End Property

    Public Sub New(usr As String, run As String)

        mNIHUser = usr
        mRxxxxx = run
        AnalyzeArchive = New AnalyzeArchive(usr, run)
        If EstablishSourceLocation() Then
            If EstablishTargetLocations() Then
                mReadyFlag = True
            End If
        End If

    End Sub

    Private mArchiveThread As Threading.Thread
    Public ReadOnly Property FcsRunScanThread As Threading.Thread
        Get
            Return mArchiveThread
        End Get
    End Property

    Public Event DivaArchiveEvent(path As String)
    Public Event DivaArchiveDoneEvent(cnt As Integer)

    Public Sub LaunchArchiveLoop()

        mArchiveThread = New Threading.Thread(New Threading.ThreadStart(AddressOf ArchiveLoop))
        mArchiveThread.Name = "Diva Archive"
        mArchiveThread.Start()

    End Sub

    Private mSuccessfulCount As Integer
    Public ReadOnly Property SuccessfulCount() As Integer
        Get
            Return mSuccessfulCount
        End Get
    End Property

    Private mTransferErrorCount As Integer
    Public ReadOnly Property TransferErrorCount() As Integer
        Get
            Return mTransferErrorCount
        End Get
    End Property

    Private mTransferCount As Integer
    Public ReadOnly Property TransferCount() As Integer
        Get
            Return mTransferCount
        End Get
    End Property

    Delegate Sub UploadFileEvent(ByVal Xname As String)
    Public Event UploadEventHandler As UploadFileEvent

    Delegate Sub TransferProgressEventHandler(idx As Integer, total As Integer)
    Public Event TransferProgressEvent As TransferProgressEventHandler

    ' use delegates for Repeat
    Delegate Sub UploadDoneEventHandler(count As Integer, total As Integer)
    Public Event UploadDoneEvent As UploadDoneEventHandler

    Public Event InitLoopEvent(cnt As Integer)
    Public Event UpdateLoopEvent()
    Public Event InitTransferEvent(cnt As Integer)
    Public Event UpdateTransferEvent()

    Private mCurrentArchiveLog As DivaArchiveModel.DivaArchiveLog

    Public Property CurrentArchiveLog() As DivaArchiveModel.DivaArchiveLog
        Get
            Return mCurrentArchiveLog
        End Get
        Set(ByVal value As DivaArchiveModel.DivaArchiveLog)
            mCurrentArchiveLog = value
        End Set
    End Property

    Public Sub ArchiveLoop()

        For Each item In TargetPathList

            mSuccessfulCount = 0
            mTransferErrorCount = 0

            Dim SrcFil
            Dim DestFil As String

            mTransferCount = System.IO.Directory.GetFiles(SourceDivaPath).Length
            RaiseEvent UploadEventHandler(String.Format("{0} Transfer...", item))
            Dim tot = System.IO.Directory.GetFiles(SourceDivaPath).Length
            Dim idx = 0
            RaiseEvent InitTransferEvent(tot)
            If Utility.Create_Tree(item) Then
                If System.IO.Directory.GetFiles(item).Count = 0 Then
                    For Each SrcFil In System.IO.Directory.GetFiles(SourceDivaPath)
                        RaiseEvent UploadEventHandler(System.IO.Path.GetFileName(SrcFil))
                        idx += 1
                        RaiseEvent TransferProgressEvent(idx, tot)
                        DestFil = System.IO.Path.Combine(item, System.IO.Path.GetFileName(SrcFil))
                        Try
                            System.IO.File.Copy(SrcFil, DestFil, True)
                            RaiseEvent UpdateTransferEvent()
                            mSuccessfulCount += 1
                        Catch ex As Exception
                            mTransferErrorCount += 1
                        End Try
                    Next
                End If
                CurrentArchiveLog = New DivaArchiveModel.DivaArchiveLog(SourceDivaPath, item)
                CurrentArchiveLog.RecordUpload()
            End If

        Next

    End Sub

    Private mMissingUploadRoots As List(Of String) = New List(Of String)
    Public ReadOnly Property MissingUploadRoots() As List(Of String)
        Get
            Return mMissingUploadRoots
        End Get
    End Property


    Private mArchiveTargetPath As DivaArchiveDatabase.ArchiveTargetPath
    Public Property ArchiveTargetPath() As DivaArchiveDatabase.ArchiveTargetPath
        Get
            Return mArchiveTargetPath
        End Get
        Set(ByVal value As DivaArchiveDatabase.ArchiveTargetPath)
            mArchiveTargetPath = value
        End Set
    End Property

    Private mCheckArchivePath As ValidateArchiveDatabase.CheckArchiveDatabasePath
    Public Property CheckArchivePath() As ValidateArchiveDatabase.CheckArchiveDatabasePath
        Get
            Return mCheckArchivePath
        End Get
        Set(ByVal value As ValidateArchiveDatabase.CheckArchiveDatabasePath)
            mCheckArchivePath = value
        End Set
    End Property

    Private mArchiveValidateFiles As ValidateArchiveModel.ArchiveValidateFiles
    Public Property ArchiveValidateFiles() As ValidateArchiveModel.ArchiveValidateFiles
        Get
            Return mArchiveValidateFiles
        End Get
        Set(ByVal value As ValidateArchiveModel.ArchiveValidateFiles)
            mArchiveValidateFiles = value
        End Set
    End Property
    Private Function EstablishTargetLocations() As Boolean

        EstablishTargetLocations = False

        ArchiveTargetPath = New DivaArchiveDatabase.ArchiveTargetPath(SourceDivaPath)
        For Each item In ArchiveTargetPath.ArchiveCurrentTargetDirectoryList
            If Not System.IO.Directory.Exists(item) Then
                mTargetPathList.Add(item)
                EstablishTargetLocations = True
            Else
                CheckArchivePath = New CheckArchiveDatabasePath(item)
                If Not CheckArchivePath.PathExists() Then
                    mTargetPathList.Add(item)
                    EstablishTargetLocations = True
                End If
                ArchiveValidateFiles = New ArchiveValidateFiles(item)
                If Not ArchiveValidateFiles.FcsFilesExistFlag Then
                    mTargetPathList.Add(item)
                    EstablishTargetLocations = True
                End If

            End If
        Next

    End Function

    Private mReadyFlag As Boolean = False
    Public ReadOnly Property ReadyFlag As Boolean
        Get
            Return mReadyFlag
        End Get
    End Property

    Private mExperName As String = ""
    Public ReadOnly Property ExperName As String
        Get
            Return mExperName
        End Get
    End Property

    Private mDivaXmlApi As DivaXmlModel.DivaXmlApi
    Public Property DivaXmlApi() As DivaXmlModel.DivaXmlApi
        Get
            Return mDivaXmlApi
        End Get
        Set(ByVal value As DivaXmlModel.DivaXmlApi)
            mDivaXmlApi = value
        End Set
    End Property

    Private Function EstablishSourceLocation() As Boolean

        EstablishSourceLocation = False

        Dim info = (From row In DivaArchiveLogTableAdapter.GetDataByUserRun(NIHUser, Rxxxxx)
                    Select row.ServerPath.Trim).ToList
        If Not info.Count = 0 Then
            mSourceDivaPath = info(0)
            DivaXmlApi = New DivaXmlModel.DivaXmlApi(mSourceDivaPath)
            mExperName = DivaXmlApi.ExperName
            EstablishSourceLocation = True
        End If

    End Function

    Private mSourceDivaPath As String = ""
    Public ReadOnly Property SourceDivaPath As String
        Get
            Return mSourceDivaPath
        End Get
    End Property

    Private mTargetPathList As List(Of String) = New List(Of String)
    Public ReadOnly Property TargetPathList As List(Of String)
        Get
            Return mTargetPathList
        End Get
    End Property

    Private mNciDivaXml As NciDivaXmlModel.NciDivaXml
    Public Property NciDivaXml() As NciDivaXmlModel.NciDivaXml
        Get
            Return mNciDivaXml
        End Get
        Set(ByVal value As NciDivaXmlModel.NciDivaXml)
            mNciDivaXml = value
        End Set
    End Property

    Private Shared mDivaRootInfoTableAdapter = Nothing
    Public Shared ReadOnly Property DivaRootInfoTableAdapter() As ValidateArchiveDataSetTableAdapters.DivaRootInfoTableAdapter
        Get
            If mDivaRootInfoTableAdapter Is Nothing Then mDivaRootInfoTableAdapter = New ValidateArchiveDataSetTableAdapters.DivaRootInfoTableAdapter
            Return mDivaRootInfoTableAdapter
        End Get
    End Property

    Private Shared mDivaArchiveLogTableAdapter = Nothing
    Public Shared ReadOnly Property DivaArchiveLogTableAdapter() As ValidateArchiveDataSetTableAdapters.DivaArchiveLogTableAdapter
        Get
            If mDivaArchiveLogTableAdapter Is Nothing Then mDivaArchiveLogTableAdapter = New ValidateArchiveDataSetTableAdapters.DivaArchiveLogTableAdapter
            Return mDivaArchiveLogTableAdapter
        End Get
    End Property

    Private mAnalyzeArchive As AnalyzeArchive
    Public Property AnalyzeArchive() As AnalyzeArchive
        Get
            Return mAnalyzeArchive
        End Get
        Set(ByVal value As AnalyzeArchive)
            mAnalyzeArchive = value
        End Set
    End Property

End Class
