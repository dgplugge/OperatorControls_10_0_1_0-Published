Public Class IsilonLocation

    Private mIsilonRootPath As String = "\\ncifs-eib-p.nci.nih.gov\Group04\EIB\NCIEIBFlowlabRoot\GlobalUserRoot"
    Public ReadOnly Property IsilonRootPath() As String
        Get
            Return mIsilonRootPath
        End Get
    End Property

    Private mRootPath = Nothing
    Public ReadOnly Property RootPath() As String
        Get
            If mRootPath Is Nothing Then
                mRootPath = System.IO.Path.Combine(IsilonRootPath, "DivaExperiments")
                If Not System.IO.Directory.Exists(mRootPath) Then HelperClasses.Utility.Create_Tree(mRootPath)
            End If
            Return mRootPath
        End Get
    End Property

End Class
