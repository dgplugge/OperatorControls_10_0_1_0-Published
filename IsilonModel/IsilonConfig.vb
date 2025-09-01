Public Class IsilonConfig

    Private Shared mExperimentServerRoot = "\\ncifs-eib-p.nci.nih.gov\Group04\EIB\NCIEIBFlowlabRoot\GlobalUserRoot"
    Public Shared ReadOnly Property ExperimentServerRoot() As String
        Get
            Return mExperimentServerRoot
        End Get
    End Property

End Class
