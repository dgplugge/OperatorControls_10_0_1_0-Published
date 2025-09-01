Public Class frmManageAppointment

    Private mManageAppointmentView = Nothing
    Public ReadOnly Property ManageAppointmentView As ManageAppointmentView
        Get
            If mManageAppointmentView Is Nothing Then mManageAppointmentView = New ManageAppointmentView
            Return mManageAppointmentView
        End Get
    End Property

    Public Sub New(view As ManageAppointmentView)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        mManageAppointmentView = view

    End Sub


    Public AppID As Integer = 0


    Private mLengthList = Nothing
    Public ReadOnly Property LengthList() As List(Of String)
        Get
            If mLengthList Is Nothing Then
                mLengthList = New List(Of String)
                Dim tim = New DateTime(Now.Year, Now.Month, Now.Day, 1, 0, 0)
                For idx = 0 To 16
                    mLengthList.add(tim.ToString("HH:mm"))
                    tim = tim.AddMinutes(30)
                Next
            End If
            Return mLengthList
        End Get
    End Property

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles cmdSave.Click

        If (lstUsers.SelectedIndex = 0) Then
            MsgBox("User is required.")
        Else
            ManageAppointmentView.TriggerSaveEvent()

            Me.Close()
        End If

    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click

        ManageAppointmentView.DatabaseAction = TypeLibrary.CustomTypes.AppointmentState.ExperNothing

        Close()

    End Sub

    Public Sub ReflectOperators()

        lstOperators.Items.Clear()
        lstOperators.Items.Add("Select Operator")
        Dim pos = 0
        For Each item In ManageAppointmentView.FlowUserPresistentList
            lstOperators.Items.Add(item)
            If item = ManageAppointmentView.CurrentOperator Then pos = lstOperators.Items.Count - 1
        Next
        lstOperators.SelectedIndex = pos

    End Sub

    Public Sub ReflectUsers()

        lstUsers.Items.Clear()
        lstUsers.Items.Add("Select User")
        Dim pos = 0
        For Each item In ManageAppointmentView.FlowUserPresistentList
            lstUsers.Items.Add(item)
            If item = ManageAppointmentView.CurrentUser Then pos = lstUsers.Items.Count - 1
        Next
        lstUsers.SelectedIndex = pos
        ManageAppointmentView.ManageIndex = ManageAppointmentView.FlowUserPresistentList.IndexOf("NCIEIBFlowLab") + 1

    End Sub

    Public Sub ReflectFirstname()

        lstFirstname.Items.Clear()
        lstFirstname.Items.Add("First Name")
        Dim pos = 0
        For Each item In ManageAppointmentView.UserInfoList
            lstFirstname.Items.Add(item.Firstname)
            If item.Firstname = ManageAppointmentView.CurrentFirstName Then pos = lstFirstname.Items.Count - 1
        Next
        lstFirstname.SelectedIndex = 0

    End Sub

    Public Sub ReflectCytometers()

        lstCytometers.Items.Clear()
        Dim pos = 0
        For Each item In ManageAppointmentView.CytometerList
            lstCytometers.Items.Add(item)
            If item = ManageAppointmentView.CurrentCytometer Then pos = lstCytometers.Items.Count - 1
        Next
        lstCytometers.SelectedIndex = pos


    End Sub

    Public Sub InitDates()

        ManageAppointmentView.SkipFlag = True
        dtpAptDate.MinDate = ManageAppointmentView.DateList(0)
        dtpAptDate.MaxDate = ManageAppointmentView.DateList(6)
        ManageAppointmentView.SkipFlag = False

    End Sub

    Public Sub ReflectDate()

        dtpAptDate.Value = ManageAppointmentView.AptDate

    End Sub


    Public Sub ReflectLength()

        lstLengths.Items.Clear()
        Dim pos = 0
        For Each item In LengthList
            lstLengths.Items.Add(item)
            '            If item.Length = ManageAppointmentView.SelectLength Then pos = lstLengths.Items.Count - 1
        Next
        Dim idx = (ManageAppointmentView.SelectMinutes / 30) - 2
        If idx > lstLengths.Items.Count - 1 Then idx = lstLengths.Items.Count - 1
        lstLengths.SelectedIndex = idx

    End Sub

    Public Sub ReflectTimes()

        lstTimes.Items.Clear()
        Dim pos = 0
        For Each item In ManageAppointmentView.TimeList
            lstTimes.Items.Add(item)
            If item = ManageAppointmentView.SelectTime Then pos = lstTimes.Items.Count - 1
        Next
        lstTimes.SelectedIndex = pos

    End Sub

    Private Sub lstTimes_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lstTimes.SelectedIndexChanged

        ManageAppointmentView.SelectTime = lstTimes.SelectedItem

    End Sub

    Private Sub lstLengths_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lstLengths.SelectedIndexChanged

        Dim lenstr = lstLengths.SelectedItem.ToString.Split(":")
        Dim lenmin = CInt(lenstr(0)) * 60 + CInt(lenstr(1))
        ManageAppointmentView.SelectMinutes = lenmin
    End Sub

    Private Sub frmManageAppointment_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        cmdDelete.Enabled = ManageAppointmentView.DatabaseAction = TypeLibrary.CustomTypes.AppointmentState.ExperUpdate
        ManageAppointmentView.TriggerLoadEvent()

    End Sub

    Private Sub txtComment_TextChanged(sender As Object, e As EventArgs) Handles txtComment.TextChanged

        ManageAppointmentView.CurrentDescription = txtComment.Text

    End Sub

    Private Sub lstCytometers_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lstCytometers.SelectedIndexChanged

        ManageAppointmentView.CurrentCytometer = lstCytometers.SelectedItem
        ManageAppointmentView.CytometerIndex = lstCytometers.SelectedIndex

    End Sub

    Private Sub dtpAptDate_ValueChanged(sender As Object, e As EventArgs) Handles dtpAptDate.ValueChanged

        If ManageAppointmentView.SkipFlag Then Exit Sub

        ManageAppointmentView.AptDate = dtpAptDate.Value

    End Sub

    Public Sub ReflectSterile()

        togSterile.Enabled = ManageAppointmentView.SortFlag
        togSterile.Checked = ManageAppointmentView.SterileFlag

    End Sub


    Public Sub ReflectDescription()

        txtComment.Text = ManageAppointmentView.CurrentDescription

    End Sub

    Private Sub cmdDelete_Click(sender As Object, e As EventArgs) Handles cmdDelete.Click

        ManageAppointmentView.CancelFlag = False

        ManageAppointmentView.TriggerDeleteEvent()

        Me.Close()

    End Sub

    Private Sub lstUsers_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lstUsers.SelectedIndexChanged

        cmdSave.Enabled = Not lstUsers.SelectedIndex = 0

        If Not lstOperators.SelectedIndex = lstUsers.SelectedIndex Then lstOperators.SelectedIndex = lstUsers.SelectedIndex

        If lstUsers.SelectedIndex = 0 Then Exit Sub
        If ManageAppointmentView.FirstFlag Then
                ManageAppointmentView.FirstFlag = False
                ManageAppointmentView.CurrentUser = lstUsers.SelectedItem
                Try

                Dim idx = (From row In ManageAppointmentView.UserInfoList Where row.Username = ManageAppointmentView.CurrentUser)
                ManageAppointmentView.FirstNameIndex = (From row In ManageAppointmentView.UserInfoList.Select(Function(row As FlowLabGroupDatabase.UserInfo, index As Integer) index) _
                        .Where(Function(index As Integer) ManageAppointmentView.UserInfoList(index).Username = ManageAppointmentView.CurrentUser)).First
                    lstFirstname.SelectedIndex = ManageAppointmentView.FirstNameIndex + 1
                Catch ex As Exception

                End Try
            End If
            ManageAppointmentView.FirstFlag = True

    End Sub


    Private Sub lstFirstname_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lstFirstname.SelectedIndexChanged

        If lstFirstname.SelectedIndex = 0 Then Exit Sub
        If ManageAppointmentView.FirstFlag Then
            ManageAppointmentView.FirstFlag = False
            ManageAppointmentView.CurrentUser = ManageAppointmentView.UserInfoList(lstFirstname.SelectedIndex - 1).Username
            lstUsers.SelectedIndex = ManageAppointmentView.FlowUserPresistentList.IndexOf(ManageAppointmentView.CurrentUser) + 1
        End If
        ManageAppointmentView.FirstFlag = True

    End Sub

    Private Sub lstOperators_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lstOperators.SelectedIndexChanged

        If lstOperators.SelectedIndex = 0 Then Exit Sub

        ManageAppointmentView.CurrentOperator = lstOperators.SelectedItem

    End Sub

    Private Sub cmdCancel_Click(sender As Object, e As EventArgs) Handles cmdCancel.Click

        ManageAppointmentView.CancelFlag = True

        ManageAppointmentView.TriggerDeleteEvent()

        Me.Close()

    End Sub

    Private Sub togSterile_CheckedChanged(sender As Object, e As EventArgs) Handles togSterile.CheckedChanged

        ManageAppointmentView.SterileFlag = togSterile.Checked

    End Sub

    Private Sub togOffline_CheckedChanged(sender As Object, e As EventArgs) Handles togOffline.CheckedChanged

        ManageAppointmentView.OfflineFlag = togOffline.Checked
        lstUsers.SelectedIndex = ManageAppointmentView.ManageIndex

    End Sub

End Class
