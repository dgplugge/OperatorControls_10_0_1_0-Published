Public Class frmIsilonTransferQueueStatus

    Private mIsilonTransferQueueStatusView As IsilonTransferQueueStatusView
    Public Property IsilonTransferQueueStatusView() As IsilonTransferQueueStatusView
        Get
            Return mIsilonTransferQueueStatusView
        End Get
        Set(ByVal value As IsilonTransferQueueStatusView)
            mIsilonTransferQueueStatusView = value
        End Set
    End Property

    Public Sub New(view As IsilonTransferQueueStatusView)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        IsilonTransferQueueStatusView = view

    End Sub

    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()

    End Sub

    Private moriginalSize = Nothing
    Public ReadOnly Property originalSize() As Integer
        Get
            If moriginalSize Is Nothing Then moriginalSize = Me.Height
            Return moriginalSize
        End Get
    End Property


    Private Sub Form1_Resize(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Resize
        If Me.Height <> originalSize Then
            Me.Height = originalSize
        End If
    End Sub

    Private Sub frmIsilonTransferQueueStatus_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        IsilonTransferQueueStatusView.TriggerLoadEvent()

    End Sub

    Public Sub ReflectPathStatus()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectPathStatus))
        Else
            lstPath.Items.Add(IsilonTransferQueueStatusView.Path)
            lstPath.TopIndex = lstPath.Items.Count - 1
        End If

    End Sub

    Public Sub ReflectFileStatus()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectFileStatus))
        Else
            lstFiles.Items.Add(IsilonTransferQueueStatusView.File)
            lstFiles.TopIndex = lstFiles.Items.Count - 1
        End If

    End Sub

    Public Sub ReflectStatus()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectStatus))
        Else
            txtStatus.Text = IsilonTransferQueueStatusView.Status
        End If

    End Sub
End Class