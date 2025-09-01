Public Class frmDivaLocate

    Private mDivaLocateView As DivaLocateView
    Public Property DivaLocateView As DivaLocateView
        Get
            Return mDivaLocateView
        End Get
        Set(value As DivaLocateView)
            mDivaLocateView = value
        End Set
    End Property

    Public Sub New(view As DivaLocateView)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        mDivaLocateView = view

    End Sub

    Private Sub cmdScan_Click(sender As System.Object, e As System.EventArgs) Handles cmdScan.Click

        DivaLocateView.TriggerScanEvent()

    End Sub

    Public Sub ReflectPath()

        If Me.InvokeRequired Then
            Me.Invoke(New Windows.Forms.MethodInvoker(AddressOf ReflectPath))
        Else
            txtStatus.Text = DivaLocateView.CurrentPath
            txtStatus.Refresh()
        End If

    End Sub

End Class