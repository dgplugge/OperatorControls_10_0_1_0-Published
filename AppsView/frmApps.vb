Public Class frmApps

    Private mAppsView As AppsView
    Public Property AppsView() As AppsView
        Get
            Return mAppsView
        End Get
        Set(ByVal value As AppsView)
            mAppsView = value
        End Set
    End Property

    Public Sub New(view As AppsView)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        AppsView = view

    End Sub

    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()

    End Sub


    Private Sub cmdClose_Click(sender As Object, e As EventArgs) Handles cmdClose.Click

        Me.Close()

    End Sub

    Private Sub frmApps_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        cmdAddApp.Enabled = False
        cmdDeleteApp.Enabled = False
        AppsView.TriggerLoadEvent()

    End Sub

    Public Sub ReflectCurrentClickOnce()

        If Me.InvokeRequired Then
            Me.Invoke(New MethodInvoker(AddressOf ReflectCurrentClickOnce))
        Else
            lstCurrentApps.Items.Clear()
            For Each item In AppsView.AllClickOnce
                lstCurrentApps.Items.Add(System.IO.Path.GetFileNameWithoutExtension(item))
            Next
        End If

    End Sub

    Public Sub ReflectAvailableClickOnce()

        lstAvailableApps.Items.Clear()
        For Each item In AppsView.AvailableClickOnceNames
            lstAvailableApps.Items.Add(item)
        Next

    End Sub

    Private Sub lstCurrentApps_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lstCurrentApps.MouseClick

        AppsView.SelectCurrentIndex = lstCurrentApps.SelectedIndex
        txtInfo.Text = String.Format("Remove {0}", lstCurrentApps.SelectedItem)
        cmdAddApp.Enabled = False
        cmdDeleteApp.Enabled = True

    End Sub

    Private Sub lstAvailableApps_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lstAvailableApps.MouseClick

        AppsView.SelectAvailableIndex = lstAvailableApps.SelectedIndex
        txtInfo.Text = String.Format("Install {0}", lstAvailableApps.SelectedItem)
        cmdAddApp.Enabled = Not AppsView.AvailableClickOnceInstalledFlagList(AppsView.SelectAvailableIndex)
        cmdDeleteApp.Enabled = False

    End Sub

    Private Sub cmdAddApp_Click(sender As Object, e As EventArgs) Handles cmdAddApp.Click

        AppsView.TriggerInstallEvent()

    End Sub

    Private Sub cmdDeleteApp_Click(sender As Object, e As EventArgs) Handles cmdDeleteApp.Click

        AppsView.TriggerRemoveEvent()

    End Sub

    Public Sub ReflectControlsOff()

        gbControls.Enabled = False

    End Sub

    Public Sub ReflectControlsOn()

        If Me.InvokeRequired Then
            Me.Invoke(New MethodInvoker(AddressOf ReflectControlsOn))
        Else
            gbControls.Enabled = True
        End If

    End Sub

    Public Sub ReflectControls()

        txtInfo.Text = String.Format("Install finished {0}", lstAvailableApps.SelectedItem)
        cmdAddApp.Enabled = Not AppsView.AvailableClickOnceInstalledFlagList(AppsView.SelectAvailableIndex)

    End Sub

End Class
