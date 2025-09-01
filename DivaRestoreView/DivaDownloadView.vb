Public Class DivaDownloadView

    Private mForm As frmDivaDownload
    Public Property Form() As frmDivaDownload
        Get
            Return mForm
        End Get
        Set(ByVal value As frmDivaDownload)
            mForm = value
        End Set
    End Property

    Public Sub New()

        mForm = New frmDivaDownload(Me)

    End Sub

    Sub OpenForm()

        Form.ShowDialog()

    End Sub

    Private mMachineFlag As Boolean
    Public Property MachineFlag() As Boolean
        Get
            Return mMachineFlag
        End Get
        Set(ByVal value As Boolean)
            mMachineFlag = value
        End Set
    End Property

    Private mYearFlag As Boolean
    Public Property YearFlag() As Boolean
        Get
            Return mYearFlag
        End Get
        Set(ByVal value As Boolean)
            mYearFlag = value
        End Set
    End Property

    Private mDateFlag As Boolean
    Public Property DateFlag() As Boolean
        Get
            Return mDateFlag
        End Get
        Set(ByVal value As Boolean)
            mDateFlag = value
        End Set
    End Property

    Private mUserFlag As Boolean
    Public Property UserFlag() As Boolean
        Get
            Return mUserFlag
        End Get
        Set(ByVal value As Boolean)
            mUserFlag = value
        End Set
    End Property

    Private mRunFlag As Boolean
    Public Property RunFlag() As Boolean
        Get
            Return mRunFlag
        End Get
        Set(ByVal value As Boolean)
            mRunFlag = value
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

    Private mSourcePath As String
    Public Property SourcePath() As String
        Get
            Return mSourcePath
        End Get
        Set(ByVal value As String)
            mSourcePath = value
        End Set
    End Property

    Private mOriginalLocation As String
    Public Property OriginalLocation() As String
        Get
            Return mOriginalLocation
        End Get
        Set(ByVal value As String)
            mOriginalLocation = value
        End Set
    End Property

    Private mSuggestedTargetPath As String
    Public Property SuggestedTargetPath() As String
        Get
            Return mSuggestedTargetPath
        End Get
        Set(ByVal value As String)
            mSuggestedTargetPath = value
        End Set
    End Property

    Private mFinalTargetPath As String
    Public Property FinalTargetPath() As String
        Get
            Return mFinalTargetPath
        End Get
        Set(ByVal value As String)
            mFinalTargetPath = value
        End Set
    End Property

    Private mFileCount As Integer
    Public Property FileCount() As Integer
        Get
            Return mFileCount
        End Get
        Set(ByVal value As Integer)
            mFileCount = value
        End Set
    End Property

    Private mCurrentRoot As String
    Public Property CurrentRoot() As String
        Get
            Return mCurrentRoot
        End Get
        Set(ByVal value As String)
            mCurrentRoot = value
        End Set
    End Property

    Public Event ChangeFlagEvent()
    Public Sub TriggerChangeFlagEvent()

        RaiseEvent ChangeFlagEvent()

    End Sub

    Public Event ChangeRootEvent()
    Public Sub TriggerChangeRootEvent()

        RaiseEvent ChangeRootEvent()

    End Sub

    Public Event LoadEvent()
    Public Sub TriggerLoadEvent()

        RaiseEvent LoadEvent()

    End Sub

    Public Event DownloadEvent()
    Public Sub TriggerDownloadEvent()

        RaiseEvent DownloadEvent()

    End Sub

End Class
