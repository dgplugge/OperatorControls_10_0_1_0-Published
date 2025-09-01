Public Class OperatorControlsView

    Private mForm As frmOperatorControls
    Public Property Form() As frmOperatorControls
        Get
            Return mForm
        End Get
        Set(ByVal value As frmOperatorControls)
            mForm = value
        End Set
    End Property

    Public Sub New()

        mForm = New frmOperatorControls(Me)

    End Sub

    Public Sub OpenForm()

        Form.ShowDialog()

    End Sub

    Public Event LoadEvent()
    Public Sub TriggerLoadEvent()

        RaiseEvent LoadEvent()

    End Sub

    Public Event FcsUploadEvent()
    Public Sub TriggerFcsUploadEvent()

        RaiseEvent FcsUploadEvent()

    End Sub

    Public Event RunTrackerEvent()
    Public Sub TriggerRunTrackerEvent()

        RaiseEvent RunTrackerEvent()

    End Sub

    Private mForcedBetaTesterFlag As Boolean
    Public Property ForcedBetaTesterFlag() As Boolean
        Get
            Return mForcedBetaTesterFlag
        End Get
        Set(ByVal value As Boolean)
            mForcedBetaTesterFlag = value
        End Set
    End Property

    Public Event DivaArchiveEvent()
    Public Sub TriggerDivaArchiveEvent()

        RaiseEvent DivaArchiveEvent()

    End Sub
    Public Event DivaRestoreEvent()
    Public Sub TriggerDivaRestoreEvent()

        RaiseEvent DivaRestoreEvent()
    End Sub

    Private mVersion As String
    Public Property Version() As String
        Get
            Return mVersion
        End Get
        Set(ByVal value As String)
            mVersion = value
        End Set
    End Property

    Public Event ServerDataEvent()
    Public Sub TriggerServerDataEvent()

        RaiseEvent ServerDataEvent()

    End Sub

    Public Event DVDUploadEvent()
    Public Sub TriggerDVDUploadEvent()

        RaiseEvent DVDUploadEvent()

    End Sub

    Public Event DBRestoreEvent()
    Public Sub TriggerDBRestoreEvent()

        RaiseEvent DBRestoreEvent()

    End Sub

    Public Event DBArchiveEvent()
    Public Sub TriggerDBArchiveEvent()

        RaiseEvent DBArchiveEvent()

    End Sub

    Public Event TeamIssuesEvent()
    Public Sub TriggerTeamIssuesEvent()

        RaiseEvent TeamIssuesEvent()

    End Sub

    Public Event DVDBackupEvent()
    Friend Sub TriggerDVDBackupEvent()

        RaiseEvent DVDBackupEvent()

    End Sub

    Public Event AppointmentsEvent()
    Friend Sub TriggerAppointmentsEvent()

        RaiseEvent AppointmentsEvent()

    End Sub

    Public Event ReportsEvent()
    Friend Sub TriggerReportsEvent()

        RaiseEvent ReportsEvent()

    End Sub

    Public Event AppsEvent()
    Friend Sub TriggerAppsEvent()

        RaiseEvent AppsEvent()

    End Sub

End Class
