Public Class CodeAnalysisView

    Private mForm As frmCodeAnalysis
    Public Property Form() As frmCodeAnalysis
        Get
            Return mForm
        End Get
        Set(ByVal value As frmCodeAnalysis)
            mForm = value
        End Set
    End Property

    Public Sub New()

        mForm = New frmCodeAnalysis(Me)

    End Sub

    Public Sub OpenForm()

        Form.ShowDialog()

    End Sub

    Private mSolutionRoot As String
    Public Property SolutionRoot() As String
        Get
            Return mSolutionRoot
        End Get
        Set(ByVal value As String)
            mSolutionRoot = value
        End Set
    End Property


    Public Event LoadEvent()
    Public Sub TriggerLoadEvent()

        RaiseEvent LoadEvent()

    End Sub

    Public Event SolutionScanEvent()
    Friend Sub TriggerSolutionScanEvent()

        RaiseEvent SolutionScanEvent()

    End Sub

    Public Event ScanProjectsEvent()
    Friend Sub TriggerScanProjectsEvent()

        RaiseEvent ScanProjectsEvent()

    End Sub

    Public Event SelectSolutionEvent()
    Friend Sub TriggerSelectSolutionEvent()

        RaiseEvent SelectSolutionEvent()

    End Sub

    Public Event SelectProjectEvent()
    Friend Sub TriggerSelectProjectEvent()

        RaiseEvent SelectProjectEvent()

    End Sub

    Public Event AbortScanEvent()
    Friend Sub TriggerAbortScanEvent()

        RaiseEvent AbortScanEvent()

    End Sub

    Public Event SearchSourceEvent()
    Friend Sub TriggerSearchSourceEvent()

        RaiseEvent SearchSourceEvent()

    End Sub

    Public Event SaveSolutionsEvent()
    Friend Sub TriggerSaveSolutionsEvent()

        RaiseEvent SaveSolutionsEvent()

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

    Public Property CurrentSolutionIndex As Integer = 0
    Public Property SolutionsList As List(Of String)
    Public Property ProjectList As List(Of String)
    Public Property CurrentProjectIndex As Integer

    Private mCurrentSolutionSpec As String
    Public Property CurrentSolutionSpec() As String
        Get
            Return mCurrentSolutionSpec
        End Get
        Set(ByVal value As String)
            mCurrentSolutionSpec = value
        End Set
    End Property

    Private mCurrentProjectSpec As String
    Public Property CurrentProjectSpec() As String
        Get
            Return mCurrentProjectSpec
        End Get
        Set(ByVal value As String)
            mCurrentProjectSpec = value
        End Set
    End Property

    Public Property SourceSpecList As List(Of String)
End Class
