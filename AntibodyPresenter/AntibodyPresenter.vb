Public Class AntibodyPresenter

    Private mAntibodyView = Nothing
    Public ReadOnly Property AntibodyView() As AntibodyView.AntibodyView
        Get
            If mAntibodyView Is Nothing Then mAntibodyView = New AntibodyView.AntibodyView
            Return mAntibodyView
        End Get
    End Property

    Public Sub OpenPresenter()

        AntibodyView.AntibodyExcelSpec = "P:\NCIEIBFlowlabRoot\Databases\Antibody Requests since JAN 2023.xlsx"

        AddHandler AntibodyView.LoadEvent, AddressOf AntibodyViewLoadEventHandler

        AntibodyView.OpenForm()

    End Sub

    Private mAntibodySpire As AntibodySpireModel.AntibodySpire
    Public Property AntibodySpire() As AntibodySpireModel.AntibodySpire
        Get
            Return mAntibodySpire
        End Get
        Set(ByVal value As AntibodySpireModel.AntibodySpire)
            mAntibodySpire = value
        End Set
    End Property

    Private Sub AntibodyViewLoadEventHandler()

        AntibodySpire = New AntibodySpireModel.AntibodySpire(AntibodyView.AntibodyExcelSpec)
        AntibodyView.ViewDatTable = AntibodySpire.SpireDataTable
        AntibodyView.Form.ReflectDataTable

    End Sub

End Class
