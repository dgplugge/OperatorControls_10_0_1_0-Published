Public Class AntibodyView

    Private mForm As frmAntibody
    Public Property Form() As frmAntibody
        Get
            Return mForm
        End Get
        Set(ByVal value As frmAntibody)
            mForm = value
        End Set
    End Property

    Public Property AntibodyExcelSpec As String
    Public Property ViewDatTable As DataTable

    Public Sub OpenForm()

        Form.ShowDialog()

    End Sub

    Public Sub New()

        mForm = New frmAntibody(Me)

    End Sub

    Public Event LoadEvent()
    Public Sub TriggerLoadEvent()

        RaiseEvent LoadEvent()

    End Sub

End Class
