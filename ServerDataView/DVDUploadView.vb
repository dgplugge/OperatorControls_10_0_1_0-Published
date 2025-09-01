Imports System.Management

Public Class DVDUploadView

    Private mForm As frmDVDUpload
    Public Property Form() As frmDVDUpload
        Get
            Return mForm
        End Get
        Set(ByVal value As frmDVDUpload)
            mForm = value
        End Set
    End Property

    Public Sub New()

        mForm = New frmDVDUpload(Me)

    End Sub

    Public Sub OpenForm()

        Form.ShowDialog()

    End Sub

    Public Event ScanDVDEvent()
    Public Sub TriggerScanDVDEvent()

        RaiseEvent ScanDVDEvent()

    End Sub

    Public Event LoadEvent()
    Public Sub TriggerLoadEvent()

        RaiseEvent LoadEvent()

    End Sub

    Private mSourceRoot As String
    Public Property SourceRoot() As String
        Get
            Return mSourceRoot
        End Get
        Set(ByVal value As String)
            mSourceRoot = value
        End Set
    End Property


End Class
