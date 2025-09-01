Public Class frmRunManagement

    Private mRunManagementView As RunManagementView
    Public Property RunManagementView() As RunManagementView
        Get
            Return mRunManagementView
        End Get
        Set(ByVal value As RunManagementView)
            mRunManagementView = value
        End Set
    End Property

    Public Sub New(view As RunManagementView)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        RunManagementView = view

    End Sub

    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()

    End Sub


    Public Sub ReflectNCIUsers()

        If Me.InvokeRequired Then
            Me.Invoke(New MethodInvoker(AddressOf ReflectNCIUsers))
        Else
            lstNCIUsers.Items.Clear()
            Dim pos = 0

            If RunManagementView.FlowUserPresistentList.Count = 0 Then
                lstNCIUsers.Items.Add("No Users -- Scanning")
            Else
                lstNCIUsers.Items.Add("Select User")
                For Each item In RunManagementView.FlowUserPresistentList
                    lstNCIUsers.Items.Add(item)
                    If item.ToLower = RunManagementView.CurrentUser.ToLower Then pos = lstNCIUsers.Items.Count
                Next
            End If
            lstNCIUsers.SelectedIndex = pos

        End If
    End Sub

    Private Sub frmRunManagement_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        RunManagementView.TriggerLoadEvent()

    End Sub

End Class
