Public Class frmAntibody

    Private mAntibodyView = Nothing
    Public ReadOnly Property AntibodyView As AntibodyView
        Get
            If mAntibodyView Is Nothing Then mAntibodyView = New AntibodyView
            Return mAntibodyView
        End Get
    End Property

    Public Sub New(view As AntibodyView)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        mAntibodyView = view

    End Sub

    Private Sub frmAntibody_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        AntibodyView.TriggerLoadEvent()

    End Sub

    Public Sub ReflectDataTable()

        dgvAntibody.DataSource = AntibodyView.ViewDatTable

    End Sub

    Private Sub cmdClose_Click(sender As Object, e As EventArgs) Handles cmdClose.Click

        Me.Close()

    End Sub

End Class
