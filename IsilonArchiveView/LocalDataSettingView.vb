Public Class LocalDataSettingView

    Private mForm As frmLocalDataSetting
    Public Property Form() As frmLocalDataSetting
        Get
            Return mForm
        End Get
        Set(ByVal value As frmLocalDataSetting)
            mForm = value
        End Set
    End Property

    Public Sub OpenForm()

        Form.ShowDialog()

    End Sub

    Public Sub New()

        mForm = New frmLocalDataSetting(Me)

    End Sub

    Public Event LoadEvent()
    Public Sub TriggerLoadEvent()

        RaiseEvent LoadEvent()

    End Sub

    Private mCurrentRoot As String
    Public Property CurrentRoot() As String
        Get
            Return mCurrentRoot
        End Get
        Set(ByVal value As String)
            mCurrentRoot = value
        End Set
    End Property

    Private mCurrentStatus As String
    Public Property CurrentStatus() As String
        Get
            Return mCurrentStatus
        End Get
        Set(ByVal value As String)
            mCurrentStatus = value
        End Set
    End Property

End Class
