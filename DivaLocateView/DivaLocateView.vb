Public Class DivaLocateView

    Private mForm As frmDivaLocate
    Public ReadOnly Property Form() As frmDivaLocate
        Get
            Return mForm
        End Get
    End Property

    Public Sub OpenForm()

        Form.Show()

    End Sub

    Public Sub New()

        mForm = New frmDivaLocate(Me)

    End Sub

    Public Event LoadEvent()
    Public Sub TriggerLoadEvent()

        RaiseEvent LoadEvent()

    End Sub

    Private Sub DivalocateCloseEventHandler()



    End Sub

    Public Event ScanEvent()
    Public Sub TriggerScanEvent()

        RaiseEvent ScanEvent()

    End Sub

    Private mCurrentPath As String
    Public Property CurrentPath() As String
        Get
            Return mCurrentPath
        End Get
        Set(ByVal value As String)
            mCurrentPath = value
        End Set
    End Property

End Class
