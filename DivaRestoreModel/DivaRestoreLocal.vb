Public Class DivaRestoreLocal

    Private mServerSourcePath As String
    Public ReadOnly Property ServerSourcePath() As String
        Get
            Return mServerSourcePath
        End Get
    End Property

    Public Sub New(path As String)

        mServerSourcePath = path

    End Sub

    Private mXmlSettings = Nothing
    Public ReadOnly Property xmlSettings() As HelperClasses.Dynamic
        Get
            If mXmlSettings Is Nothing Then mXmlSettings = New HelperClasses.Dynamic("DivaRestore")
            Return mXmlSettings
        End Get
    End Property

    Private Sub GetLocalRoot()

        If (xmlSettings.Exists("DivaExper")) Then
            mLocalRoot = xmlSettings.GetSetting("DivaExper")
        Else
            mLocalRoot = "C:\DivaExper"
            xmlSettings.PutSetting("DivaExper", mLocalRoot)
            HelperClasses.Utility.Create_Tree(mLocalRoot)
        End If

    End Sub

    Private mLocalRoot = Nothing
    Public Property LocalRoot() As String
        Get
            If mLocalRoot Is Nothing Then GetLocalRoot()
            Return mLocalRoot
        End Get
        Set(value As String)
            mLocalRoot = value
            xmlSettings.PutSetting("DivaExper", mLocalRoot)
            HelperClasses.Utility.Create_Tree(mLocalRoot)
        End Set
    End Property



End Class
