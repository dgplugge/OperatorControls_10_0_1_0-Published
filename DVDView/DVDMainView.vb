Public Class DVDMainView

    Private mForm As frmDVDMain
    Public Property Form() As frmDVDMain
        Get
            Return mForm
        End Get
        Set(ByVal value As frmDVDMain)
            mForm = value
        End Set
    End Property

    Public Sub New()

        mForm = New frmDVDMain(Me)

    End Sub

    Public Sub OpenForm()

        Form.ShowDialog()

    End Sub

    Public Event LoadEvent()
    Public Sub TriggerLoadEvent()

        RaiseEvent LoadEvent()

        DivaRootStatus()

        DVDRootStatus()

    End Sub

    Public Property LocalDivaRoot As String
    Public Property CurrentPath As String


    Public Sub SetDVDDrive()

        Form.fbdDivaRoot.Description = "Select a DVD Drive"
        If Form.fbdDivaRoot.ShowDialog() = DialogResult.OK Then
            LocalDVDDrive = Form.fbdDivaRoot.SelectedPath
        End If

        DVDRootStatus()

    End Sub


    Public Sub SetDVDRoot()

        Form.fbdDivaRoot.Description = "Select a DVD Root"
        If Form.fbdDivaRoot.ShowDialog() = DialogResult.OK Then
            LocalDVDRoot = Form.fbdDivaRoot.SelectedPath
        End If

        DVDRootStatus()

    End Sub

    Public Sub SetDivaRoot()

        Form.fbdDivaRoot.Description = "Select a Diva Export Root"
        If Form.fbdDivaRoot.ShowDialog() = DialogResult.OK Then
            LocalDivaRoot = Form.fbdDivaRoot.SelectedPath
        End If

        DivaRootStatus()

    End Sub

    Private Sub DivaRootStatus()

        LocalDivaRootReady = Not LocalDivaRoot = ""
        Form.ReflectDivaRootStatus()
        Form.ReflectDivaRoot()

    End Sub

    Private Sub DVDRootStatus()

        LocalDVDRootReady = Not LocalDVDRoot = ""

        Form.ReflectDVDRootStatus()
        Form.ReflectDVDRoot()

    End Sub

    Private Sub DVDDriveStatus()

        LocalDVDDriveReady = Not LocalDVDDrive = ""

        Form.ReflectDVDRootStatus()
        Form.ReflectDVDRoot()

    End Sub

    Public Event ScanDivaEvent()
    Public Sub TriggerScanDivaEvent()

        RaiseEvent ScanDivaEvent()

    End Sub

    Public Event ScanDVDEvent()
    Public Sub TriggerScanDVDEvent()

        RaiseEvent ScanDVDEvent()

    End Sub

    Public Event DivaValidateEvent()
    Public Sub TriggerDivaValidateEvent()

        RaiseEvent DivaValidateEvent()

    End Sub

    Public Event DVDRootChangeEvent()
    Public Sub TriggerDVDRootChangeEvent()

        RaiseEvent DVDRootChangeEvent()

    End Sub



    Public Event DivaRootChangeEvent()
    Public Sub TriggerDivaRootChangeEvent()

        RaiseEvent DivaRootChangeEvent()

    End Sub

    Private mTopList As List(Of String)
    Public Property TopList() As List(Of String)
        Get
            Return mTopList
        End Get
        Set(ByVal value As List(Of String))
            mTopList = value
        End Set
    End Property

    Private mBottomList As List(Of String)
    Public Property BottomList() As List(Of String)
        Get
            Return mBottomList
        End Get
        Set(ByVal value As List(Of String))
            mBottomList = value
        End Set
    End Property

    Private mActiveDivaPathList As List(Of String)
    Public Property ActiveDivaPathList() As List(Of String)
        Get
            Return mActiveDivaPathList
        End Get
        Set(ByVal value As List(Of String))
            mActiveDivaPathList = value
        End Set
    End Property

    Private mFullDVDPathList As List(Of String)
    Public Property FullDVDPathList() As List(Of String)
        Get
            Return mFullDVDPathList
        End Get
        Set(ByVal value As List(Of String))
            mFullDVDPathList = value
        End Set
    End Property

    Private mFullDivaPathList As List(Of String)
    Public Property FullDivaPathList() As List(Of String)
        Get
            Return mFullDivaPathList
        End Get
        Set(ByVal value As List(Of String))
            mFullDivaPathList = value
        End Set
    End Property

    Private mNewFormFlag As Boolean = True
    Public Property NewFormFlag() As Boolean
        Get
            Return mNewFormFlag
        End Get
        Set(ByVal value As Boolean)
            mNewFormFlag = value
        End Set
    End Property

    Public Property LocalDVDDrive As String
    Public Property LocalDVDRoot As String
    Public Property LocalDVDRootReady As Boolean
    Public Property LocalDivaRootReady As Boolean
    Public Property CurrentDBExper As Object
    Public Property RefreshFlag As Boolean

    Private mDivaScannedFlag As Boolean = False
    Public Property DivaScannedFlag As Boolean
        Get
            Return mDivaScannedFlag
        End Get
        Set(value As Boolean)
            mDivaScannedFlag = value
        End Set
    End Property

    Public Property DVDMax As Decimal
    Public Property Status As String
    Public Property LocalDVDDriveReady As Boolean

    Public Event OfflineCheckEvent()
    Friend Sub TriggerOfflineCheckEvent()

        RaiseEvent OfflineCheckEvent()

    End Sub

    Public Event OfflineDeleteEvent()
    Friend Sub TriggerOfflineDeleteEvent()

        RaiseEvent OfflineDeleteEvent()

    End Sub

    Public Event DeleteRecordEvent()
    Friend Sub TriggerDeleteRecordEvent()

        RaiseEvent DeleteRecordEvent()

    End Sub

    Public Event RefreshDBEvent()
    Friend Sub TriggerRefreshDBEvent()

        RaiseEvent RefreshDBEvent()

    End Sub

    Public Event RecalculateNameEvent()
    Friend Sub TriggerRecalculateNameEvent()

        RaiseEvent RecalculateNameEvent()

    End Sub

    Public Event RenameEvent()
    Friend Sub TriggerRenameEvent()

        RaiseEvent RenameEvent()

    End Sub

    Public Event ShowUploadedEvent()
    Friend Sub TriggerShowUploadedEvent()

        RaiseEvent ShowUploadedEvent()

    End Sub

    Public Event ShowAllEvent()
    Friend Sub TriggerShowAllEvent()

        RaiseEvent ShowAllEvent()

    End Sub

    Public Event ResetEvent()
    Friend Sub TriggerResetEvent()

        RaiseEvent ResetEvent()

    End Sub

    Public Event AssignedUsersEvent()
    Friend Sub TriggerAssignedUsersEvent()

        RaiseEvent AssignedUsersEvent()

    End Sub

    Public Event CheckUploadedEvent()
    Friend Sub TriggerCheckUploadedEvent()

        RaiseEvent CheckUploadedEvent()

    End Sub

    Public Event ClearDatabaseEvent()
    Friend Sub TriggerClearDatabaseEvent()

        RaiseEvent ClearDatabaseEvent()

    End Sub

    Public Event OrganizeDVDEvent()
    Friend Sub TriggerOrganizeDVDEvent()

        RaiseEvent OrganizeDVDEvent()

    End Sub

    Private mAltDown As Boolean = False
    Public Property AltDown() As Boolean
        Get
            Return mAltDown
        End Get
        Set(value As Boolean)
            mAltDown = value
        End Set
    End Property

    Public Property PruneDVDFlag As Boolean = False
    Public Property PruneDivaFlag As Boolean = False

    Public Event ShowDatabasesEvent()
    Friend Sub TriggerShowDatabasesEvent()

        RaiseEvent ShowDatabasesEvent()

    End Sub

    Public Event DeleteLocalEvent()
    Friend Sub TriggerDeleteLocalEvent()

        RaiseEvent DeleteLocalEvent()

    End Sub

    Public Event ScanLocalEvent()
    Friend Sub TriggerScanLocalEvent()

        RaiseEvent ScanLocalEvent()

    End Sub

    Public Event BackupMediaEvent()
    Friend Sub TriggerBackupMediaEvent()

        RaiseEvent BackupMediaEvent()

    End Sub
End Class
