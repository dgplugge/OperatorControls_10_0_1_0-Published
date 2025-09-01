Public Class FlowLabUsersSpec

    Private Shared mLogPath = Nothing
    Public Shared ReadOnly Property LogPath As String
        Get
            If mLogPath Is Nothing Then
                mLogPath = System.Environment.GetEnvironmentVariable("APPDATA")
                mLogPath = System.IO.Path.Combine(mLogPath, "Flow Control")
            End If
            Return mLogPath
        End Get
    End Property

    Private Shared mXMLStaticFilePath = Nothing
    Public Shared ReadOnly Property XMLStaticFilePath() As String
        Get
            If mXMLStaticFilePath Is Nothing Then
                mXMLStaticFilePath = System.IO.Path.Combine(LogPath, "FlowUsers")
                HelperClasses.Utility.Create_Tree(mXMLStaticFilePath)
            End If
            Return mXMLStaticFilePath
        End Get
    End Property

    Private Shared mXMLStaticFileName = Nothing
    Public Shared ReadOnly Property XMLStaticFileName() As String
        Get
            If mXMLStaticFileName Is Nothing Then mXMLStaticFileName = "FlowLabUsers.Xml"
            Return mXMLStaticFileName
        End Get
    End Property

    Private Shared mXMLStaticFileSpec = Nothing
    Public Shared ReadOnly Property XMLStaticFileSpec() As String
        Get
            If mXMLStaticFileSpec Is Nothing Then mXMLStaticFileSpec = System.IO.Path.Combine(XMLStaticFilePath, XMLStaticFileName)
            Return mXMLStaticFileSpec
        End Get
    End Property

End Class
