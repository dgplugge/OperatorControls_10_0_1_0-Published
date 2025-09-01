Public Class DeleteLocalView

    Private mForm As frmDeleteLocal
    Public Property Form() As frmDeleteLocal
        Get
            Return mForm
        End Get
        Set(ByVal value As frmDeleteLocal)
            mForm = value
        End Set
    End Property

    Public Sub New()

        mForm = New frmDeleteLocal(Me)

    End Sub

    Public Sub OpenForm()

        Form.ShowDialog()

    End Sub

    Public Event LoadEvent()
    Public Sub TriggerLoadEvent()

        RaiseEvent LoadEvent()

    End Sub

    Private mAltDown As Boolean = False
    Public Property AltDown() As Boolean
        Get
            Return mAltDown
        End Get
        Set(value As Boolean)
            mAltDown = value
        End Set
    End Property

    Public Property Status As String
    Public Property ValidateDVDButtonOn As Boolean = False
    Public Property DeleteDVDButtonOn As Boolean = False
    Public Property CurrentPath As String

    Public Event ValidateDVDEvent()
    Friend Sub TriggerValidateDVDEvent()

        RaiseEvent ValidateDVDEvent()

    End Sub

    Public Event ReadMediaEvent()
    Friend Sub TriggerReadMediaEvent()

        RaiseEvent ReadMediaEvent()

    End Sub

    Private mLocalList As List(Of String)
    Public Property LocalPathList() As List(Of String)
        Get
            Return mLocalList
        End Get
        Set(ByVal value As List(Of String))
            mLocalList = value
        End Set
    End Property

    Private mRemovablePathList As List(Of String)
    Public Property RemovablePathList() As List(Of String)
        Get
            Return mRemovablePathList
        End Get
        Set(ByVal value As List(Of String))
            mRemovablePathList = value
        End Set
    End Property

    Private mDeleteLocalPathList As List(Of String) = New List(Of String)
    Public Property DeleteLocalPathList() As List(Of String)
        Get
            Return mDeleteLocalPathList
        End Get
        Set(ByVal value As List(Of String))
            mDeleteLocalPathList = value
        End Set
    End Property

    Private mRemovableMatchDisplayIndexList As List(Of Integer) = New List(Of Integer)
    Public Property RemovableMatchDisplayIndexList() As List(Of Integer)
        Get
            Return mRemovableMatchDisplayIndexList
        End Get
        Set(ByVal value As List(Of Integer))
            mRemovableMatchDisplayIndexList = value
        End Set
    End Property

    Private mRemovableMatchIndexList As List(Of Integer) = New List(Of Integer)
    Public Property RemovableMatchIndexList() As List(Of Integer)
        Get
            Return mRemovableMatchIndexList
        End Get
        Set(ByVal value As List(Of Integer))
            mRemovableMatchIndexList = value
        End Set
    End Property

    Private mLocalDisplayMatchList As List(Of Integer) = New List(Of Integer)
    Public Property LocalDisplayMatchIndexList() As List(Of Integer)
        Get
            Return mLocalDisplayMatchList
        End Get
        Set(ByVal value As List(Of Integer))
            mLocalDisplayMatchList = value
        End Set
    End Property

    Private mLocalMatchList As List(Of Integer) = New List(Of Integer)
    Public Property LocalMatchList() As List(Of Integer)
        Get
            Return mLocalMatchList
        End Get
        Set(ByVal value As List(Of Integer))
            mLocalMatchList = value
        End Set
    End Property

    Public Property DeleteFlag As Boolean
    Public Property DeleteOnlyFlag As Boolean = False
    Public Property LocalDisplayList As List(Of String)
    Public Property RemovableDisplayList As List(Of String)
    Public Property ValidationFlag As Boolean = False

    Public Event DeleteLocalEvent()
    Friend Sub TriggerDeleteLocalEvent()

        RaiseEvent DeleteLocalEvent()

    End Sub

    Public Event DVDSettingEvent()
    Friend Sub TriggerDVDSettingEvent()

        RaiseEvent DVDSettingEvent()

    End Sub

    Public Event DeleteOnlyFlagEvent()
    Friend Sub TriggerDeleteOnlyFlagEvent()

        RaiseEvent DeleteOnlyFlagEvent()

    End Sub
End Class
