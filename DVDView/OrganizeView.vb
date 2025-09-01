Public Class OrganizeView

    Private mForm As frmOrganize
    Public Property Form() As frmOrganize
        Get
            Return mForm
        End Get
        Set(ByVal value As frmOrganize)
            mForm = value
        End Set
    End Property

    Public Sub New()

        mForm = New frmOrganize(Me)

    End Sub

    Public Sub OpenForm()

        Form.ShowDialog()

    End Sub

    Public Event LoadEvent()
    Public Sub TriggerLoadEvent()

        RaiseEvent LoadEvent()

    End Sub


End Class
