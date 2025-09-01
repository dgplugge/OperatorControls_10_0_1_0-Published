Public Class LocateView

    Private mForm As frmLocate
    Public Property Form() As frmLocate
        Get
            Return mForm
        End Get
        Set(ByVal value As frmLocate)
            mForm = value
        End Set
    End Property

    Public Sub New()

        mForm = New frmLocate(Me)

    End Sub

    Private mArrayFilter = Nothing
    Public Property ArrayFilter() As ArrayFilterClass
        Get
            If mArrayFilter Is Nothing Then mArrayFilter = New ArrayFilterClass
            Return mArrayFilter
        End Get
        Set(ByVal value As ArrayFilterClass)
            mArrayFilter = value
        End Set
    End Property

    Private mCurrentIndex As Integer = -1
    Public Property CurrentIndex() As Integer
        Get
            Return mCurrentIndex
        End Get
        Set(ByVal value As Integer)
            mCurrentIndex = value
        End Set
    End Property

    Private mCurrentUniqueRuns As ArrayList
    Public Property CurrentUniqueRuns() As ArrayList
        Get
            Return mCurrentUniqueRuns
        End Get
        Set(ByVal value As ArrayList)
            mCurrentUniqueRuns = value
        End Set
    End Property

    Private mCurrentRuns As ArrayList
    Public Property CurrentRuns() As ArrayList
        Get
            Return mCurrentRuns
        End Get
        Set(ByVal value As ArrayList)
            mCurrentRuns = value
        End Set
    End Property

    Private mDisplayIndex As ArrayList
    Public Property DisplayIndex() As ArrayList
        Get
            Return mDisplayIndex
        End Get
        Set(ByVal value As ArrayList)
            mDisplayIndex = value
        End Set
    End Property

    Private mFullScanFilteredTog As ArrayList
    Public Property FullScanFilteredTog() As ArrayList
        Get
            Return mFullScanFilteredTog
        End Get
        Set(ByVal value As ArrayList)
            mFullScanFilteredTog = value
        End Set
    End Property

    Private mCurrentDates As ArrayList
    Public Property CurrentDates() As ArrayList
        Get
            Return mCurrentDates
        End Get
        Set(ByVal value As ArrayList)
            mCurrentDates = value
        End Set
    End Property

    Private mIgnoreFlag As Boolean
    Public Property IgnoreFlag() As Boolean
        Get
            Return mIgnoreFlag
        End Get
        Set(ByVal value As Boolean)
            mIgnoreFlag = value
        End Set
    End Property

    Private mCurrentUsers As ArrayList
    Public Property CurrentUsers() As ArrayList
        Get
            Return mCurrentUsers
        End Get
        Set(ByVal value As ArrayList)
            mCurrentUsers = value
        End Set
    End Property

    Private mCurrentUniqueDates As ArrayList
    Public Property CurrentUniqueDates() As ArrayList
        Get
            Return mCurrentUniqueDates
        End Get
        Set(ByVal value As ArrayList)
            mCurrentUniqueDates = value
        End Set
    End Property

    Private mBusyFlag As Boolean
    Public Property BusyFlag() As Boolean
        Get
            Return mBusyFlag
        End Get
        Set(ByVal value As Boolean)
            mBusyFlag = value
        End Set
    End Property

    Private mRunFilterText As String
    Public Property RunFilterText() As String
        Get
            Return mRunFilterText
        End Get
        Set(ByVal value As String)
            mRunFilterText = value
        End Set
    End Property

    Private mUserFilterText As String
    Public Property UserFilterText() As String
        Get
            Return mUserFilterText
        End Get
        Set(ByVal value As String)
            mUserFilterText = value
        End Set
    End Property

    Private mDateFilterText As String
    Public Property DateFilterText() As String
        Get
            Return mDateFilterText
        End Get
        Set(ByVal value As String)
            mDateFilterText = value
        End Set
    End Property

    Private mMachineFilterText As String
    Public Property MachineFilterText() As String
        Get
            Return mMachineFilterText
        End Get
        Set(ByVal value As String)
            mMachineFilterText = value
        End Set
    End Property

    Private mFileCount As Integer
    Public Property FileCount() As Integer
        Get
            Return mFilecount
        End Get
        Set(ByVal value As Integer)
            mFilecount = value
        End Set
    End Property

    Private mRestoreTargetRoot As String
    Public Property RestoreTargetRoot() As String
        Get
            Return mRestoreTargetRoot
        End Get
        Set(ByVal value As String)
            mRestoreTargetRoot = value
        End Set
    End Property

    Sub OpenForm()

        Form.ShowDialog()

    End Sub

    Public Event LoadEvent()
    Public Sub TriggerLoadEvent()

        RaiseEvent LoadEvent()

    End Sub

    Public Event ConfigEvent()
    Public Sub TriggerConfigEvent()

        RaiseEvent ConfigEvent()

    End Sub

    Public Event RunFilterEvent()
    Public Sub TriggerRunFilterEvent()

        RaiseEvent RunFilterEvent()

    End Sub

    Public Event UserFilterEvent()
    Public Sub TriggerUserFilterEvent()

        RaiseEvent UserFilterEvent()

    End Sub

    Public Event DateFilterEvent()
    Public Sub TriggerDateFilterEvent()

        RaiseEvent DateFilterEvent()

    End Sub

    Public Event MachineFilterEvent()
    Public Sub TriggerMachineFilterEvent()

        RaiseEvent MachineFilterEvent()

    End Sub

    Public Event ExploreEvent()
    Public Sub TriggerExploreEvent()

        RaiseEvent ExploreEvent()

    End Sub

    Public Event RestoreEvent()
    Public Sub TriggerRestoreEvent()

        RaiseEvent RestoreEvent()

    End Sub

    Public Event RootChangeEvent()
    Public Sub TriggerRootChangeEvent()

        RaiseEvent RootChangeEvent()

    End Sub

End Class
