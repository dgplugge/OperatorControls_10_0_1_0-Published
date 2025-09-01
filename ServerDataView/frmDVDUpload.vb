Imports System.Management
Imports Microsoft.Win32

Public Class frmDVDUpload

    Private mDVDUploadView As DVDUploadView
    Public Property DVDUploadView() As DVDUploadView
        Get
            Return mDVDUploadView
        End Get
        Set(ByVal value As DVDUploadView)
            mDVDUploadView = value
        End Set
    End Property

    Public Sub New(view As DVDUploadView)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        DVDUploadView = view

    End Sub

    Private Sub frmDVDUpload_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        DVDUploadView.TriggerLoadEvent()

    End Sub

    Private Sub cmdDVDScan_Click(sender As Object, e As EventArgs) Handles cmdDVDScan.Click

        DVDUploadView.TriggerScanDVDEvent

    End Sub
End Class