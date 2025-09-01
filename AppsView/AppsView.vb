Public Class AppsView

    Private mForm As frmApps
    Public Property Form() As frmApps
        Get
            Return mForm
        End Get
        Set(ByVal value As frmApps)
            mForm = value
        End Set
    End Property

    Public Sub New()

        mForm = New frmApps(Me)

    End Sub

    Public Sub OpenForm()

        Form.ShowDialog()

    End Sub

    Public Event LoadEvent()
    Public Sub TriggerLoadEvent()

        RaiseEvent LoadEvent()

    End Sub


    Public Event InstallEvent()
    Friend Sub TriggerInstallEvent()

        RaiseEvent InstallEvent()

    End Sub

    Public Event RemoveEvent()
    Friend Sub TriggerRemoveEvent()

        RaiseEvent RemoveEvent()

    End Sub

    Private mAvailableClickOnceInstalledFlagList As List(Of Boolean)
    Public Property AvailableClickOnceInstalledFlagList() As List(Of Boolean)
        Get
            Return mAvailableClickOnceInstalledFlagList
        End Get
        Set(ByVal value As List(Of Boolean))
            mAvailableClickOnceInstalledFlagList = value
        End Set
    End Property

    Private mAvailableClickOnceNames As List(Of String)
    Public Property AvailableClickOnceNames() As List(Of String)
        Get
            Return mAvailableClickOnceNames
        End Get
        Set(ByVal value As List(Of String))
            mAvailableClickOnceNames = value
        End Set
    End Property

    Private mAllClickOnce As List(Of String)
    Public Property AllClickOnce() As List(Of String)
        Get
            Return mAllClickOnce
        End Get
        Set(ByVal value As List(Of String))
            mAllClickOnce = value
        End Set
    End Property

    Public Property SelectCurrentIndex As Integer
    Public Property SelectAvailableIndex As Integer
End Class
