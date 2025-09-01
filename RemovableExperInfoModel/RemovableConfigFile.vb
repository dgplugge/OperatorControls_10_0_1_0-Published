Public Class RemovableConfigFile

    Private mMediaConfigFile As String
    Public ReadOnly Property MediaConfigFile() As String
        Get
            Return mMediaConfigFile
        End Get
    End Property

    Private mIdent As String
    Public ReadOnly Property Ident() As String
        Get
            Return mIdent
        End Get
    End Property

    Private mRootPath As String
    Public ReadOnly Property RootPath() As String
        Get
            Return mRootPath
        End Get
    End Property

    Private mMediaLabel As String
    Public ReadOnly Property MediaLabel() As String
        Get
            Return mMediaLabel
        End Get
    End Property

    Private mConfigFileSpec As String
    Public ReadOnly Property ConfigFileSpec() As String
        Get
            Return mConfigFileSpec
        End Get
    End Property
    Public Sub New(file As String)

        mMediaConfigFile = file
        ConfigStore = New RemovableConfigStore(file)
        ConfigStore.Deserialize()

    End Sub

    Private mConfigStore As RemovableConfigStore
    Public Property ConfigStore() As RemovableConfigStore
        Get
            Return mConfigStore
        End Get
        Set(ByVal value As RemovableConfigStore)
            mConfigStore = value
        End Set
    End Property

    Public Sub Save()

        ConfigStore = New RemovableConfigStore(MediaConfigFile)
        ConfigStore.Serializing()

    End Sub

    Public Sub New(ident As String, label As String, root As String)

        mConfigFileSpec = System.IO.Path.Combine(root, "MediaConfig.xml")
        mIdent = ident
        mMediaLabel = label
        mRootPath = root

    End Sub


End Class
