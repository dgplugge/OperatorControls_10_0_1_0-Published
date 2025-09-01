Public Class frmBackupInfo

    Private mBackupInfoView As BackupInfoView
    Public Property BackupInfoView() As BackupInfoView
        Get
            Return mBackupInfoView
        End Get
        Set(ByVal value As BackupInfoView)
            mBackupInfoView = value
        End Set
    End Property

    Public Sub New(view As BackupInfoView)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        BackupInfoView = view

    End Sub

    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()

    End Sub

    Private Sub cmdSave_Click(sender As Object, e As EventArgs) Handles cmdSave.Click

        Me.Close()

    End Sub

    Private Sub frmBackupInfo_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        cmdSave.Enabled = False
        BackupInfoView.TriggerLoadEvent()

    End Sub

    Public Sub ReflectInfo()

        txtSerial.Text = BackupInfoView.SerialNumber
        txtLabel.Text = BackupInfoView.VolumeLabel
        txtType.Text = BackupInfoView.DriveType
        txtSerial.Text = BackupInfoView.TotalSize

    End Sub

    Private Sub txtDescription_TextChanged(sender As Object, e As EventArgs) Handles txtDescription.TextChanged

        BackupInfoView.Description = txtDescription.Text
        cmdSave.Enabled = Not txtDescription.Text.Length = 0

    End Sub

End Class