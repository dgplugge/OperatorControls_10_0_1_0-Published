Public Class MainExperInfoView


    Private mForm As frmMainExperInfo
    Public Property Form() As frmMainExperInfo
        Get
            Return mForm
        End Get
        Set(ByVal value As frmMainExperInfo)
            mForm = value
        End Set
    End Property

    Public Property CurrentRow As Integer
    Public Property CurrentDivaPath As String
    Public Property ExperInfoDataTable As DataTable

    Public Sub New()

        mForm = New frmMainExperInfo(Me)

    End Sub

    Public Sub OpenForm()

        Form.ShowDialog()

    End Sub

    Public Event LoadEvent()
    Public Sub TriggerLoadEvent()

        RaiseEvent LoadEvent()

    End Sub

    Public Event SelectDivaPathEvent()
    Friend Sub TriggerSelectDivaPathEvent()

        RaiseEvent SelectDivaPathEvent()

    End Sub
End Class
