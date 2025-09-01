Public Class LocalDeleteView

    Private mForm As frmLocalDelete
    Public Property Form() As frmLocalDelete
        Get
            Return mForm
        End Get
        Set(ByVal value As frmLocalDelete)
            mForm = value
        End Set
    End Property

    Private mLocalDivaPathList As List(Of String)
    Public Property LocalDivaPathList() As List(Of String)
        Get
            Return mLocalDivaPathList
        End Get
        Set(ByVal value As List(Of String))
            mLocalDivaPathList = value
        End Set
    End Property

    Private mLocalChecksumList As List(Of String)
    Public Property LocalChecksumList() As List(Of String)
        Get
            Return mLocalChecksumList
        End Get
        Set(ByVal value As List(Of String))
            mLocalChecksumList = value
        End Set
    End Property

    Private mLocalDivaChecksumPairsList As List(Of String)
    Public Property LocalDivaChecksumPairsList() As List(Of String)
        Get
            Return mLocalDivaChecksumPairsList
        End Get
        Set(ByVal value As List(Of String))
            mLocalDivaChecksumPairsList = value
        End Set
    End Property

    Private mBackupMatchList As List(Of String)
    Public Property BackupMatchList() As List(Of String)
        Get
            Return mBackupMatchList
        End Get
        Set(ByVal value As List(Of String))
            mBackupMatchList = value
        End Set
    End Property
    Public Property DeleteFlag As Boolean = False
    Public Property MatchFlag As Boolean = False
    Public Property StatusList As String
    Public Property SingleDeletePath As Object
    Public Property DeleteAllFlag As Boolean
    Public Property LocalMatchList As List(Of String)
    Public Property VerifyDeleteFlag As Boolean

    Public Sub New()

        mForm = New frmLocalDelete(Me)

    End Sub

    Public Sub OpenForm()

        Form.ShowDialog()

    End Sub

    Public Event LoadEvent()
    Public Sub TriggerLoadEvent()

        RaiseEvent LoadEvent()

    End Sub

    Public Event DeleteEvent()
    Friend Sub TriggerDeleteEvent()

        RaiseEvent DeleteEvent()

    End Sub

    Public Event LookupEvent()
    Friend Sub TriggerLookupEvent()

        RaiseEvent LookupEvent()

    End Sub

    Public Event MatchEvent()
    Friend Sub TriggerMatchEvent()

        RaiseEvent MatchEvent()

    End Sub

    Public Event PurgeEvent()
    Friend Sub TriggerPurgeEvent()

        RaiseEvent PurgeEvent()

    End Sub
End Class
