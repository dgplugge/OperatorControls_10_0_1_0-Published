Imports System.Windows.Forms

Public Class frmProtocolEditor

    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.

    End Sub

    Private mProtocolEditorView As ProtocolEditorView
    Public Property ProtocolEditorView As ProtocolEditorView
        Get
            Return mProtocolEditorView
        End Get
        Set(value As ProtocolEditorView)
            mProtocolEditorView = value
        End Set
    End Property

    Public Sub New(view As ProtocolEditorView)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        mProtocolEditorView = view

    End Sub

    Private CurrentDate As String = DateTime.Now.ToString("yyMMdd")

    Private Sub Form1_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load

        txtProtocolName.Text = String.Format("{0}_{1}", ProtocolEditorView.CurrentUser, CurrentDate)
        cmdSave.Enabled = False
        cmdRestore.Enabled = False
        ProtocolEditorView.TriggerLoadEvent()

    End Sub

    Public Sub ReflectNewTable()

        dgvProtocol.DataSource = ProtocolEditorView.ViewDataTable

        For colidx = 0 To dgvProtocol.Columns.Count - 1
            dgvProtocol.Columns(colidx).DisplayIndex = colidx
        Next

    End Sub

    Public Sub ReflectTable()

        dgvProtocol.DataSource = ProtocolEditorView.ViewDataTable

        For colidx = 0 To dgvProtocol.Columns.Count - 1
            dgvProtocol.Columns(colidx).DisplayIndex = colidx
        Next

        cmdSave.Enabled = True

    End Sub



    Private Sub cmdSetTitle_Click(sender As System.Object, e As System.EventArgs)



    End Sub

    Private mSelectedCols As ArrayList
    Public Property SelectedCols() As ArrayList
        Get
            Return mSelectedCols
        End Get
        Set(ByVal value As ArrayList)
            mSelectedCols = value
        End Set
    End Property

    Private mHeaderRow As Integer
    Public Property HeaderRow() As Integer
        Get
            Return mHeaderRow
        End Get
        Set(ByVal value As Integer)
            mHeaderRow = value
        End Set
    End Property

    Private mVerifySelection As Boolean
    Public ReadOnly Property VerifySelection() As Boolean
        Get
            VerifySelection = True
            If (dgvProtocol.SelectedCells.Count < 2) Then Return False
            Dim prev = dgvProtocol.SelectedCells.Item(0).RowIndex
            For idx = 1 To dgvProtocol.SelectedCells.Count - 2
                If Not prev = dgvProtocol.SelectedCells.Item(idx).RowIndex Then Return False
            Next
            ProtocolEditorView.StartRow = dgvProtocol.SelectedCells.Item(0).RowIndex
        End Get
    End Property

    ' dgp rev 4/14/09 Selection made
    Private Function RetrieveNewHeader() As Boolean

        RetrieveNewHeader = False
        Dim mHeadingKeys = New Hashtable
        ProtocolEditorView.Headings = New ArrayList

        ' dgp rev 5/18/2011 sort for preference
        mSelectedCols.Sort()
        ProtocolEditorView.StartCol = mSelectedCols(0)
        ' dgp rev 5/18/2011 loop thru each selected cell
        Dim cidx
        Dim idx
        Dim Key
        For idx = 0 To mSelectedCols.Count - 1
            ' dgp rev 5/18/2011 if blank, then skip
            cidx = mSelectedCols(idx)
            Key = dgvProtocol.Item(cidx, mHeaderRow).FormattedValue
            If (Key = "") Then Key = String.Format("Column {0}", cidx)
            ' dgp rev 5/18/2011 if duplicate text, then skip
            If (mHeadingKeys.Contains(Key)) Then Key = String.Format("Column {0}", cidx + 1)
            mHeadingKeys.Add(Key, cidx)
            ProtocolEditorView.Headings.Add(Key)
            RetrieveNewHeader = True
        Next

    End Function

    Private Function IdentifyRowColumns() As Boolean

        Dim mMinCol As Integer = 0
        mMinCol = 0
        IdentifyRowColumns = False

        Dim cell As DataGridViewCell
        mSelectedCols = New ArrayList
        mHeaderRow = dgvProtocol.SelectedCells(0).RowIndex

        ' dgp rev 5/18/2011 loop thru each selected cell
        For Each cell In dgvProtocol.SelectedCells
            ' dgp rev 5/18/2011 if already added, then skip
            If Not mSelectedCols.Contains(cell.ColumnIndex) Then
                ' dgp rev 5/18/2011 if duplicate text, then skip
                mSelectedCols.Add(cell.ColumnIndex)
                IdentifyRowColumns = True
            End If
            If mHeaderRow > cell.RowIndex Then mHeaderRow = cell.RowIndex
        Next

    End Function

    Private Sub CellSelection(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellMouseEventArgs) Handles dgvProtocol.CellMouseUp

        If VerifySelection() Then
            If IdentifyRowColumns() Then
                If RetrieveNewHeader() Then
                    cmdRestore.Enabled = True
                    ProtocolEditorView.TriggerResetTitleEvent()
                End If
            End If
        End If

    End Sub


    Private Sub cmdImport_Click(sender As System.Object, e As System.EventArgs) Handles cmdImport.Click

        If OpenFileDialog1.ShowDialog = Windows.Forms.DialogResult.OK Then
            ProtocolEditorView.ProtocolName = OpenFileDialog1.FileName
            cmdRestore.Enabled = False
            ProtocolEditorView.TriggerImportProtocolEvent()
        End If

    End Sub

    Private Sub cmdRestore_Click(sender As System.Object, e As System.EventArgs) Handles cmdRestore.Click

        cmdRestore.Enabled = False
        ProtocolEditorView.TriggerRestoreEvent()

    End Sub

    Public Sub Reflect_NCIUsers()

        lstUsers.Items.Clear()
        Dim pos = 0
        If ProtocolEditorView.FlowLabUsers.Count = 0 Then
            lstUsers.Items.Add("No Users")
        Else
            lstUsers.Items.Add(" -- Select User")
            Dim item
            For Each item In ProtocolEditorView.FlowLabUsers
                lstUsers.Items.Add(item)
                If item.ToString.ToLower = ProtocolEditorView.CurrentUser.ToLower Then pos = lstUsers.Items.Count - 1
            Next
        End If
        lstUsers.SelectedIndex = pos

    End Sub

    Private Sub lstUsers_SelectedIndexChanged(sender As System.Object, e As System.EventArgs) Handles lstUsers.SelectedIndexChanged

        If (lstUsers.SelectedIndex > 0) Then

            ProtocolEditorView.CurrentUser = lstUsers.SelectedItem
            ProtocolEditorView.TriggerUserSelectEvent()

        End If

    End Sub

    ' xyzzy
    Public Sub ReflectRunList()

        lstRuns.Items.Clear()
        Dim item
        Dim pos = 0
        If ProtocolEditorView.UserRunList.Count = 0 Then
            lstRuns.Items.Add("No Runs")
        Else
            lstRuns.Items.Add("Select Run")
            For Each item In ProtocolEditorView.UserRunList
                lstRuns.Items.Add(item)
            Next
            pos = lstRuns.Items.Count - 1
        End If
        lstRuns.SelectedIndex = pos

    End Sub

    Public Sub ReflectProtocolList()

        lstProtocols.Items.Clear()
        Dim item
        Dim pos = 0
        If ProtocolEditorView.ProtocolList.Count = 0 Then
            lstProtocols.Items.Add("No Tables")
        Else
            pos = ProtocolEditorView.ProtocolList.Count
            lstProtocols.Items.Add("Select Table")
            For Each item In ProtocolEditorView.ProtocolList
                lstProtocols.Items.Add(item)
                If item.ToString.ToLower = ProtocolEditorView.ProtocolName.ToLower Then pos = lstProtocols.Items.Count - 1
            Next
        End If
        lstProtocols.SelectedIndex = pos

    End Sub

    Private Sub lstProtocols_SelectedIndexChanged(sender As System.Object, e As System.EventArgs) Handles lstProtocols.SelectedIndexChanged

        ProtocolEditorView.ProtocolName = lstProtocols.SelectedItem
        cmdRestore.Enabled = False
        txtProtocolName.Text = lstProtocols.SelectedItem
        ProtocolEditorView.TriggerLoadProtocolEvent()

    End Sub

    Private Sub cmdSave_Click(sender As System.Object, e As System.EventArgs) Handles cmdSave.Click

        ProtocolEditorView.TriggerSaveProtocolEvent()

    End Sub

    Private Sub txtProtocolName_TextChanged(sender As System.Object, e As System.EventArgs) Handles txtProtocolName.TextChanged

        If txtProtocolName.Text = "" Then
            cmdSave.Enabled = False
        Else
            cmdSave.Enabled = True
            If ProtocolEditorView.ValidProtocol Then
                If (HelperClasses.HelperApps.IsValidFileName(txtProtocolName.Text)) Then
                    ProtocolEditorView.ProtocolName = txtProtocolName.Text
                Else
                    txtProtocolName.Text = ProtocolEditorView.ProtocolName
                End If
            End If
        End If

    End Sub

    Private Sub cmdPrint_Click(sender As System.Object, e As System.EventArgs) Handles cmdPrint.Click

        ProtocolEditorView.TriggerPrintProtocolEvent()

    End Sub

    Public Sub ReflectName()

        txtProtocolName.Text = ProtocolEditorView.ProtocolName

    End Sub

    Private Sub cmdNew_Click(sender As System.Object, e As System.EventArgs) Handles cmdNew.Click

        ProtocolEditorView.TriggerNewProtocolEvent()

    End Sub

    Private Sub cmdExtract_Click(sender As Object, e As EventArgs) Handles cmdExtract.Click

        ProtocolEditorView.TriggerExtractProtocolEvent()

    End Sub

    Private Sub lstRuns_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lstRuns.SelectedIndexChanged

        ProtocolEditorView.SelectedRun = lstRuns.SelectedItem
        ProtocolEditorView.TriggerRunSelectionEvent()

    End Sub

    Public Sub ReflectExtractButton()

        cmdExtract.Enabled = ProtocolEditorView.ValidProtocolFlag

    End Sub

    Private Sub cmdEdit_Click(sender As Object, e As EventArgs) Handles cmdEdit.Click

        ProtocolEditorView.TriggerEditProtocolEvent()

    End Sub

    Private Sub cmdDelete_Click(sender As Object, e As EventArgs) Handles cmdDelete.Click

        ProtocolEditorView.TriggerDeleteProtocolEvent()

    End Sub
End Class
