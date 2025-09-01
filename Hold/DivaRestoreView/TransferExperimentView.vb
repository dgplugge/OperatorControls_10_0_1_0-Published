Public Class TransferExperimentView

    Private mForm As frmTransferExperiment
    Public Property Form() As frmTransferExperiment
        Get
            Return mForm
        End Get
        Set(ByVal value As frmTransferExperiment)
            mForm = value
        End Set
    End Property

    Public Sub New()

        mForm = New frmTransferExperiment(Me)

    End Sub

    Public Sub OpenForm()

        Form.ShowDialog()

    End Sub

    Private mSourcePath As String
    Public Property SourcePath() As String
        Get
            Return mSourcePath
        End Get
        Set(ByVal value As String)
            mSourcePath = value
        End Set
    End Property

    Private mTargetPath As String
    Public Property TargetPath() As String
        Get
            Return mTargetPath
        End Get
        Set(ByVal value As String)
            mTargetPath = value
        End Set
    End Property

    Public Event LoadEvent()
    Public Sub TriggerLoadEvent()

        RaiseEvent LoadEvent()

    End Sub

    Public Event DownloadEvent()
    Public Sub TriggerDownloadEvent()

        RaiseEvent DownloadEvent()

    End Sub

    Private mFileCount As Integer
    Public Property FileCount() As Integer
        Get
            Return mFileCount
        End Get
        Set(ByVal value As Integer)
            mFileCount = value
        End Set
    End Property

End Class
