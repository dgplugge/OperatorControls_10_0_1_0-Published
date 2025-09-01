<System.Serializable()>
Public Class RemovableConfigInfo
    Public Sub New()
    End Sub

    Public Sub New(ident As String, sn As String, label As String, root As String)

        mIdent = ident
        mSerialNumber = sn
        mMediaLabel = label.Trim
        mRootPath = root.Trim
        mConfigFileSpec = System.IO.Path.Combine(mRootPath, MediaConfigName)

    End Sub

    Private mMediaConfigName As String = "MediaConfig.xml"
    Public Property MediaConfigName() As String
        Get
            Return mMediaConfigName
        End Get
        Set(value As String)
            mMediaConfigName = value
        End Set
    End Property

    Private mSerialNumber As String
    Public Property SerialNumber() As String
        Get
            Return mSerialNumber
        End Get
        Set(value As String)
            mSerialNumber = value
        End Set
    End Property

    Private mIdent As String
    Public Property Ident() As String
        Get
            Return mIdent
        End Get
        Set(value As String)
            mIdent = value
        End Set
    End Property

    Private mRootPath As String
    Public Property RootPath() As String
        Get
            Return mRootPath
        End Get
        Set(value As String)
            mRootPath = value
        End Set
    End Property

    Private mMediaLabel As String
    Public Property MediaLabel() As String
        Get
            Return mMediaLabel
        End Get
        Set(value As String)
            mMediaLabel = value
        End Set
    End Property

    Private mConfigFileSpec As String
    Public Property ConfigFileSpec() As String
        Get
            Return mConfigFileSpec
        End Get
        Set(value As String)
            mConfigFileSpec = value
        End Set
    End Property

    Private mMachineName As String = Environment.MachineName
    Public Property MachineName() As String
        Get
            Return mMachineName
        End Get
        Set(ByVal value As String)
            mMachineName = value
        End Set
    End Property



End Class

