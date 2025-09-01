Imports TypeLibrary.LocalServerStates

Public Class FcsLocalScanView

    Private mForm As frmFcsLocalScan
    Public Property Form() As frmFcsLocalScan
        Get
            Return mForm
        End Get
        Set(ByVal value As frmFcsLocalScan)
            mForm = value
        End Set
    End Property

    Public Property Computer As String
    Public Property CurrentDrive As String
    Public Property DriveList As List(Of String)
    Public Property Status As String
    Public Property FcsPath As String

    Public Property EnableAbortFlag As Boolean

    Private mCurrentMissingFcsPathList As List(Of String) = New List(Of String)
    Public Property CurrentAddMissingToDBFcsPathList As List(Of String)
        Get
            Return mCurrentMissingFcsPathList
        End Get
        Set(value As List(Of String))
            mCurrentMissingFcsPathList = value
        End Set
    End Property

    Private mCurrentExistingFcsPathList As List(Of String) = New List(Of String)
    Public Property CurrentCullDBFcsPathList As List(Of String)
        Get
            Return mCurrentExistingFcsPathList
        End Get
        Set(value As List(Of String))
            mCurrentExistingFcsPathList = value
        End Set
    End Property

    Private mCurrentComboFcsPathList As List(Of String) = New List(Of String)
    Public Property CurrentComboFcsPathList As List(Of String)
        Get
            Return mCurrentComboFcsPathList
        End Get
        Set(value As List(Of String))
            mCurrentComboFcsPathList = value
        End Set
    End Property

    Private mNullList As List(Of String)
    Public Property NullList As List(Of String)
        Get
            Return mNullList
        End Get
        Set(value As List(Of String))
            mNullList = value
        End Set
    End Property
    Public Property FcsInfoScanFlag As Boolean = False

    Private Shared mCurrentFlagState As LocalFlagState = LocalFlagState.NoFlag
    Public Shared Property CurrentFlagState() As LocalFlagState
        Get
            Return mCurrentFlagState
        End Get
        Set(ByVal value As LocalFlagState)
            mCurrentFlagState = value
        End Set
    End Property

    Private Shared mCurrentActionState As LocalServerState = LocalServerState.NoAction
    Public Shared Property CurrentActionState() As LocalServerState
        Get
            Return mCurrentActionState
        End Get
        Set(ByVal value As LocalServerState)
            mCurrentActionState = value
        End Set
    End Property

    Public Property LoadingFlag As Boolean

    Private mRadioOff As Boolean = False
    Public Property RadioOff As Boolean
        Get
            Return mRadioOff
        End Get
        Set(value As Boolean)
            mRadioOff = value
        End Set
    End Property

    Private mRecordPathFlag As Boolean
    Public Property RecordPathFlag() As Boolean
        Get
            Return mRecordPathFlag
        End Get
        Set(ByVal value As Boolean)
            mRecordPathFlag = value
        End Set
    End Property

    Private mRecordFcsInfoFlag As Boolean = False
    Public Property RecordFcsInfoFlag() As Boolean
        Get
            Return mRecordFcsInfoFlag
        End Get
        Set(ByVal value As Boolean)
            mRecordFcsInfoFlag = value
        End Set
    End Property

    Private mRecordChecksumFlag As Boolean = False
    Public Property RecordChecksumFlag() As Boolean
        Get
            Return mRecordChecksumFlag
        End Get
        Set(ByVal value As Boolean)
            mRecordChecksumFlag = value
        End Set
    End Property

    Public Property RecordUserFlag As Boolean
    Public Property CurrentDBFcsPathList As List(Of String)

    Public Sub New()

        mForm = New frmFcsLocalScan(Me)

    End Sub

    Public Sub OpenForm()

        Form.ShowDialog()

    End Sub

    Public Event LoadEvent()
    Public Sub TriggerLoadEvent()

        RaiseEvent LoadEvent()

    End Sub

    Public Event ScanDriveEvent()
    Friend Sub TriggerScanDriveEvent()

        RaiseEvent ScanDriveEvent()

    End Sub

    Public Event RecordPathOnlyEvent()
    Friend Sub TriggerRecordPathOnlyEvent()

        RaiseEvent RecordPathOnlyEvent()

    End Sub

    Public Event AbortEvent()
    Friend Sub TriggerAbortEvent()

        RaiseEvent AbortEvent()

    End Sub

    Public Event DriveEvent()
    Friend Sub TriggerDriveEvent()

        RaiseEvent DriveEvent()

    End Sub

    Public Event FcsInfoEvent()
    Friend Sub TriggerFcsInfoEvent()

        RaiseEvent FcsInfoEvent()

    End Sub

    Public Event RecordInfoEvent()
    Friend Sub TriggerRecordInfoEvent()

        RaiseEvent RecordInfoEvent()

    End Sub

    Public Event CalcChecksumEvent()
    Friend Sub TriggerCalcChecksumEvent()

        RaiseEvent CalcChecksumEvent()

    End Sub

    Public Event RecordChecksumEvent()
    Friend Sub TriggerRecordChecksumEvent()

        RaiseEvent RecordChecksumEvent()

    End Sub

    Public Event ChangeListEvent()
    Friend Sub TriggerChangeListEvent()

        RaiseEvent ChangeListEvent()

    End Sub

    Public Event UserScanEvent()
    Friend Sub TriggerUserScanEvent()

        RaiseEvent UserScanEvent()

    End Sub

    Public Event RecordUserEvent()
    Friend Sub TriggerRecordUserEvent()

        RaiseEvent RecordUserEvent()

    End Sub

    Public Event ValidateDBEvent()
    Friend Sub TriggerValidateDBEvent()

        RaiseEvent ValidateDBEvent()

    End Sub

    Public Event RecordPurgeDBEvent()
    Friend Sub TriggerRecordPurgeDBEvent()

        RaiseEvent RecordPurgeDBEvent()

    End Sub
End Class
