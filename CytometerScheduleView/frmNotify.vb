Public Class frmNotify

    Private mNotifyView = Nothing
    Public ReadOnly Property NotifyView As NotifyView
        Get
            If mNotifyView Is Nothing Then mNotifyView = New NotifyView
            Return mNotifyView
        End Get
    End Property

    Public Sub New(view As NotifyView)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        mNotifyView = view

    End Sub

    Private Sub cmdClose_Click(sender As Object, e As EventArgs) Handles cmdClose.Click

        Me.Close()

    End Sub

    Public Sub ReflectUsers()

        lstNciUsers.Items.Clear()
        For Each item In NotifyView.UserList
            lstNciUsers.Items.Add(item)
        Next

    End Sub

    Private Sub frmNotify_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        numWeeks.Value = NotifyView.WeekCount

        NotifyView.TriggerLoadEvent()

    End Sub

    Private Sub lstNciUsers_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lstNciUsers.SelectedIndexChanged

        NotifyView.CurrentUser = lstNciUsers.SelectedItem
        NotifyView.TriggerSelectUserEvent

    End Sub

    Public Sub ReflectAppointments()

        lstAppointments.Items.Clear()

        For Each item In NotifyView.ScheduleList
            lstAppointments.Items.Add(item)
        Next

    End Sub

    Private Sub cmdEmail_Click(sender As Object, e As EventArgs) Handles cmdEmailSingle.Click

        NotifyView.EmailCurrentFlag = True
        NotifyView.TriggerSendEmailEvent()

    End Sub

    Private Sub cmdEmailAll_Click(sender As Object, e As EventArgs) Handles cmdEmailAll.Click

        NotifyView.EmailCurrentFlag = False
        NotifyView.TriggerSendEmailEvent()

    End Sub

    Private Sub numWeeks_ValueChanged(sender As Object, e As EventArgs) Handles numWeeks.ValueChanged

        If NotifyView.WeekCount = numWeeks.Value Then Exit Sub

        NotifyView.WeekCount = numWeeks.Value
        NotifyView.TriggerChangeWeekCountEvent()

    End Sub

    Public Sub ReflectStatus()

        txtStatus.Text = NotifyView.Status

    End Sub
End Class