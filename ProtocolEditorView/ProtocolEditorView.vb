Public Class ProtocolEditorView

    Private mForm As frmProtocolEditor
    Public Property Form() As frmProtocolEditor
        Get
            Return mForm
        End Get
        Set(ByVal value As frmProtocolEditor)
            mForm = value
        End Set
    End Property

    Public Sub OpenForm()

        Form.ShowDialog()

    End Sub

    Public Sub New()

        mForm = New frmProtocolEditor(Me)

    End Sub

    Private mProtocolName As String
    Public Property ProtocolName() As String
        Get
            Return mProtocolName
        End Get
        Set(ByVal value As String)
            mProtocolName = value
        End Set
    End Property

    Property ParCnt As Integer

    Property Tubes As Integer

    Private mHeadings As ArrayList
    Public Property Headings() As ArrayList
        Get
            Return mHeadings
        End Get
        Set(ByVal value As ArrayList)
            mHeadings = value
        End Set
    End Property

    Private mStartCol As Integer
    Public Property StartCol() As Integer
        Get
            Return mStartCol
        End Get
        Set(ByVal value As Integer)
            mStartCol = value
        End Set
    End Property

    Private mStartRow As Integer
    Public Property StartRow() As Integer
        Get
            Return mStartRow
        End Get
        Set(ByVal value As Integer)
            mStartRow = value
        End Set
    End Property


    Public Event LoadEvent()
    Public Sub TriggerLoadEvent()

        RaiseEvent LoadEvent()

    End Sub

    Public Event ResetTitleEvent()
    Public Sub TriggerResetTitleEvent()

        RaiseEvent ResetTitleEvent()

    End Sub

    Public Event ImportProtocolEvent()
    Public Sub TriggerImportProtocolEvent()

        RaiseEvent ImportProtocolEvent()

    End Sub

    Public Event LoadProtocolEvent()
    Public Sub TriggerLoadProtocolEvent()

        RaiseEvent LoadProtocolEvent()

    End Sub

    Private mViewDataTable As DataTable
    Public Property ViewDataTable() As DataTable
        Get
            Return mViewDataTable
        End Get
        Set(ByVal value As DataTable)
            mViewDataTable = value
        End Set
    End Property

    Private mFullProtocolSpec As String
    Public Property FullProtocolSpec() As String
        Get
            Return mFullProtocolSpec
        End Get
        Set(ByVal value As String)
            mFullProtocolSpec = value
        End Set
    End Property

    Public Event SaveProtocolEvent()
    Public Sub TriggerSaveEvent()

        RaiseEvent SaveProtocolEvent()

    End Sub

    Public Event RestoreEvent()
    Public Sub TriggerRestoreEvent()

        RaiseEvent RestoreEvent()

    End Sub

    Private mFlowLabUsers As List(Of String)
    Public Property FlowLabUsers() As List(Of String)
        Get
            Return mFlowLabUsers
        End Get
        Set(ByVal value As List(Of String))
            mFlowLabUsers = value
        End Set
    End Property

    Private mCurrentUser As String = Environment.UserName
    Public Property CurrentUser() As String
        Get
            Return mCurrentUser
        End Get
        Set(ByVal value As String)
            mCurrentUser = value
        End Set
    End Property

    Public Event UserSelectEvent()
    Public Sub TriggerUserSelectEvent()

        RaiseEvent UserSelectEvent()

    End Sub

    Private mUserRunList As ArrayList
    Public Property UserRunList() As ArrayList
        Get
            Return mUserRunList
        End Get
        Set(ByVal value As ArrayList)
            mUserRunList = value
        End Set
    End Property

    Private mProtocolList As ArrayList
    Public Property ProtocolList() As ArrayList
        Get
            Return mProtocolList
        End Get
        Set(ByVal value As ArrayList)
            mProtocolList = value
        End Set
    End Property

    Public Sub TriggerSaveProtocolEvent()

        RaiseEvent SaveProtocolEvent()

    End Sub

    Private mValidProtocol As Boolean = True
    Public Property ValidProtocol() As Boolean
        Get
            Return mValidProtocol
        End Get
        Set(ByVal value As Boolean)
            mValidProtocol = value
        End Set
    End Property

    Private mSelectedRun As String
    Public Property SelectedRun() As String
        Get
            Return mSelectedRun
        End Get
        Set(ByVal value As String)
            mSelectedRun = value
        End Set
    End Property

    Private mValidProtocolFlag As Boolean
    Public Property ValidProtocolFlag() As Boolean
        Get
            Return mValidProtocolFlag
        End Get
        Set(ByVal value As Boolean)
            mValidProtocolFlag = value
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

    Private mUserActualServerList As List(Of String)
    Public Property UserActualServerList() As List(Of String)
        Get
            Return mUserActualServerList
        End Get
        Set(ByVal value As List(Of String))
            mUserActualServerList = value
        End Set
    End Property

    Public Property UserInfoList As Object
    Public Event PrintProtocolEvent()
    Sub TriggerPrintProtocolEvent()

        RaiseEvent PrintProtocolEvent()

    End Sub

    Public Event NewProtocolEvent()
    Public Sub TriggerNewProtocolEvent()

        RaiseEvent NewProtocolEvent()

    End Sub

    Public Event RunSelectionEvent()
    Public Sub TriggerRunSelectionEvent()

        RaiseEvent RunSelectionEvent()

    End Sub

    Public Event ExtractProtocolEvent()
    Public Sub TriggerExtractProtocolEvent()

        RaiseEvent ExtractProtocolEvent()

    End Sub

    Public Event EditProtocolEvent()
    Public Sub TriggerEditProtocolEvent()

        RaiseEvent EditProtocolEvent()

    End Sub

    Public Event DeleteProtocolEvent()
    Public Sub TriggerDeleteProtocolEvent()

        RaiseEvent DeleteProtocolEvent()

    End Sub

End Class
