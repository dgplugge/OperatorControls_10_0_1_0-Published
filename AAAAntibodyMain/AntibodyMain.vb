Module AntibodyMain

    Private mAntibodyPresenter = Nothing
    Public ReadOnly Property AntibodyPresenter() As AntibodyPresenter.AntibodyPresenter
        Get
            If mAntibodyPresenter Is Nothing Then mAntibodyPresenter = New AntibodyPresenter.AntibodyPresenter
            Return mAntibodyPresenter
        End Get
    End Property

    Public Sub Main()

        AntibodyPresenter.OpenPresenter()

    End Sub


End Module
