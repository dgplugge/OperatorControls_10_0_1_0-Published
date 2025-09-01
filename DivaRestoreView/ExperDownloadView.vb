Public Class ExperDownloadView

    Private mForm As frmExperDownload
    Public Property Form() As frmExperDownload
        Get
            Return mForm
        End Get
        Set(ByVal value As frmExperDownload)
            mForm = value
        End Set
    End Property

    Public Sub New()

        mForm = New frmExperDownload(Me)

    End Sub

    Sub OpenForm()

        Form.ShowDialog()

    End Sub

    Public Event LoadEvent()
    Public Sub TriggerLoadEvent()

        RaiseEvent LoadEvent()

    End Sub

    Public Event ChangeLocalRootEvent()
    Public Sub TriggerChangeLocalRootEvent()

        RaiseEvent ChangeLocalRootEvent()

    End Sub

    Public Event ToggleEvent()
    Public Sub TriggerToggleEvent()

        RaiseEvent ToggleEvent()

    End Sub

    Private mExperimentSource As String
    Public Property ExperimentSource() As String
        Get
            Return mExperimentSource
        End Get
        Set(ByVal value As String)
            mExperimentSource = value
        End Set
    End Property

    Private mExperimentTarget As String
    Public Property ExperimentTarget() As String
        Get
            Return mExperimentTarget
        End Get
        Set(ByVal value As String)
            mExperimentTarget = value
        End Set
    End Property

    Private mLocalRoot As String
    Public Property LocalRoot() As String
        Get
            Return mLocalRoot
        End Get
        Set(ByVal value As String)
            mLocalRoot = value
        End Set
    End Property

    Private mStatus As String
    Public Property Status() As String
        Get
            Return mStatus
        End Get
        Set(ByVal value As String)
            mStatus = value
        End Set
    End Property

    Private mOnOff As Boolean
    Public Property OnOff() As Boolean
        Get
            Return mOnOff
        End Get
        Set(ByVal value As Boolean)
            mOnOff = value
        End Set
    End Property

    Private mOnOffKeyword As String
    Public Property OnOffKeyword() As String
        Get
            Return mOnOffKeyword
        End Get
        Set(ByVal value As String)
            mOnOffKeyword = value
        End Set
    End Property

    Private mInitToggle As List(Of Boolean)
    Public Property InitToggle() As List(Of Boolean)
        Get
            Return mInitToggle
        End Get
        Set(ByVal value As List(Of Boolean))
            mInitToggle = value
        End Set
    End Property

    Private mFcsFileList As List(Of String)
    Public Property FcsFileList() As List(Of String)
        Get
            Return mFcsFileList
        End Get
        Set(ByVal value As List(Of String))
            mFcsFileList = value
        End Set
    End Property

    Public Event DownloadEvent()
    Friend Sub TriggerDownloadEvent()

        RaiseEvent DownloadEvent()

    End Sub

    Private mExperSize As Integer
    Public Property ExperSizeTimes100() As Integer
        Get
            Return mExperSize
        End Get
        Set(ByVal value As Integer)
            mExperSize = value
        End Set
    End Property

    Private mStatusSize As Integer
    Public Property StatusSizeTimes100() As Integer
        Get
            Return mStatusSize
        End Get
        Set(ByVal value As Integer)
            mStatusSize = value
        End Set
    End Property

    Private mTransferStatus As String
    Public Property TransferStatus() As String
        Get
            Return mTransferStatus
        End Get
        Set(ByVal value As String)
            mTransferStatus = value
        End Set
    End Property

    Private mTimeEstimate As String
    Public Property TimeEstimate() As String
        Get
            Return mTimeEstimate
        End Get
        Set(ByVal value As String)
            mTimeEstimate = value
        End Set
    End Property

End Class
