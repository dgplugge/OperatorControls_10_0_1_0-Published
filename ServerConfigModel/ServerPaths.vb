Public Class ServerPaths

    '    Public Shared RemoteSettingsPath As String = "\\nci-01855598\Upload\Settings"
    '    Public Shared RemoteMachinePath As String = "\\nci-01855598\Upload\Reserve\Machines"
    '    Private mUploadRoot As String = "\\nci-01855598\Upload"

    '    Public Shared FTP_Path As String = "\\nci-01855598\FTP_root\runs"
    '    Public Shared AriaRunRoot As String = "\\nci-01855598\Upload\FCSRun"
    '    Public Shared RemoteSettingsPath As String = "\\nci-01855598\Upload\Settings"
    '    Public Shared RemoteMachinePath As String = "\\nci-01855598\Upload\Reserve\Machines"
    '    Public Shared RemoteUserPath As String = "\\nci-01855598\Upload\Reserve\Users"

    Private Shared mServerExperimentsList = Nothing
    Public Shared ReadOnly Property ServerExperimentsList As ArrayList
        Get
            If mServerExperimentsList Is Nothing Then
                ScanAllShares()
            End If
            Return mServerExperimentsList
        End Get
    End Property

    Private Shared mServerUsersRootList = Nothing
    Public Shared ReadOnly Property ServerUsersRootList As ArrayList
        Get
            If mServerUsersRootList Is Nothing Then
                ScanAllShares()
            End If
            Return mServerUsersRootList
        End Get
    End Property

    Private Shared mSoftwareDistributionRootsList = Nothing
    Public Shared ReadOnly Property SoftwareDistributionRootsList As ArrayList
        Get
            If mSoftwareDistributionRootsList Is Nothing Then
                ScanAllShares()
            End If
            Return mSoftwareDistributionRootsList
        End Get
    End Property

    Private Shared mNciServerPath As String = "\\nciis-p001.nci.nih.gov\Project04\EIB"
    Public Shared ReadOnly Property NciServerPath() As String
        Get
            Return mNciServerPath
        End Get
    End Property

    Private Shared mServerUsersSpaceRootList = Nothing
    Public Shared ReadOnly Property ServerUsersSpaceRootList As ArrayList
        Get
            If mServerUsersSpaceRootList Is Nothing Then
                ScanAllShares()
            End If
            Return mServerUsersSpaceRootList
        End Get
    End Property

    Private Shared Sub ScanAllShares()

        mServerExperimentsList = New ArrayList
        mServerFcsRunList = New ArrayList
        mServerUsersRootList = New ArrayList
        mSoftwareDistributionRootsList = New ArrayList
        mServerDatabaseList = New ArrayList
        mServerUsersSpaceRootList = New ArrayList

        For idx = 0 To ServerShares.SharePart.Count - 1
            Dim tst1 = System.IO.Path.Combine(ServerShares.ShareNames(idx), "Database")
            If System.IO.Directory.Exists(tst1) Then mServerDatabaseList.add(tst1)
            Dim tst10 = System.IO.Path.Combine(ServerShares.ShareNames(idx), "Databases")
            If System.IO.Directory.Exists(tst10) Then mServerDatabaseList.add(tst10)
            Dim tst = System.IO.Path.Combine(ServerShares.ShareNames(idx), "FcsRun")
            If System.IO.Directory.Exists(tst) Then mServerFcsRunList.add(tst)
            Dim tst2 = System.IO.Path.Combine(ServerShares.ShareNames(idx), "Experiments")
            If System.IO.Directory.Exists(tst2) Then mServerExperimentsList.add(tst2)
            Dim tst3 = System.IO.Path.Combine(ServerShares.ShareNames(idx), "Users")
            If System.IO.Directory.Exists(tst3) Then mServerUsersRootList.add(tst3)
            If System.IO.Directory.Exists(tst3) Then mServerUsersSpaceRootList.add(tst3)

            Dim tst6 = System.IO.Path.Combine(ServerShares.ShareNames(idx), "Www")
            If System.IO.Directory.Exists(tst3) Then mSoftwareDistributionRootsList.add(tst6)
        Next

        For idx = 0 To ServerShares.SharePart.Count - 1
            If ServerShares.SharePart(idx).ToString.ToLower = "users" Then mServerUsersSpaceRootList.add(ServerShares.ShareNames(idx))
        Next

    End Sub

    Private Shared Sub ScanAllSharesPlusNciis()

        mServerExperimentsList = New ArrayList
        mServerFcsRunList = New ArrayList
        mServerUsersRootList = New ArrayList
        mSoftwareDistributionRootsList = New ArrayList
        mServerDatabaseList = New ArrayList
        For idx = 0 To ServerShares.SharePart.Count - 1
            Dim tst1 = System.IO.Path.Combine(ServerShares.ShareNames(idx), "Database")
            If System.IO.Directory.Exists(tst1) Then mServerDatabaseList.add(tst1)
            Dim tst10 = System.IO.Path.Combine(ServerShares.ShareNames(idx), "Databases")
            If System.IO.Directory.Exists(tst10) Then mServerDatabaseList.add(tst10)
            Dim tst = System.IO.Path.Combine(ServerShares.ShareNames(idx), "FcsRun")
            If System.IO.Directory.Exists(tst) Then mServerFcsRunList.add(tst)
            Dim tst2 = System.IO.Path.Combine(ServerShares.ShareNames(idx), "Experiments")
            If System.IO.Directory.Exists(tst2) Then mServerExperimentsList.add(tst2)
            Dim tst3 = System.IO.Path.Combine(ServerShares.ShareNames(idx), "Users")
            If System.IO.Directory.Exists(tst3) Then mServerUsersRootList.add(tst3)
            Dim tst6 = System.IO.Path.Combine(ServerShares.ShareNames(idx), "Www")
            If System.IO.Directory.Exists(tst3) Then mSoftwareDistributionRootsList.add(tst6)
        Next
        Dim tst4 = System.IO.Path.Combine(NciServerPath, "FcsRun")
        If System.IO.Directory.Exists(tst4) Then mServerFcsRunList.add(tst4)
        Dim tst5 = System.IO.Path.Combine(NciServerPath, "Experiments")
        If System.IO.Directory.Exists(tst5) Then mServerExperimentsList.add(tst5)
        Dim tst7 = System.IO.Path.Combine(NciServerPath, "Www")
        If System.IO.Directory.Exists(tst7) Then mSoftwareDistributionRootsList.add(tst7)
        Dim tst8 = System.IO.Path.Combine(NciServerPath, "Database")
        If System.IO.Directory.Exists(tst8) Then mServerDatabaseList.add(tst8)
        Dim tst80 = System.IO.Path.Combine(NciServerPath, "Databases")
        If System.IO.Directory.Exists(tst80) Then mServerDatabaseList.add(tst80)

    End Sub

    Private Shared mServerFcsRunList = Nothing
    Public Shared ReadOnly Property ServerFcsRunList As ArrayList
        Get
            If mServerFcsRunList Is Nothing Then ScanAllShares()
            Return mServerFcsRunList
        End Get
    End Property

    Private Shared mServerFtpList = Nothing
    Public Shared ReadOnly Property ServerFtpList As ArrayList
        Get
            If mServerFtpList Is Nothing Then
                Dim idx
                mServerFtpList = New ArrayList
                For idx = 0 To ServerShares.SharePart.Count - 1
                    If ServerShares.SharePart(idx).ToString.ToLower = "ftp_root" Then mServerSoftwareList.add(ServerShares.ShareNames(idx))
                Next
            End If
            Return mServerFtpList
        End Get
    End Property

    Private Shared mServerSoftwareList = Nothing
    Public Shared ReadOnly Property ServerSoftwareList As ArrayList
        Get
            If mServerSoftwareList Is Nothing Then
                Dim idx
                mServerSoftwareList = New ArrayList
                For idx = 0 To ServerShares.SharePart.Count - 1
                    If ServerShares.SharePart(idx).ToString.ToLower = "software" Then mServerSoftwareList.add(ServerShares.ShareNames(idx))
                Next
            End If
            Return mServerSoftwareList
        End Get
    End Property

    Private Shared mServerUploadList = Nothing
    Public Shared ReadOnly Property ServerUploadList As ArrayList
        Get
            If mServerUploadList Is Nothing Then
                Dim idx
                mServerUploadList = New ArrayList
                For idx = 0 To ServerShares.ShareNames.Count - 1
                    If ServerShares.SharePart(idx).ToString.ToLower = "upload" Then mServerUploadList.add(ServerShares.ShareNames(idx))
                Next
            End If
            Return mServerUploadList
        End Get
    End Property

    Private Shared mServerDistributionList = Nothing
    Public Shared ReadOnly Property ServerDistributionList As ArrayList
        Get
            If mServerDistributionList Is Nothing Then
                Dim idx
                mServerDistributionList = New ArrayList
                For idx = 0 To ServerShares.ShareNames.Count - 1
                    If ServerShares.SharePart(idx).ToString.ToLower = "distribution" Then mServerDistributionList.add(ServerShares.ShareNames(idx))
                Next
            End If
            Return mServerDistributionList
        End Get
    End Property

    Private Shared mServerDatabaseList = Nothing
    Public Shared ReadOnly Property ServerDatabaseList As ArrayList
        Get
            If mServerDatabaseList Is Nothing Then ScanAllShares()
            Return mServerDatabaseList
        End Get
    End Property

    Private Shared mShareDatabaseList = Nothing
    Public Shared ReadOnly Property ShareDatabaseList As ArrayList
        Get
            If mShareDatabaseList Is Nothing Then
                Dim idx
                mShareDatabaseList = New ArrayList
                For idx = 0 To ServerShares.ShareNames.Count - 1
                    If ServerShares.SharePart(idx).ToString.ToLower.Contains("database") Then mShareDatabaseList.add(ServerShares.ShareNames(idx))
                Next
            End If
            Return mShareDatabaseList
        End Get
    End Property

    Private Shared mRemoteUploadUserPath = Nothing
    Public Shared ReadOnly Property RemoteUploadUserPath() As String
        Get
            If mRemoteUploadUserPath Is Nothing Then
                mRemoteUploadUserPath = ""
                For Each item In ServerUploadList
                    Dim path = System.IO.Path.Combine(item, "Reserve")
                    path = System.IO.Path.Combine(path, "Users")
                    If System.IO.Directory.Exists(path) Then
                        mRemoteUploadUserPath = path
                        Exit For
                    End If
                Next
            End If
            Return mRemoteUploadUserPath
        End Get
    End Property

    Private Shared mRemoteUploadMachinePath = Nothing
    Public Shared ReadOnly Property RemoteUploadMachinePath() As String
        Get
            If mRemoteUploadMachinePath Is Nothing Then
                mRemoteUploadMachinePath = ""
                For Each item In ServerUploadList
                    Dim path = System.IO.Path.Combine(item, "Reserve")
                    path = System.IO.Path.Combine(path, "Machines")
                    If System.IO.Directory.Exists(path) Then
                        mRemoteUploadMachinePath = path
                        Exit For
                    End If
                Next
            End If
            Return mRemoteUploadMachinePath
        End Get
    End Property

    Private Shared mRemoteBenchmarksPath = Nothing
    Public Shared ReadOnly Property RemoteBenchmarksPath() As String
        Get
            If mRemoteBenchmarksPath Is Nothing Then
                mRemoteBenchmarksPath = ""
                For Each item In ServerUploadList
                    Dim path = System.IO.Path.Combine(item, "Benchmarks")
                    If System.IO.Directory.Exists(path) Then
                        mRemoteBenchmarksPath = path
                        Exit For
                    End If
                Next
            End If
            Return mRemoteBenchmarksPath
        End Get
    End Property

    Private Shared mRemoteSettingsPath = Nothing
    Public Shared ReadOnly Property RemoteSettingsPath() As String
        Get
            If mRemoteSettingsPath Is Nothing Then
                mRemoteSettingsPath = ""
                For Each item In ServerUploadList
                    Dim path = System.IO.Path.Combine(item, "Settings")
                    If System.IO.Directory.Exists(path) Then
                        mRemoteSettingsPath = path
                        Exit For
                    End If
                Next
            End If
            Return mRemoteSettingsPath
        End Get
    End Property

    Private Shared mServerFtpRunPath = Nothing
    Public Shared ReadOnly Property ServerFtpRunPath() As String
        Get
            If mServerFtpRunPath Is Nothing Then
                mServerFtpRunPath = ""
                For Each item In ServerFtpList
                    Dim path = System.IO.Path.Combine(item, "Runs")
                    If System.IO.Directory.Exists(path) Then
                        mServerFtpRunPath = path
                        Exit For
                    End If
                Next
            End If
            Return mServerFtpRunPath
        End Get
    End Property

    Private Shared mServerLogPath = Nothing
    Public Shared ReadOnly Property ServerLogPath() As String
        Get
            If mServerLogPath Is Nothing Then
                mServerLogPath = ""
                For Each item In ServerUploadList
                    Dim path = System.IO.Path.Combine(item, "Logs")
                    If System.IO.Directory.Exists(path) Then
                        mServerLogPath = path
                        Exit For
                    End If
                Next
            End If
            Return mServerLogPath
        End Get
    End Property

    '    Private Shared mServerLocation = "\\nci-01855598\Distribution\PVW License"
    Private Shared mServerLicensePath = Nothing
    Public Shared ReadOnly Property ServerLicensePath() As String
        Get
            If mServerLicensePath Is Nothing Then
                mServerLicensePath = ""
                For Each item In ServerDistributionList
                    Dim path = System.IO.Path.Combine(item, "PVW License")
                    If System.IO.Directory.Exists(path) Then
                        mServerLicensePath = path
                        Exit For
                    End If
                Next
            End If
            Return mServerLicensePath
        End Get
    End Property

    Private Shared mServerDynamics = Nothing
    Public Shared ReadOnly Property ServerDynamics() As ServerDynamic
        Get
            If mServerDynamics Is Nothing Then mServerDynamics = New ServerDynamic(ServerPaths.ServerDatabasePath, "ExperimentConfig")
            Return mServerDynamics
        End Get
    End Property

    Private Shared mServerExperimentPath = Nothing
    Public Shared ReadOnly Property ServerExperimentPath() As String
        Get
            If mServerExperimentPath Is Nothing Then
                mServerExperimentPath = ServerExperimentsList(0)
                If ServerDynamics.Exists("ExperimentPath") Then
                    Dim tst = ServerDynamics.GetSetting("ExperimentPath")
                    If System.IO.Directory.Exists(tst) Then mServerExperimentPath = tst
                End If
            End If
            Return mServerExperimentPath
        End Get
    End Property

    Private Shared mServerUsersRootPath = Nothing
    Public Shared ReadOnly Property ServerUsersRootPath() As String
        Get
            If mServerUsersRootPath Is Nothing Then
                mServerUsersRootPath = ServerFcsRunList(0)
                If ServerDynamics.Exists("UsersPath") Then
                    Dim tst = ServerDynamics.GetSetting("UsersPath")
                    If System.IO.Directory.Exists(tst) Then mServerUsersRootPath = tst
                End If
            End If
            Return mServerUsersRootPath
        End Get
    End Property

    Private Shared mServerSoftwareRootPath = Nothing
    Public Shared ReadOnly Property ServerSoftwareRootPath() As String
        Get
            If mServerSoftwareRootPath Is Nothing Then mServerSoftwareRootPath = ServerSoftwareList(0)
            Return mServerSoftwareRootPath
        End Get
    End Property


    Private Shared mServerFcsRunPath = Nothing
    Public Shared ReadOnly Property ServerFcsRunPath() As String
        Get
            If mServerFcsRunPath Is Nothing Then
                mServerFcsRunPath = ""
                For Each item In ServerUploadList
                    Dim path = System.IO.Path.Combine(item, "FcsRun")
                    If System.IO.Directory.Exists(path) Then
                        mServerFcsRunPath = path
                        Exit For
                    End If
                Next
            End If
            Return mServerFcsRunPath
        End Get
    End Property

    Private Shared mServerDatabasePath = Nothing
    Public Shared ReadOnly Property ServerDatabasePath() As String
        Get
            If mServerDatabasePath Is Nothing Then mServerDatabasePath = ShareDatabaseList(0)
            Return mServerDatabasePath
        End Get
    End Property

    ' dgp rev 7/15/09 Path to Server
    Private Shared mServerUserLogPath = Nothing
    Public Shared ReadOnly Property ServerUserLogPath() As String
        Get
            If mServerUserLogPath Is Nothing Then
                mServerUserLogPath = System.IO.Path.Combine(ServerPaths.ServerUsersRootPath, Environment.UserName)
                mServerUserLogPath = System.IO.Path.Combine(mServerUserLogPath, "Logging")
            End If
            Return mServerUserLogPath
        End Get
    End Property

    Private Shared mServerPVWCurrentVersion = Nothing
    Public Shared ReadOnly Property ServerPVWCurrentVersion() As String
        Get
            If mServerPVWCurrentVersion Is Nothing Then
                mServerPVWCurrentVersion = ""
                For Each item In ServerDistributionList
                    Dim path = System.IO.Path.Combine(item, "Versions")
                    If System.IO.Directory.Exists(path) Then
                        path = System.IO.Path.Combine(path, "Current")
                        If System.IO.Directory.Exists(path) Then
                            mServerPVWCurrentVersion = path
                            Exit For
                        End If
                    End If
                Next
            End If
            Return mServerPVWCurrentVersion
        End Get
    End Property

    Private Shared mServerPVWVersionPath = Nothing
    Public Shared ReadOnly Property ServerPVWVersionPath() As String
        Get
            If mServerPVWVersionPath Is Nothing Then
                mServerPVWVersionPath = ""
                For Each item In ServerDistributionList
                    Dim path = System.IO.Path.Combine(item, "Versions")
                    If System.IO.Directory.Exists(path) Then
                        mServerPVWVersionPath = path
                        Exit For
                    End If
                Next
            End If
            Return mServerPVWVersionPath
        End Get
    End Property



    ' dgp rev 7/15/08 Download the latest distribution from the Server
    Public Shared ReadOnly Property CheckServerPVWCurrentVersion As Boolean
        Get
            Return System.IO.Directory.Exists(ServerPVWCurrentVersion)
        End Get
    End Property

    Private Shared mGlobalLogServerPath = Nothing
    Public Shared ReadOnly Property GlobalLogServerPath() As String
        Get
            If mGlobalLogServerPath Is Nothing Then
                mGlobalLogServerPath = ""
                For Each item In ShareDatabaseList
                    Dim path = System.IO.Path.Combine(item, "Logging")
                    If System.IO.Directory.Exists(path) Then
                        mGlobalLogServerPath = path
                        Exit For
                    End If
                Next
            End If
            Return mGlobalLogServerPath
        End Get
    End Property

    Private Shared mDataInfoRoot = Nothing

    ' dgp rev 4/29/09 Data Inforamation - checksum list, user, run
    Public Shared ReadOnly Property ServerUserDataInfoRoot()
        Get
            If (mDataInfoRoot Is Nothing) Then
                For Each item In ServerUsersRootList
                    Dim path = System.IO.Path.Combine(item, Environment.UserName)
                    mDataInfoRoot = System.IO.Path.Combine(mDataInfoRoot, "Settings")
                    mDataInfoRoot = System.IO.Path.Combine(mDataInfoRoot, "Data")
                    If System.IO.Directory.Exists(path) Then
                        mDataInfoRoot = path
                        Exit For
                    End If
                Next
            End If
            Return mDataInfoRoot
        End Get
    End Property



End Class
