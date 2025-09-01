Public Class DivaConstaints

    Private Shared mDivaOverviewXmlFilename As String = "DivaOverview.Xml"
    Public Shared ReadOnly Property DivaOverviewXmlFilename() As String
        Get
            Return mDivaOverviewXmlFilename
        End Get
    End Property

    Private Shared mDivaEndPointsListXmlFilename As String = "EndPointsList.Xml"
    Public Shared ReadOnly Property DivaEndPointsListXmlFilename() As String
        Get
            Return mDivaEndPointsListXmlFilename
        End Get
    End Property

    Private Shared mDivaExperimentsXmlFilename As String = "Experiments.Xml"
    Public Shared ReadOnly Property DivaExperimentsXmlFilename() As String
        Get
            Return mDivaExperimentsXmlFilename
        End Get
    End Property

End Class
