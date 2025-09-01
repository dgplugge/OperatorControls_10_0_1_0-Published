Public Class RunProtocolView

    Private mForm = Nothing
    Public ReadOnly Property Form() As frmRunProtocol
        Get
            If mForm Is Nothing Then mForm = New frmRunProtocol
            Return mForm
        End Get
    End Property

    Public Sub New()

        mForm = New frmRunProtocol(Me)

    End Sub

    Public Sub OpenForm()

        If Form.IsDisposed Then mForm = New frmRunProtocol(Me)
        Form.ShowDialog()

    End Sub

    Public Event LoadEvent()
    Public Sub TriggerLoadEvent()

        RaiseEvent LoadEvent()

    End Sub

    Private mCurrentUser As String
    Public Property CurrentUser() As String
        Get
            Return mCurrentUser
        End Get
        Set(ByVal value As String)
            mCurrentUser = value
        End Set
    End Property

    Private mCacheDataExists As Boolean
    Public Property CacheDataExists() As Boolean
        Get
            Return mCacheDataExists
        End Get
        Set(ByVal value As Boolean)
            mCacheDataExists = value
        End Set
    End Property

    Private mCacheDataPath As String
    Public Property CacheDataPath() As String
        Get
            Return mCacheDataPath
        End Get
        Set(ByVal value As String)
            mCacheDataPath = value
        End Set
    End Property

    Private mFlowLabMembershipList As ArrayList
    Public Property FlowLabMembershipList() As ArrayList
        Get
            Return mFlowLabMembershipList
        End Get
        Set(ByVal value As ArrayList)
            mFlowLabMembershipList = value
        End Set
    End Property

    Private mFormFCSProtocol As UploadModels.FCSTable
    Public Property FormFCSProtocol() As UploadModels.FCSTable
        Get
            Return mFormFCSProtocol
        End Get
        Set(ByVal value As UploadModels.FCSTable)
            mFormFCSProtocol = value
        End Set
    End Property

    ' dgp rev 6/9/09 Public Input/Output Section
    Private mFormFCSRun As UploadModels.FCSRun
    Public Property FormFCSRun() As UploadModels.FCSRun
        Get
            Return mFormFCSRun
        End Get
        Set(ByVal value As UploadModels.FCSRun)
            mFormFCSRun = value
        End Set
    End Property

    Private mMatchLabel As String
    Public Property MatchLabel() As String
        Get
            Return mMatchLabel
        End Get
        Set(ByVal value As String)
            mMatchLabel = value
        End Set
    End Property

    Private mProtocolCount As String
    Public Property ProtocolCount() As String
        Get
            Return mProtocolCount
        End Get
        Set(ByVal value As String)
            mProtocolCount = value
        End Set
    End Property

    Property Valid_Run As Boolean

    Private mMergeFlag As Boolean
    Public Property MergeFlag() As Boolean
        Get
            Return mMergeFlag
        End Get
        Set(ByVal value As Boolean)
            mMergeFlag = value
        End Set
    End Property

    Public Event EditProtocolEvent()
    Public Sub TriggerEditProtocolEvent()

        RaiseEvent EditProtocolEvent()

    End Sub

    Public Event SelectUserEvent()
    Public Sub TriggerSelectUserEvent()

        RaiseEvent SelectUserEvent()

    End Sub

    Public Event SelectProtocolEvent()
    Public Sub TriggerSelectProtocolEvent()

        RaiseEvent SelectProtocolEvent()

    End Sub

    Private mSelectedProtocol As String
    Public Property SelectedProtocol() As String
        Get
            Return mSelectedProtocol
        End Get
        Set(ByVal value As String)
            mSelectedProtocol = value
        End Set
    End Property

    Private mSelectedProtocolIndex As Integer
    Public Property SelectedProtocolIndex() As Integer
        Get
            Return mSelectedProtocolIndex
        End Get
        Set(ByVal value As Integer)
            mSelectedProtocolIndex = value
        End Set
    End Property

    '   Private mCurProtocol As String
    '   Public Property CurProtocol() As String
    '       Get
    '           Return mCurProtocol
    '       End Get
    '       Set(ByVal value As String)
    '           mCurProtocol = value
    '       End Set
    '   End Property

    Private mProtocolFlag As Boolean
    Public Property ProtocolFlag() As Boolean
        Get
            Return mProtocolFlag
        End Get
        Set(ByVal value As Boolean)
            mProtocolFlag = value
        End Set
    End Property

    Private mProtocolNameList As ArrayList
    Public Property ProtocolNameList() As ArrayList
        Get
            Return mProtocolNameList
        End Get
        Set(ByVal value As ArrayList)
            mProtocolNameList = value
        End Set
    End Property

    Private mProtocolFileList As ArrayList
    Public Property ProtocolFileList() As ArrayList
        Get
            Return mProtocolFileList
        End Get
        Set(value As ArrayList)
            mProtocolFileList = value
        End Set
    End Property

    ' dgp rev 6/9/09 local variable section
    Private mCurFilename As String
    Public Property CurFilename() As String
        Get
            Return mCurFilename
        End Get
        Set(ByVal value As String)
            mCurFilename = value
        End Set
    End Property

    Private menv_date As String = DateTime.Now.ToString("yyMMdd")
    Public Property CurrentDate() As String
        Get
            Return menv_date
        End Get
        Set(ByVal value As String)
            menv_date = value
        End Set
    End Property

    Private mTablesFlag As Boolean
    Public Property TablesFlag() As Boolean
        Get
            Return mTablesFlag
        End Get
        Set(ByVal value As Boolean)
            mTablesFlag = value
        End Set
    End Property

End Class
