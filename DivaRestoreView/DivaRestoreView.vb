Public Class DivaRestoreView

    Private mForm As frmDivaRestore
    Public Property Form() As frmDivaRestore
        Get
            Return mForm
        End Get
        Set(ByVal value As frmDivaRestore)
            mForm = value
        End Set
    End Property

    Public Sub New()

        mForm = New frmDivaRestore(Me)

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

    Public Event RunEvent()
    Public Sub TriggerRunEvent()

        RaiseEvent RunEvent()

    End Sub

    Private mYearsList As List(Of String)
    Public Property YearsList() As List(Of String)
        Get
            Return mYearsList
        End Get
        Set(ByVal value As List(Of String))
            mYearsList = value
        End Set
    End Property

    Private mCurrentYear As String
    Public Property CurrentYear() As String
        Get
            Return mCurrentYear
        End Get
        Set(ByVal value As String)
            mCurrentYear = value
        End Set
    End Property

    Private mUniqueDates As List(Of String)
    Public Property UniqueDates() As List(Of String)
        Get
            Return mUniqueDates
        End Get
        Set(ByVal value As List(Of String))
            mUniqueDates = value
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

    Private mUniqueDisplayUsers As List(Of String)
    Public Property UniqueDisplayUsers As List(Of String)
        Get
            Return mUniqueDisplayUsers
        End Get
        Set(value As List(Of String))
            mUniqueDisplayUsers = value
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

    Private mUserRunList As List(Of String)
    Public Property UserRunList() As List(Of String)
        Get
            Return mUserRunList
        End Get
        Set(ByVal value As List(Of String))
            mUserRunList = value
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

    Private mDivaInfo As List(Of String)
    Public Property DivaInfo() As List(Of String)
        Get
            Return mDivaInfo
        End Get
        Set(ByVal value As List(Of String))
            mDivaInfo = value
        End Set
    End Property

    Public Event ScanEvent()
    Friend Sub TriggerScanEvent()

        RaiseEvent ScanEvent()

    End Sub

    Private mStatus As String
    Public Property Status() As String
        Get
            Return mStatus
        End Get
        Set(ByVal value As String)
            mStatus = value
        End Set
    End Property

    Public Property CurrentPath As String
End Class
