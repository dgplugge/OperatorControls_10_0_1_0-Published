Public Class SettingsView

    Private mForm As frmSettings
    Public Property Form() As frmSettings
        Get
            Return mForm
        End Get
        Set(ByVal value As frmSettings)
            mForm = value
        End Set
    End Property

    Public Sub OpenForm()

        Form.ShowDialog()

    End Sub

    Public Sub New()

        mForm = New frmSettings(Me)

    End Sub

    Public Event LoadEvent()
    Public Sub TriggerLoadEvent()

        RaiseEvent LoadEvent()

    End Sub

    Private mCurrentPath As String
    Public Property CurrentPath() As String
        Get
            Return mCurrentPath
        End Get
        Set(ByVal value As String)
            mCurrentPath = value
        End Set
    End Property

    Private mCurName As String
    Public Property CurName() As String
        Get
            Return mCurName
        End Get
        Set(ByVal value As String)
            mCurName = value
        End Set
    End Property

    Private mSaveEnabled As Boolean
    Public Property SaveEnabled() As Boolean
        Get
            Return mSaveEnabled
        End Get
        Set(ByVal value As Boolean)
            mSaveEnabled = value
        End Set
    End Property

    Private mSerialNumber As String
    Public Property SerialNumber() As String
        Get
            Return mSerialNumber
        End Get
        Set(ByVal value As String)
            mSerialNumber = value
        End Set
    End Property

    Private mCytName As String
    Public Property CytName() As String
        Get
            Return mCytName
        End Get
        Set(ByVal value As String)
            mCytName = value
        End Set
    End Property

    Private mLogFiles As ArrayList
    Public Property LogFiles() As ArrayList
        Get
            Return mLogFiles
        End Get
        Set(ByVal value As ArrayList)
            mLogFiles = value
        End Set
    End Property

    Private mDivaArchiveLocationList As ArrayList
    Public Property DivaArchiveLocationList() As ArrayList
        Get
            Return mDivaArchiveLocationList
        End Get
        Set(ByVal value As ArrayList)
            mDivaArchiveLocationList = value
        End Set
    End Property

    Private mDivaArchiveLocationFree As ArrayList
    Public Property DivaArchiveLocationFree() As ArrayList
        Get
            Return mDivaArchiveLocationFree
        End Get
        Set(ByVal value As ArrayList)
            mDivaArchiveLocationFree = value
        End Set
    End Property

    Private mShareMinimum As Integer
    Public Property ShareMinimum() As Integer
        Get
            Return mShareMinimum
        End Get
        Set(ByVal value As Integer)
            mShareMinimum = value
        End Set
    End Property

    Private mCurrentDivaArchiveRoot As String
    Public Property CurrentDivaArchiveRoot() As String
        Get
            Return mCurrentDivaArchiveRoot
        End Get
        Set(ByVal value As String)
            mCurrentDivaArchiveRoot = value
        End Set
    End Property

    Public Event SaveOrderEvent()
    Public Sub TriggerSaveOrderEvent()

        RaiseEvent SaveOrderEvent()

    End Sub

    Public Event SaveEvent()
    Public Sub TriggerSaveEvent()

        RaiseEvent SaveEvent()

    End Sub

    Public Event ChangeLocalRootEvent()
    Public Sub TriggerChangeLocalRootEvent()

        RaiseEvent ChangeLocalRootEvent()

    End Sub

    Private mCurrentDivaSourceRoot As String
    Public Property CurrentDivaSourceRoot() As String
        Get
            Return mCurrentDivaSourceRoot
        End Get
        Set(ByVal value As String)
            mCurrentDivaSourceRoot = value
        End Set
    End Property

End Class
