Public Class frmLocalDataSetting

    Private mLocalDataSettingView = Nothing
    Public ReadOnly Property LocalDataSettingView As LocalDataSettingView
        Get
            If mLocalDataSettingView Is Nothing Then mLocalDataSettingView = New LocalDataSettingView
            Return mLocalDataSettingView
        End Get
    End Property

    Public Sub New(view As LocalDataSettingView)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        mLocalDataSettingView = view

    End Sub

    Private Sub frmLocalDataSetting_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        txtDataRoot.Text = LocalDataSettingView.CurrentRoot
        If System.IO.Directory.Exists(LocalDataSettingView.CurrentRoot) Then
            LocalDataSettingView.CurrentStatus = String.Format("{0} is Valid", LocalDataSettingView.CurrentRoot)
            cmdSave.Enabled = True
        Else
            LocalDataSettingView.CurrentStatus = String.Format("{0} is not valid", LocalDataSettingView.CurrentRoot)
            cmdSave.Enabled = False
        End If
        ReflectStatus()

        LocalDataSettingView.TriggerLoadEvent()

    End Sub

    Private Sub cmdBrowse_Click(sender As Object, e As EventArgs) Handles cmdBrowse.Click

        fbdDivaRoot.SelectedPath = LocalDataSettingView.CurrentRoot

        Dim flag = False
        Do While Not flag
            If fbdDivaRoot.ShowDialog = Windows.Forms.DialogResult.OK Then
                LocalDataSettingView.CurrentRoot = fbdDivaRoot.SelectedPath
                LocalDataSettingView.CurrentStatus = "Valid Root Selected"
                cmdSave.Enabled = True
                Exit Do
            Else
                If Not System.IO.Directory.Exists(LocalDataSettingView.CurrentRoot) Then
                    LocalDataSettingView.CurrentStatus = String.Format("{0} is not valid", LocalDataSettingView.CurrentRoot)
                    cmdSave.Enabled = False
                End If
            End If
        Loop

        ReflectStatus()

    End Sub

    Public Sub ReflectStatus()

        lstStatus.Items.Add(LocalDataSettingView.CurrentStatus)

    End Sub

    Private Sub cmdSave_Click(sender As Object, e As EventArgs) Handles cmdSave.Click

        Me.Close()

    End Sub

    Private Sub txtDataRoot_TextChanged(sender As Object, e As EventArgs) Handles txtDataRoot.TextChanged

        cmdSave.Enabled = System.IO.Directory.Exists(txtDataRoot.Text)
        LocalDataSettingView.CurrentRoot = txtDataRoot.Text

    End Sub
End Class