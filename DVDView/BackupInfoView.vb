Imports System.IO

Public Class BackupInfoView

    Private mForm As frmBackupInfo
    Public Property Form() As frmBackupInfo
        Get
            Return mForm
        End Get
        Set(ByVal value As frmBackupInfo)
            mForm = value
        End Set
    End Property

    Public Property SerialNumber As String
    Public Property VolumeLabel As String
    Public Property DriveType As DriveType
    Public Property DriveFormat As String
    Public Property TotalSize As Long
    Public Property Description As String

    Public Sub New()

        mForm = New frmBackupInfo(Me)

    End Sub

    Public Sub OpenForm()

        Form.ShowDialog()

    End Sub

    Public Event LoadEvent()
    Public Sub TriggerLoadEvent()

        RaiseEvent LoadEvent()

    End Sub



End Class
