Public Class FullScanRestoreView

    Private mForm As frmFullScanRestore
    Public Property Form() As frmFullScanRestore
        Get
            Return mForm
        End Get
        Set(ByVal value As frmFullScanRestore)
            mForm = value
        End Set
    End Property

    Public Sub New()

        mForm = New frmFullScanRestore(Me)

    End Sub

    Sub OpenForm()

        Form.ShowDialog()

    End Sub

    Public Event RestoreEvent()
    Public Sub TriggerRestoreEvent()

        RaiseEvent RestoreEvent()

    End Sub

    Public Event MachineEvent()
    Public Sub TriggerMachineEvent()

        RaiseEvent MachineEvent()

    End Sub

    Public Event UserEvent()
    Public Sub TriggerUserEvent()

        RaiseEvent UserEvent()

    End Sub

    Public Event YYYYMMDDEvent()
    Public Sub TriggerYYYYMMDDEvent()

        RaiseEvent YYYYMMDDEvent()

    End Sub

    Public Event YearEvent()
    Public Sub TriggerYearEvent()

        RaiseEvent YearEvent()

    End Sub

    Public Event LoadEvent()
    Public Sub TriggerLoadEvent()

        RaiseEvent LoadEvent()

    End Sub

    Private mRestorePath As String
    Public Property RestorePath() As String
        Get
            Return mRestorePath
        End Get
        Set(ByVal value As String)
            mRestorePath = value
        End Set
    End Property

    Private mCurrentResultsIndex As Integer
    Public Property CurrentResultsIndex() As Integer
        Get
            Return mCurrentResultsIndex
        End Get
        Set(ByVal value As Integer)
            mCurrentResultsIndex = value
        End Set
    End Property

    Private mUsers As ArrayList
    Public Property Users() As ArrayList
        Get
            Return mUsers
        End Get
        Set(ByVal value As ArrayList)
            mUsers = value
        End Set
    End Property

    Private mCurrentRunList As ArrayList
    Public Property CurrentRunList() As ArrayList
        Get
            Return mCurrentRunList
        End Get
        Set(ByVal value As ArrayList)
            mCurrentRunList = value
        End Set
    End Property

    Private mCurrentYYYYMMDDList As ArrayList
    Public Property CurrentYYYYMMDDList() As ArrayList
        Get
            Return mCurrentYYYYMMDDList
        End Get
        Set(ByVal value As ArrayList)
            mCurrentYYYYMMDDList = value
        End Set
    End Property

    Private mAllMachines As ArrayList
    Public Property AllMachines() As ArrayList
        Get
            Return mAllMachines
        End Get
        Set(ByVal value As ArrayList)
            mAllMachines = value
        End Set
    End Property

    Private mAllYears As ArrayList
    Public Property AllYears() As ArrayList
        Get
            Return mAllYears
        End Get
        Set(ByVal value As ArrayList)
            mAllYears = value
        End Set
    End Property

    Private mCurrentFilterYYYYMMDD As String
    Public Property CurrentFilterYYYYMMDD() As String
        Get
            Return mCurrentFilterYYYYMMDD
        End Get
        Set(ByVal value As String)
            mCurrentFilterYYYYMMDD = value
        End Set
    End Property

    Private mCurrentFilterMachine As String
    Public Property CurrentFilterMachine() As String
        Get
            Return mCurrentFilterMachine
        End Get
        Set(ByVal value As String)
            mCurrentFilterMachine = value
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

    Private mCurrentIndex As Integer
    Public Property CurrentIndex() As Integer
        Get
            Return mCurrentIndex
        End Get
        Set(ByVal value As Integer)
            mCurrentIndex = value
        End Set
    End Property

    Private mDivaInfoHash As Hashtable
    Public Property DivaInfoHash() As Hashtable
        Get
            Return mDivaInfoHash
        End Get
        Set(ByVal value As Hashtable)
            mDivaInfoHash = value
        End Set
    End Property

    Private mRestoreReady As Boolean
    Public Property RestoreReady() As Boolean
        Get
            Return mRestoreReady
        End Get
        Set(ByVal value As Boolean)
            mRestoreReady = value
        End Set
    End Property

    Private mCurrentFilterUser As String
    Public Property CurrentFilterUser() As String
        Get
            Return mCurrentFilterUser
        End Get
        Set(ByVal value As String)
            mCurrentFilterUser = value
        End Set
    End Property


    Private mFilterYear As String
    Public Property CurrentFilterYear() As String
        Get
            Return mFilterYear
        End Get
        Set(ByVal value As String)
            mFilterYear = value
        End Set
    End Property

End Class
