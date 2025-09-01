Public Class RestoreView

    Private mForm As frmRestore
    Public Property Form() As frmRestore
        Get
            Return mForm
        End Get
        Set(ByVal value As frmRestore)
            mForm = value
        End Set
    End Property

    Public Sub OpenForm()

        Form.ShowDialog()

    End Sub

    Public Sub New()

        mForm = New frmRestore(Me)

    End Sub

    Public Event LoadEvent()
    Public Sub TriggerLoadEvent()

        RaiseEvent LoadEvent()

    End Sub

    Public Event ScanDatabaseEvent()
    Public Sub TriggerScanDatabaseEvent()

        RaiseEvent ScanDatabaseEvent()

    End Sub

    Public Event SelectMachineEvent()
    Public Sub TriggerSelectMachineEvent()

        RaiseEvent SelectMachineEvent()

    End Sub

    Public Event RestoreEvent()
    Public Sub TriggerRestoreEvent()

        RaiseEvent RestoreEvent()

    End Sub

    Public Event ResetEvent()
    Public Sub TriggerResetEvent()

        RaiseEvent ResetEvent()

    End Sub

    Public Event SelectSelectDateEvent()
    Public Sub TriggerSelectDateEvent()

        RaiseEvent SelectSelectDateEvent()
    End Sub

    Public Event SelectRunEvent()
    Public Sub TriggerSelectRunEvent()

        RaiseEvent SelectRunEvent()
    End Sub

    Public Event SelectUserEvent()
    Public Sub TriggerSelectUserEvent()

        RaiseEvent SelectUserEvent()
    End Sub

    Private mRestoreMachine As String
    Public Property RestoreMachine() As String
        Get
            Return mRestoreMachine
        End Get
        Set(ByVal value As String)
            mRestoreMachine = value
        End Set
    End Property

    Private mRestoreCount As Integer
    Public Property RestoreCount() As Integer
        Get
            Return mRestoreCount
        End Get
        Set(ByVal value As Integer)
            mRestoreCount = value
        End Set
    End Property

    Private mCurrentMachine As String
    Public Property CurrentMachine() As String
        Get
            Return mCurrentMachine
        End Get
        Set(ByVal value As String)
            mCurrentMachine = value
        End Set
    End Property

    Private mCurrentRun As String
    Public Property CurrentRun() As String
        Get
            Return mCurrentRun
        End Get
        Set(ByVal value As String)
            mCurrentRun = value
        End Set
    End Property

    Private mCurrentUser As String
    Public Property CurrentUser() As String
        Get
            Return mCurrentUser
        End Get
        Set(ByVal value As String)
            mCurrentUser = value
        End Set
    End Property

    Private mCurrentDate As String
    Public Property CurrentDate() As String
        Get
            Return mCurrentDate
        End Get
        Set(ByVal value As String)
            mCurrentDate = value
        End Set
    End Property

    Private mEachRunList As ArrayList
    Public Property EachRunList() As ArrayList
        Get
            Return mEachRunList
        End Get
        Set(ByVal value As ArrayList)
            mEachRunList = value
        End Set
    End Property

    Private mUniqueDateList As ArrayList
    Public Property UniqueDateList() As ArrayList
        Get
            Return mUniqueDateList
        End Get
        Set(ByVal value As ArrayList)
            mUniqueDateList = value
        End Set
    End Property

    Private mEachDateList As ArrayList
    Public Property EachDateList() As ArrayList
        Get
            Return mEachDateList
        End Get
        Set(ByVal value As ArrayList)
            mEachDateList = value
        End Set
    End Property

    Private mLocalMachineList As ArrayList
    Public Property LocalMachineList() As ArrayList
        Get
            Return mLocalMachineList
        End Get
        Set(ByVal value As ArrayList)
            mLocalMachineList = value
        End Set
    End Property

    Private mUniqueUserList As ArrayList
    Public Property UniqueUserList() As ArrayList
        Get
            Return mUniqueUserList
        End Get
        Set(ByVal value As ArrayList)
            mUniqueUserList = value
        End Set
    End Property

    Private mElementList As ArrayList
    Public Property ElementList() As ArrayList
        Get
            Return mElementList
        End Get
        Set(ByVal value As ArrayList)
            mElementList = value
        End Set
    End Property

    Private mCurElement As XElement
    Public Property CurElement() As XElement
        Get
            Return mCurElement
        End Get
        Set(ByVal value As XElement)
            mCurElement = value
        End Set
    End Property

    Private mEachUserList As ArrayList
    Public Property EachUserList() As ArrayList
        Get
            Return mEachUserList
        End Get
        Set(ByVal value As ArrayList)
            mEachUserList = value
        End Set
    End Property


End Class
