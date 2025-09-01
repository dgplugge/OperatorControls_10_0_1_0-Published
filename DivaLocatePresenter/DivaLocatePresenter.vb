Public Class DivaLocatePresenter

    Private mDivaLocateView = Nothing
    Public ReadOnly Property DivaLocateView() As DivaLocateView.DivaLocateView
        Get
            If mDivaLocateView Is Nothing Then mDivaLocateView = New DivaLocateView.DivaLocateView
            Return mDivaLocateView
        End Get
    End Property

    Public Sub OpenForm()

        mDivaLocateView = New DivaLocateView.DivaLocateView
        AddHandler DivaLocateView.LoadEvent, AddressOf DivaLocateViewLoadEventHandler
        AddHandler DivaLocateView.ScanEvent, AddressOf DivaLocateViewScanEventHandler
        DivaLocateView.OpenForm()

    End Sub

    Private Sub DivaLocateViewLoadEventHandler()



    End Sub

    Private mDivaLocate As DivaLocateModel.DivaLocate
    Public Property DivaLocate() As DivaLocateModel.DivaLocate
        Get
            Return mDivaLocate
        End Get
        Set(ByVal value As DivaLocateModel.DivaLocate)
            mDivaLocate = value
        End Set
    End Property

    Private Sub DivaLocateViewScanEventHandler()

        DivaLocate = New DivaLocateModel.DivaLocate
        AddHandler DivaLocate.ExperimentFound, AddressOf DivaLocateExperimentFoundEventHandler
        DivaLocate.LaunchScanThread()

    End Sub

    Private Sub DivaLocateExperimentFoundEventHandler(file As String)

        DivaLocateView.CurrentPath = file
        DivaLocateView.Form.ReflectPath()

    End Sub

End Class
