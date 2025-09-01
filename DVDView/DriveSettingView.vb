Imports System.IO

Public Class DriveSettingView

    Private mForm As frmDriveSetting
    Public Property Form() As frmDriveSetting
        Get
            Return mForm
        End Get
        Set(ByVal value As frmDriveSetting)
            mForm = value
        End Set
    End Property

    Public Sub New()

        mForm = New frmDriveSetting(Me)

    End Sub

    Public Sub OpenForm()

        Form.ShowDialog()

    End Sub

    Public Event LoadEvent()
    Public Sub TriggerLoadEvent()

        RaiseEvent LoadEvent()

    End Sub


    Public Property DVDDriveExists As Boolean
    Public Property DVDDrive As String
    Public Property RemovableDriveExists As Boolean
    Public Property RemovableDrive As String
    Public Property CurrentRemovableDevice As String
    Public Property CurrentInfo As DriveInfo
    Public Property CurrentRemovableReady As Boolean
    Public Property SelectedPath As String
    Public Property MediaConfigSpec As String

    Private mCurrentMediaIdent As String
    Public Property CurrentMediaIdent() As String
        Get
            Return mCurrentMediaIdent
        End Get
        Set(ByVal value As String)
            mCurrentMediaIdent = value
        End Set
    End Property

    Private mMediaLabel As String
    Public Property MediaLabel() As String
        Get
            Return mMediaLabel
        End Get
        Set(ByVal value As String)
            mMediaLabel = value
        End Set
    End Property


    Private mMediaIdentList As List(Of String)
    Public Property MediaIdentList() As List(Of String)
        Get
            Return mMediaIdentList
        End Get
        Set(ByVal value As List(Of String))
            mMediaIdentList = value
        End Set
    End Property

    '    Public Property CurrentMediaIdent As Object

    Private mCurrentPathIndex As Integer = 0
    Public Property CurrentPathIndex() As Integer
        Get
            Return mCurrentPathIndex
        End Get
        Set(ByVal value As Integer)
            mCurrentPathIndex = value
        End Set
    End Property

    Private mCurrentIdentIndex As Integer = 0
    Public Property CurrentIdentIndex() As Integer
        Get
            Return mCurrentIdentIndex
        End Get
        Set(ByVal value As Integer)
            mCurrentIdentIndex = value
        End Set
    End Property


    Public Property CurrentRootPath As String
    Public Property CurrentMediaLabel As String
    Public Property Status As String
    Public Property PathList As List(Of String)
    Public Property AvailableIndentsList As List(Of String)
    Public Property MappingToPath As List(Of Integer)
    Public Property ScanFlag As Boolean
    Public Property LocalPathList As List(Of String)

    Public Event SetRemovableEvent()
    Friend Sub TriggerSetRemovableEvent()

        RaiseEvent SetRemovableEvent()

    End Sub

    Public Event SetDVDEvent()
    Friend Sub TriggerSetDVDEvent()

        RaiseEvent SetDVDEvent()

    End Sub

    Public Event NewConfigEvent()
    Friend Sub TriggerNewConfigEvent()

        RaiseEvent NewConfigEvent()

    End Sub

    Public Event SelectConfigEvent()
    Friend Sub TriggerSelectConfigEvent()

        RaiseEvent SelectConfigEvent()

    End Sub

    Public Event SetMediaEvent()
    Friend Sub TriggerSetMediaEvent()

        RaiseEvent SetMediaEvent()

    End Sub

    Public Event ScanFullDriveEvent()
    Friend Sub TriggerScanFullDriveEvent()

        RaiseEvent ScanFullDriveEvent()

    End Sub


    Public Event ScanEvent()
    Friend Sub TriggerScanEvent()

        RaiseEvent ScanEvent()

    End Sub

    Public Event IdentEvent()
    Friend Sub TriggerIdentEvent()

        RaiseEvent IdentEvent()

    End Sub

    Public Event RecordEvent()
    Friend Sub TriggerRecordEvent()

        RaiseEvent RecordEvent()

    End Sub

    Public Event SelectDriveEvent()
    Friend Sub TriggerSelectDriveEvent()

        RaiseEvent SelectDriveEvent()

    End Sub

    Private mRemovableDriveList As List(Of String)
    Public Property RemovableDriveList() As List(Of String)
        Get
            Return mRemovableDriveList
        End Get
        Set(ByVal value As List(Of String))
            mRemovableDriveList = value
        End Set
    End Property

    Private mAnythingMissingFlag As Boolean
    Public Property AnythingMissingFlag() As Boolean
        Get
            Return mAnythingMissingFlag
        End Get
        Set(ByVal value As Boolean)
            mAnythingMissingFlag = value
        End Set
    End Property

    Public Property SelectDrive As Object
    Public Property SelectDriveIndex As Integer
End Class
