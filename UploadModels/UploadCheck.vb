Public Class UploadCheck

    Private mOriginalPath
    Public ReadOnly Property OriginalPath() As String
        Get
            Return mOriginalPath
        End Get

    End Property

    Public Sub New(path As String)

        mOriginalPath = path

    End Sub

    Private mFcsRunInfo = Nothing
    Public ReadOnly Property FcsRunInfo() As FcsRunInfo.FcsRunInfo
        Get
            If mFcsRunInfo Is Nothing Then mFcsRunInfo = New FcsRunInfo.FcsRunInfo(OriginalPath)
            Return mFcsRunInfo
        End Get
    End Property

    Private mRunRetroCheckSum = Nothing
    Public ReadOnly Property RunRetroCheckSum() As String
        Get
            If mRunRetroCheckSum Is Nothing Then mRunRetroCheckSum = FcsRunInfo.RunRetroCheckSum
            Return mRunRetroCheckSum
        End Get

    End Property

    Private mRunRetroCheckSumList = Nothing
    Public ReadOnly Property RunRetroCheckSumList() As List(Of String)
        Get
            If mRunRetroCheckSumList Is Nothing Then mRunRetroCheckSumList = FcsRunInfo.RunRetroCheckSumList
            Return mRunRetroCheckSumList
        End Get

    End Property


    Private mRunQuickCheckSum = Nothing
    Public ReadOnly Property RunQuickCheckSum() As String
        Get
            If mRunQuickCheckSum Is Nothing Then mRunQuickCheckSum = FcsRunInfo.RunQuickCheckSum
            Return mRunQuickCheckSum
        End Get

    End Property

    Private mRunFullCheckSum = Nothing
    Public ReadOnly Property RunFullCheckSum() As String
        Get
            If mRunFullCheckSum Is Nothing Then mRunFullCheckSum = FcsRunInfo.RunFullCheckSum
            Return mRunFullCheckSum
        End Get

    End Property

    Private mCheckSum = Nothing
    Public ReadOnly Property CheckSum() As String
        Get
            If mCheckSum Is Nothing Then mCheckSum = TargetRun.ChkSum
            Return mCheckSum
        End Get

    End Property

    Private mUploadCheckDB = Nothing
    Public ReadOnly Property UploadCheckDB() As UploadDatabase.UploadCheckDB
        Get
            '            If mUploadCheckDB Is Nothing Then mUploadCheckDB = New UploadDatabase.UploadCheckDB(CheckSum)
            If mUploadCheckDB Is Nothing Then
                '                Dim info2 = RunFullCheckSum
                '                Dim info3 = RunQuickCheckSum
                '                Dim info1 = CheckSum
                '                Dim info4 = RunRetroCheckSum
                '                mUploadCheckDB = New UploadDatabase.UploadCheckDB(CheckSum)
                mUploadCheckDB = New UploadDatabase.UploadCheckDB(RunRetroCheckSum)
            End If
            Return mUploadCheckDB
        End Get

    End Property

    Private mChecksumInfoList = Nothing
    Public ReadOnly Property ChecksumInfoList() As List(Of UploadDatabase.ChecksumUserRunInfo)
        Get
            If mChecksumInfoList Is Nothing Then CheckForUpload()
            Return mChecksumInfoList
        End Get

    End Property

    Private Sub CheckForUpload()

        mIsUploaded = UploadCheckDB.IsUploaded
        mChecksumInfoList = UploadCheckDB.MatchList

    End Sub

    Private mTargetRun = Nothing
    Public ReadOnly Property TargetRun() As FCSRun
        Get
            If mTargetRun Is Nothing Then mTargetRun = New FCSRun(OriginalPath)
            Return mTargetRun
        End Get

    End Property

    Private mIsUploaded = Nothing
    Public ReadOnly Property IsUploaded() As Boolean
        Get
            If mIsUploaded Is Nothing Then CheckForUpload()
            Return mIsUploaded
        End Get

    End Property

    Private mUploadUserSynch As UploadDatabase.UploadUserSynch
    Public Property UploadUserSynch() As UploadDatabase.UploadUserSynch
        Get
            Return mUploadUserSynch
        End Get
        Set(ByVal value As UploadDatabase.UploadUserSynch)
            mUploadUserSynch = value
        End Set
    End Property

    Private mUser As String
    Public Property User() As String
        Get
            Return mUser
        End Get
        Set(ByVal value As String)
            mUser = value
        End Set
    End Property

    Private mRun As String
    Public Property Run() As String
        Get
            Return mRun
        End Get
        Set(ByVal value As String)
            mRun = value
        End Set
    End Property

    Private mFullRunName As String
    Public Property FullRunName() As String
        Get
            Return mFullRunName
        End Get
        Set(ByVal value As String)
            mFullRunName = value
        End Set
    End Property

    Private mFcsServerPathList As List(Of String)
    Public Property FcsServerPathList() As List(Of String)
        Get
            Return mFcsServerPathList
        End Get
        Set(ByVal value As List(Of String))
            mFcsServerPathList = value
        End Set
    End Property

    Private mFcsServerRootList As List(Of String)
    Public Property FcsServerRootList() As List(Of String)
        Get
            Return mFcsServerRootList
        End Get
        Set(ByVal value As List(Of String))
            mFcsServerRootList = value
        End Set
    End Property

    Public Sub AnalyzeSynch()

        User = ""
        Run = ""
        FcsServerPathList = New List(Of String)

        For Each item In ChecksumInfoList
            User = item.Username
            Run = item.RXXXXX
            FullRunName = item.FullRunName
            FcsServerPathList.add(item.ServerPath)
        Next

        UploadUserSynch = New UploadDatabase.UploadUserSynch(User)
        FcsServerRootList = UploadUserSynch.UploadCurrentTargetDirectoryList

        For Each item In UploadUserSynch.UploadCurrentTargetDirectoryList
            Dim fullspec = System.IO.Path.Combine(item, FullRunName)

            If Not FcsServerPathList.Contains(fullspec) Then
                FcsServerPathList.add(fullspec)
            End If
        Next

    End Sub

    Private mScanThread As Threading.Thread
    Public ReadOnly Property ScanThread() As Threading.Thread
        Get
            Return mScanThread
        End Get
    End Property

    Private mCurrentServerPath As String
    Public Property CurrentServerPath() As String
        Get
            Return mCurrentServerPath
        End Get
        Set(ByVal value As String)
            mCurrentServerPath = value
        End Set
    End Property

    Public Sub LaunchSynchThread(path As String)

        CurrentServerPath = path

        mScanThread = New Threading.Thread(New Threading.ThreadStart(AddressOf SynchThread))
        mScanThread.Name = "Synch Run"
        mScanThread.Start()

    End Sub


    Public Event SynchTransferStatusEvent(file As String)
    Public Event SynchTransferDoneEvent(flag As Boolean)
    Public Sub SynchThread()

        Dim SuccessfulFlag As Boolean = True
        For Each item In FcsServerPathList
            If System.IO.Directory.Exists(item) Then
                If Not System.IO.Directory.GetFiles(item).Count = 0 Then
                    If HelperClasses.Utility.Create_Tree(CurrentServerPath) Then
                        For Each fil In System.IO.Directory.GetFiles(item)
                            Dim name = System.IO.Path.GetFileName(fil)
                            Dim target = System.IO.Path.Combine(CurrentServerPath, name)
                            Try
                                System.IO.File.Copy(fil, target)
                                RaiseEvent SynchTransferStatusEvent(target)
                            Catch ex As Exception
                                SuccessfulFlag = False
                            End Try
                        Next
                        Exit For
                    End If
                End If
            End If
        Next
        RaiseEvent SynchTransferDoneEvent(SuccessfulFlag)

    End Sub


End Class
