Public Class FcsFileInfoView

    Private mForm As frmFcsFileInfo
    Public ReadOnly Property Form() As frmFcsFileInfo
        Get
            Return mForm
        End Get
    End Property

    Public Sub OpenForm()

        Form.ShowDialog()

    End Sub

    Public Sub New()

        mForm = New frmFcsFileInfo(Me)

    End Sub

    Public Event LoadEvent()
    Public Sub TriggerLoadEvent()

        RaiseEvent LoadEvent()

    End Sub

    Public Event SelectLocalRun()
    Public Sub TriggerSelectLocalRun()

        RaiseEvent SelectLocalRun()

    End Sub

    Public Event SelectLocalFile()
    Public Sub TriggerSelectLocalFile()

        RaiseEvent SelectLocalFile()

    End Sub

    Public Event DisplayFileEvent()
    Public Sub TriggerDisplayFileEvent()

        RaiseEvent DisplayFileEvent()

    End Sub

    Public Event ChangeUserServerEvent()
    Friend Sub TriggerChangeUserServerEvent()

        RaiseEvent ChangeUserServerEvent()

    End Sub

    Public Event SelectUserEvent()
    Friend Sub TriggerSelectUserEvent()

        RaiseEvent SelectUserEvent()

    End Sub

    Public Event SelectServerRunEvent()
    Friend Sub TriggerSelectServerRunEvent()

        RaiseEvent SelectServerRunEvent()

    End Sub

    Public Event SelectServerFileEvent()
    Friend Sub TriggerSelectServerFileEvent()

        RaiseEvent SelectServerFileEvent()

    End Sub

    Public Event DataPlotRunEvent()
    Friend Sub TriggerDataPlotRunEvent()

        RaiseEvent DataPlotRunEvent()

    End Sub

    Private mPrefix As String = ""
    Public Property Prefix() As String
        Get
            Return mPrefix
        End Get
        Set(ByVal value As String)
            mPrefix = value
        End Set
    End Property

    Private mVersion As String
    Public Property Version() As String
        Get
            Return mVersion
        End Get
        Set(ByVal value As String)
            mVersion = value
        End Set
    End Property

    Private mPointerList As List(Of Integer)
    Public Property PointerList() As List(Of Integer)
        Get
            Return mPointerList
        End Get
        Set(ByVal value As List(Of Integer))
            mPointerList = value
        End Set
    End Property

    Private mValidFCSFlag As Boolean
    Public Property ValidFCSFlag() As Boolean
        Get
            Return mValidFCSFlag
        End Get
        Set(ByVal value As Boolean)
            mValidFCSFlag = value
        End Set
    End Property

    Private mStatusMessage As String
    Public Property StatusMessage() As String
        Get
            Return mStatusMessage
        End Get
        Set(ByVal value As String)
            mStatusMessage = value
        End Set
    End Property

    Public Property LocalRunPathList As List(Of String)
    Public Property CurrentLocalRxxxxx As Object
    Public Property CurrentLocalFile As Object
    Public Property LocalFileSpecList As List(Of String)
    Public Property CurrentServerFile As String

    Private mLocalFlag As Boolean = True
    Public Property LocalFlag() As Boolean
        Get
            Return mLocalFlag
        End Get
        Set(ByVal value As Boolean)
            mLocalFlag = value
        End Set
    End Property

    Private mCurrentFcsSpec As String = "D:\FcsRunsHold\LennikovM\R00127_C_002.fcs"
    Public Property CurrentDisplayFcsSpec() As String
        Get
            Return mCurrentFcsSpec
        End Get
        Set(ByVal value As String)
            mCurrentFcsSpec = value
        End Set
    End Property


    Public Property UniqueServers As List(Of String)
    Public Property UserList As List(Of String)

    Private mUniqueServer As String = ""
    Public Property UniqueServer() As String
        Get
            Return mUniqueServer
        End Get
        Set(ByVal value As String)
            mUniqueServer = value
        End Set
    End Property

    Private mCurrentUser As String = ""
    Public Property CurrentUser() As String
        Get
            Return mCurrentUser
        End Get
        Set(ByVal value As String)
            mCurrentUser = value
        End Set
    End Property

    Public Property CurrentServerRun As Object
    Public Property ServerPathList As List(Of String)
    Public Property ServerRunList As List(Of String)
    Public Property CurrentServerRunIndex As Integer
    Public Property LocalFileNameList As List(Of String)
    Public Property CurrentLocalRunIndex As Integer
    Public Property CurrentLocalRunPath As String
    Public Property CurrentLocalFileIndex As Integer
    Public Property CurrentServerFileIndex As Integer
    Public Property ServerFileSpecList As List(Of String)
    Public Property ServerFileNameList As List(Of String)
    Public Property LocalRxxxxxList As List(Of String)

    Private mUpdatingUniqueServerListFlag As Boolean = False
    Public Property UpdatingUniqueServerListFlag() As Boolean
        Get
            Return mUpdatingUniqueServerListFlag
        End Get
        Set(ByVal value As Boolean)
            mUpdatingUniqueServerListFlag = value
        End Set
    End Property

    Private mBeginData As Integer
    Public Property BeginData() As Integer
        Get
            Return mBeginData
        End Get
        Set(ByVal value As Integer)
            mBeginData = value
        End Set
    End Property

    Private mEndData As Integer
    Public Property EndData() As Integer
        Get
            Return mEndData
        End Get
        Set(ByVal value As Integer)
            mEndData = value
        End Set
    End Property

    Private mHeader As Hashtable
    Public Property Header() As Hashtable
        Get
            Return mHeader
        End Get
        Set(ByVal value As Hashtable)
            mHeader = value
        End Set
    End Property

    Public Property ByteStringArray As List(Of String)
    Public Property DataArray As List(Of Single)

End Class
