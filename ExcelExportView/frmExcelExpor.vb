Public Class frmExcelExpor

    Private mExcelExportView = Nothing
    Public ReadOnly Property ExcelExportView As ExcelExportView
        Get
            If mExcelExportView Is Nothing Then mExcelExportView = New ExcelExportView
            Return mExcelExportView
        End Get
    End Property

    Public Sub New(view As ExcelExportView)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        mExcelExportView = view

    End Sub

    Private Sub cmdClose_Click(sender As Object, e As EventArgs) Handles cmdClose.Click

        Me.Close()

    End Sub

    Private Sub frmExcelExpor_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        ExcelExportView.TriggerLoadEvent()

    End Sub

    Public Sub ReflectDataTable()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectDataTable))
        Else
            dgvDBTable.DataSource = ExcelExportView.MyDataTable
            dgvDBTable.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells)

        End If

    End Sub
    Private Sub cmdExportExcel_Click(sender As Object, e As EventArgs) Handles cmdExportExcel.Click

        ExcelExportView.TriggerExportEvent

    End Sub

    Private Sub txtFilename_TextChanged(sender As Object, e As EventArgs) Handles txtFilename.TextChanged

        ExcelExportView.Filename = txtFilename.Text

    End Sub

    Public Sub ReflectFilenamme()

        txtFilename.Text = ExcelExportView.Filename

    End Sub

    Public Sub ReflectStatus()

        For Each item In ExcelExportView.Status
            txtStatus.AppendText(item & Environment.NewLine)
        Next

    End Sub

    Public Sub ReflectYearList()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectYearList))
        Else
            lstYears.Items.Clear()
            For Each item In ExcelExportView.YearList
                lstYears.Items.Add(item)
            Next
            lstYears.SelectedIndex = ExcelExportView.YearList.Count - 1
        End If

    End Sub

    Private Sub lstYears_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lstYears.SelectedIndexChanged

        ExcelExportView.CurrentYear = lstYears.SelectedItem
        ExcelExportView.Filename = String.Format("{0} Diva Report", ExcelExportView.CurrentYear)
        ExcelExportView.TriggerSelectYearEvent()

    End Sub

End Class

