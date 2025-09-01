Public Class ServerApps

    Private Shared mServerAppsList = Nothing
    Public Shared ReadOnly Property ServerAppsList() As List(Of String)
        Get
            If mServerAppsList Is Nothing Then
                mServerAppsList = New List(Of String)
                mServerAppsList.Add("\\ncifs-eib-p.nci.nih.gov\Group04\EIB\NCIEIBFlowlabRoot\WWW\OperatorControls.application")
                mServerAppsList.Add("\\ncifs-eib-p.nci.nih.gov\Group04\EIB\NCIEIBFlowlabRoot\WWW\AdminMain.application")
                mServerAppsList.Add("\\ncifs-eib-p.nci.nih.gov\Group04\EIB\NCIEIBFlowlabRoot\WWW\MyAnalysisHub\MyAnalysisHub.application")
                mServerAppsList.Add("\\ncifs-eib-p.nci.nih.gov\Group04\EIB\NCIEIBFlowlabRoot\WWW\Development\AAAOperatorHubDevelopment.application")
                'mServerAppsList.Add("\\nci-01855598.nih.gov\WWW\BetaDistribution\ActiveRunTracker.application")
                'mServerAppsList.Add("\\nci-01855598\WWW\OperatorControls\OperatorControlsMain.application")
                'mServerAppsList.Add("\\ncifs-eib-p.nci.nih.gov\Group04\EIB\NCIEIBFlowlabRoot\WWW\CodeAnalysis\AAACodeAnalysisMain.application")
                'mServerAppsList.Add("\\nci-01855598.nih.gov\WWW\BetaDistribution\DivaArchive.application")
            End If
            Return mServerAppsList
        End Get
    End Property

End Class
