Public Class ServerDataView

    Private mForm As frmServerData
    Public Property Form() As frmServerData
        Get
            Return mForm
        End Get
        Set(ByVal value As frmServerData)
            mForm = value
        End Set
    End Property

    Public Sub New()

        mForm = New frmServerData(Me)

    End Sub

    Public Sub OpenForm()

        Form.ShowDialog()

    End Sub

    Public Event LoadEvent()
    Public Sub TriggerLoadEvent()

        RaiseEvent LoadEvent()

    End Sub

    Private mSourceRoot As String
    Public Property SourceRoot As String
        Get
            Return mSourceRoot
        End Get
        Set(value As String)
            mSourceRoot = value
        End Set
    End Property

    Private mCurrentSpec As String
    Public Property CurrentSpec As String
        Get
            Return mCurrentSpec
        End Get
        Set(value As String)
            mCurrentSpec = value
        End Set
    End Property

    Public Event SourceScanEvent()
    Public Sub TriggerSourceScanEvent()

        RaiseEvent SourceScanEvent()

    End Sub

    Public Event TargetScanEVent()
    Public Sub TriggerTargetScanEvent()

        RaiseEvent TargetScanEVent()

    End Sub

    Public Event VerifyEvent()
    Public Sub TriggerVerifyEvent()

        RaiseEvent VerifyEvent()

    End Sub

    Private mCurrentExperiment As String
    Public Property CurrentExperiment() As String
        Get
            Return mCurrentExperiment
        End Get
        Set(ByVal value As String)
            mCurrentExperiment = value
        End Set
    End Property

    Public Event CurrentExperEvent()
    Friend Sub TriggerCurrentExperEvent()

        RaiseEvent CurrentExperEvent()

    End Sub

    Private mExperSubPath As String
    Public Property ExperSubPath() As String
        Get
            Return mExperSubPath
        End Get
        Set(ByVal value As String)
            mExperSubPath = value
        End Set
    End Property

    Private mCurrentExisting As String
    Public Property CurrentExisting() As String
        Get
            Return mCurrentExisting
        End Get
        Set(ByVal value As String)
            mCurrentExisting = value
        End Set
    End Property

    Private mCurrentEmpty As String
    Public Property CurrentEmpty() As String
        Get
            Return mCurrentEmpty
        End Get
        Set(ByVal value As String)
            mCurrentEmpty = value
        End Set
    End Property

    Private mVerifyFlag As Boolean
    Public Property VerifyFlag() As Boolean
        Get
            Return mVerifyFlag
        End Get
        Set(ByVal value As Boolean)
            mVerifyFlag = value
        End Set
    End Property

End Class
