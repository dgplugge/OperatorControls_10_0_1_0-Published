Public Class frmNciDivaXml

    Private mNciDivaXmlView = Nothing
    Public ReadOnly Property NciDivaXmlView As NciDivaXmlView
        Get
            If mNciDivaXmlView Is Nothing Then mNciDivaXmlView = New NciDivaXmlView
            Return mNciDivaXmlView
        End Get
    End Property

    Public Sub New(view As NciDivaXmlView)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        mNciDivaXmlView = view

    End Sub

    Private Sub frmNciDivaXml_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        NciDivaXmlView.TriggerLoadEvent()

    End Sub

    Private Sub lstExper_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lstExper.SelectedIndexChanged

        NciDivaXmlView.CurrentExperPath = lstExper.SelectedItem
        NciDivaXmlView.TriggerSelectDivaEvent

    End Sub

    Public Sub ReflectDivaPathOnlyList()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectDivaPathOnlyList))
        Else
            lstExper.Items.Clear()
            For Each item In NciDivaXmlView.DivaPathOnlyList
                lstExper.Items.Add(item)
            Next
        End If

    End Sub


    Public Sub ReflectStatus()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectStatus))
        Else
            txtStatus.Text = NciDivaXmlView.Status
        End If


    End Sub

    'Private Sub txtKeyword_TextChanged(sender As Object, e As EventArgs) Handles txtKeyword.TextChanged

    '    NciDivaXmlView.AttKeyword = txtKeyword.Text

    'End Sub

    'Private Sub txtValue_TextChanged(sender As Object, e As EventArgs) Handles txtValue.TextChanged

    '    NciDivaXmlView.AttValue = txtValue.Text

    'End Sub

    'Private Sub cmdAddAttr_Click(sender As Object, e As EventArgs) Handles cmdAddAttr.Click

    '    NciDivaXmlView.TriggerAddAttrEvent()

    'End Sub

    'Private Sub txtElementName_TextChanged(sender As Object, e As EventArgs) Handles txtElementName.TextChanged

    '    NciDivaXmlView.ElementKeyword = txtElementName.Text

    'End Sub

    'Private Sub txtElementValue_TextChanged(sender As Object, e As EventArgs) Handles txtElementValue.TextChanged

    '    NciDivaXmlView.ElementValue = txtElementValue.Text

    'End Sub

    'Private Sub cmdAddElement_Click(sender As Object, e As EventArgs) Handles cmdAddElement.Click

    '    NciDivaXmlView.TriggerAddElementEvent()

    'End Sub

    Public Sub ReflectCurrentNciXElement()

        txtXmlNCI.Text = NciDivaXmlView.CurrentNciXElement.ToString

    End Sub

    Public Sub ReflectModifiedNciXElement()

        txtModXmlNCI.Text = NciDivaXmlView.ModifiedNciXElement.ToString

    End Sub

    Private Sub cmdSaveXml_Click(sender As Object, e As EventArgs) Handles cmdSaveXml.Click

        NciDivaXmlView.TriggerSaveXmlEvent

    End Sub

    Public Sub ReflectSaveFlag()

        cmdSaveXml.Enabled = NciDivaXmlView.SaveFlag

    End Sub

    Private Sub cmdUpdate_Click(sender As Object, e As EventArgs) Handles cmdAnalyze.Click

        NciDivaXmlView.TriggerAnalyzeXmlEvent()

    End Sub

    Private Sub cmdClose_Click(sender As Object, e As EventArgs) Handles cmdClose.Click

        Me.Close()

    End Sub

    Public Sub ReflectUsers()

        Dim pos = 0
        lstNihUsers.Items.Clear()
        lstNihUsers.Items.Add("")
        For Each item In NciDivaXmlView.UserList
            lstNihUsers.Items.Add(item)
            If item = NciDivaXmlView.CurrentNihUser Then pos = lstNihUsers.Items.Count - 1
        Next
        lstNihUsers.SelectedIndex = pos

    End Sub


    Public Sub ReflectExperInfoDataTable()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectExperInfoDataTable))
        Else
            dgvExperInfo.DataSource = NciDivaXmlView.ExperInfoDataTable
        End If

    End Sub

    Private Sub lstNihUsers_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lstNihUsers.SelectedIndexChanged

        NciDivaXmlView.NewUserFlag = True
        If lstNihUsers.SelectedIndex = 0 Then NciDivaXmlView.NewUserFlag = False
        NciDivaXmlView.CurrentNihUser = lstNihUsers.SelectedItem
        If Not lstNihUsers.SelectedIndex = 0 Then NciDivaXmlView.TriggerSetUserEvent()

    End Sub

    Private Sub cmdClear_Click(sender As Object, e As EventArgs) Handles cmdClear.Click

        NciDivaXmlView.TriggerClearEvent

    End Sub

    Private Sub cmdEdit_Click(sender As Object, e As EventArgs) Handles cmdEdit.Click

        NciDivaXmlView.TriggerEditEvent

    End Sub

    Private Sub cmdAddDeparted_Click(sender As Object, e As EventArgs) Handles cmdAddDeparted.Click

        NciDivaXmlView.TriggerAddDepartedEvent

    End Sub
    Private Sub cmdAssignUser_Click(sender As Object, e As EventArgs) Handles cmdAssignUser.Click

        NciDivaXmlView.TriggerAssignUserEvent()

    End Sub

    Private Sub cmdModify_Click(sender As Object, e As EventArgs) Handles cmdLockIn.Click

        NciDivaXmlView.TriggerModifyNCIEvent()

    End Sub

End Class
