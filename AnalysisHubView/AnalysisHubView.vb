Public Class AnalysisHubView

    Private mForm As frmAnalysisHub
    Public Property Form() As frmAnalysisHub
        Get
            Return mForm
        End Get
        Set(ByVal value As frmAnalysisHub)
            mForm = value
        End Set
    End Property

    Public Sub New()

        mForm = New frmAnalysisHub(Me)

    End Sub

    Public Sub OpenForm()

        Form.ShowDialog()

    End Sub

    Public Event LoadEvent()
    Public Sub TriggerLoadEvent()

        RaiseEvent LoadEvent()

    End Sub

    Public Event FlowControlEvent()
    Public Sub TriggerFlowControlEvent()

        RaiseEvent FlowControlEvent()

    End Sub

    Public Event ProtocolEditorEvent()
    Public Sub TriggerProtocolEditorEvent()

        RaiseEvent ProtocolEditorEvent()

    End Sub

    Public Event CropperEvent()
    Public Sub TriggerCropperEvent()

        RaiseEvent CropperEvent()

    End Sub

    Public Event EnvironmentEvent()
    Public Sub TriggerEnvironmentEvent()

        RaiseEvent EnvironmentEvent()

    End Sub

    Public Event WorkSyncEvent()
    Public Sub TriggerWorkSyncEvent()

        RaiseEvent WorkSyncEvent()

    End Sub

    Public Event DataSyncEvent()
    Public Sub TriggerDataSyncEvent()

        RaiseEvent DataSyncEvent()

    End Sub

    Public Event DataDownloadEvent()
    Public Sub TriggerDataDownloadEvent()

        RaiseEvent DataDownloadEvent()

    End Sub

    Private mVersion As String
    Public Property Version() As String
        Get
            Return mVersion
        End Get
        Set(ByVal value As String)
            mVersion = value
        End Set
    End Property

End Class
