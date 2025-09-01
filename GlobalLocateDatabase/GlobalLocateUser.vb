Imports GlobalLocateDatabase.GlobalLocateDataSetTableAdapters

Public Class GlobalLocateUser

    Private mUsername As String
    Public ReadOnly Property Username() As String
        Get
            Return mUsername
        End Get
    End Property

    Public Sub New(user As String)

        mUsername = user

    End Sub

    Private mLocalServerDivaInfoTableAdapter = Nothing
    Public ReadOnly Property LocalServerDivaInfoTableAdapter() As LocalServerDivaInfoTableAdapter
        Get
            If mLocalServerDivaInfoTableAdapter Is Nothing Then mLocalServerDivaInfoTableAdapter = New LocalServerDivaInfoTableAdapter
            Return mLocalServerDivaInfoTableAdapter
        End Get
    End Property

    Private mFCSRunLocationTableAdapter = Nothing
    Public ReadOnly Property FCSRunLocationTableAdapter() As FCSRunLocationTableAdapter
        Get
            If mFCSRunLocationTableAdapter Is Nothing Then mFCSRunLocationTableAdapter = New FCSRunLocationTableAdapter
            Return mFCSRunLocationTableAdapter
        End Get
    End Property

    Private mFullFcsRunsTableTableAdapter = Nothing
    Public ReadOnly Property FullFcsRunsTableTableAdapter() As FullFcsRunsTableTableAdapter
        Get
            If mFullFcsRunsTableTableAdapter Is Nothing Then mFullFcsRunsTableTableAdapter = New FullFcsRunsTableTableAdapter
            Return mFullFcsRunsTableTableAdapter
        End Get
    End Property

    Private mBackupExperInfoTableAdapter = Nothing
    Public ReadOnly Property BackupExperInfoTableAdapter() As BackupExperInfoTableAdapter
        Get
            If mBackupExperInfoTableAdapter Is Nothing Then mBackupExperInfoTableAdapter = New BackupExperInfoTableAdapter
            Return mBackupExperInfoTableAdapter
        End Get
    End Property


    Private mRunList As List(Of String)
    Public Property RunList() As List(Of String)
        Get
            Return mRunList
        End Get
        Set(ByVal value As List(Of String))
            mRunList = value
        End Set
    End Property

    Private mPathList As List(Of String)
    Public Property PathList() As List(Of String)
        Get
            Return mPathList
        End Get
        Set(ByVal value As List(Of String))
            mPathList = value
        End Set
    End Property

    Private mFcsRunScanThread As Threading.Thread
    Public Property FcsRunScanThread() As Threading.Thread
        Get
            Return mFcsRunScanThread
        End Get
        Set(ByVal value As Threading.Thread)
            mFcsRunScanThread = value
        End Set
    End Property

    Private mCurrentDatabase As TypeLibrary.CustomTypes.DatabaseSearchState
    Public Property CurrentDatabase() As TypeLibrary.CustomTypes.DatabaseSearchState
        Get
            Return mCurrentDatabase
        End Get
        Set(ByVal value As TypeLibrary.CustomTypes.DatabaseSearchState)
            mCurrentDatabase = value
        End Set
    End Property
    Public Sub LaunchSearch()

        mFcsRunScanThread = New Threading.Thread(New Threading.ThreadStart(AddressOf SearchThread))
        mFcsRunScanThread.Name = "Reserve Scanner"
        mFcsRunScanThread.Start()

    End Sub

    Public Event SearchDoneEvent(cnt As Integer)
    Private Sub SearchThread()

        Select Case CurrentDatabase
            Case TypeLibrary.CustomTypes.DatabaseSearchState.LocalServerDivaInfo
                RunList = (From row In LocalServerDivaInfoTableAdapter.GetDataByUsername(Username) Order By row.RunNumber Distinct Select row.Rxxxxx).ToList

                RaiseEvent SearchDoneEvent(RunList.Count)
            Case TypeLibrary.CustomTypes.DatabaseSearchState.BackupExperInfo
                RunList = (From row In BackupExperInfoTableAdapter.GetDataByUsername(Username) Order By row.RunNumber Distinct Select row.Rxxxxx).ToList

                RaiseEvent SearchDoneEvent(RunList.Count)

            Case TypeLibrary.CustomTypes.DatabaseSearchState.FCSRunLocation
                PathList = (From row In FCSRunLocationTableAdapter.GetDataByUsername(Username) Distinct Select row.Path).ToList

                RaiseEvent SearchDoneEvent(PathList.Count)
            Case TypeLibrary.CustomTypes.DatabaseSearchState.FullFcsRunsTable
                RunList = (From row In FullFcsRunsTableTableAdapter.GetDataByUsername(Username) Distinct Select row.RunName).ToList

                RaiseEvent SearchDoneEvent(RunList.Count)
            Case Else
        End Select

    End Sub

End Class
