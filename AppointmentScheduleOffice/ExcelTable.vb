Imports Excel = Microsoft.Office.Interop.Excel
Imports Microsoft.Office
Imports System.Runtime.InteropServices
Imports System.Data
Imports CytometerScheduleDatabase
Imports Microsoft.Office.Interop.Excel
Imports System.Data.SqlClient
Imports DataTable = Microsoft.Office.Interop.Excel.DataTable

Public Class ExcelTable

    Private mFilename As String
    Public ReadOnly Property Filename() As String
        Get
            Return mFilename
        End Get
    End Property

    Public Sub New(filename As String)

        mFilename = filename

    End Sub

    ' dgp rev 4/15/2011 Extracted DataTable
    Private mExcelDataTable = Nothing
    Public ReadOnly Property ExcelDataTable As DataTable
        Get
            If mExcelDataTable Is Nothing Then LoadExcelProtocol()
            Return mExcelDataTable
        End Get
    End Property

    Private mAppointmentSchedulePath As String = "D:\AppointmentSchedule"
    Public Property AppointmentSchedulePath() As String
        Get
            Return mAppointmentSchedulePath
        End Get
        Set(ByVal value As String)
            mAppointmentSchedulePath = value
        End Set
    End Property

    Private mAppointmentScheduleTableAdapter = Nothing
    Public ReadOnly Property AppointmentScheduleTableAdapter() As AppointmentScheduleDataSetTableAdapters.CytometerScheduleTableAdapter
        Get
            If mAppointmentScheduleTableAdapter Is Nothing Then mAppointmentScheduleTableAdapter = New AppointmentScheduleDataSetTableAdapters.CytometerScheduleTableAdapter
            Return mAppointmentScheduleTableAdapter
        End Get
    End Property

    Public Sub CreatePivotTable(ByVal strClient As String)
        Dim DS As New DataSet
        Dim objPivotTable As Excel.PivotTable
        Dim objField As Excel.PivotField
        '        Dim strSQL As String
        Dim strTitle As String
        Dim strDept As String

        ''Grab the department name.
        'If Not strClient = "(All)" Then
        '    strSQL = "SELECT FacilityName FROM Facilities WITH (NOLOCK) where FacilityCode = " & Left(strClient, strClient.Length - 2) + "'"
        '    Dim command As New SqlCommand(strSQL, _Connection)
        '    Dim adapter As New SqlDataAdapter(command)
        '    adapter.Fill(DS)
        '    strTitle = StrConv(DS.Tables(0).Rows(0).Item(0), VbStrConv.ProperCase)
        '    Select Case Replace(Right(strClient, 2), "'", "")
        '        Case "1"
        '            strDept = "Liability"
        '        Case "2"
        '            strDept = "Outpatient"
        '        Case "3"
        '            strDept = "Inpatient"
        '        Case "4"
        '            strDept = "Out of State"
        '        Case "6"
        '            strDept = "Charity"
        '        Case "8"
        '            strDept = "Special Project"
        '        Case "U"
        '            strDept = "Undocumented"
        '    End Select
        'Else
        '    strTitle = Me.ReportTitle
        '    strDept = "Rolled Up"
        'End If

        Dim xlApp = New Excel.Application


        Dim xlWorkBook As Excel.Workbook
        Dim xlWorkSheet As Excel.Worksheet
        Dim misValue As Object = System.Reflection.Missing.Value

        '        xlApp = New Excel.ApplicationClass
        xlWorkBook = xlApp.Workbooks.Add(misValue)
        xlWorkSheet = xlWorkBook.Sheets("sheet1")

        Dim Filename = "D:\AppointmentSchedule\Cytometer Schedule 2022-09-25 - 2022-10-16.xlsx"

        Dim xlWorkBooks As Excel.Workbooks = Nothing
        Dim xlWorkSheets As Excel.Sheets = Nothing
        Dim xlCells As Excel.Range = Nothing
        xlApp = New Excel.Application
        xlApp.DisplayAlerts = False
        xlWorkBooks = xlApp.Workbooks
        xlWorkBook = xlWorkBooks.Open(Filename)
        xlApp.Visible = True
        xlWorkSheets = xlWorkBook.Sheets

        Dim pt = xlWorkSheet.PivotTableWizard(Excel.XlPivotTableSourceType.xlDatabase, xlWorkSheet.Range("A1:D6"))

        Dim m_xlWS = xlWorkSheet

        objPivotTable = m_xlWS.PivotTableWizard
        With objPivotTable
            .PivotFields("Client").Orientation = Excel.XlPivotFieldOrientation.xlPageField
            .PivotFields("Assignment Date").Orientation = Excel.XlPivotFieldOrientation.xlRowField
            .PivotFields("Program").Orientation = Excel.XlPivotFieldOrientation.xlRowField

            .PivotFields("Account").Orientation = Excel.XlPivotFieldOrientation.xlDataField
            .PivotFields("Age").Orientation = Excel.XlPivotFieldOrientation.xlDataField

            .DataFields(1).Function = Excel.XlConsolidationFunction.xlCount
            .DataFields(2).Function = Excel.XlConsolidationFunction.xlAverage

            .PivotFields("Count of Account").Caption = "Number of Accounts"
            .PivotFields("Average of Age").NumberFormat = "0"
            .PivotFields("Average of Age").Caption = "Average Turnaround from Placement to Certification"

            .Format(Excel.XlPivotFormatType.xlReport1)
            .Application.Cells.Font.Size = 8

            .PivotFields("Client").CurrentPage = Replace(strClient, "'", "")

            .NullString = "0"
        End With

        '        m_xlPivotWS = m_xlWB.ActiveSheet
        '        With m_xlPivotWS
        '            If strClient = "(All)" Then
        '                .Name = "Rollup Pivot"
        '            Else
        '                .Name = Replace(strClient, "'", "") & " - Pivot Table"
        '            End If
        '            If Not _totals.ContainsKey(strDept) Then
        '                _totals.Add(strDept, New Integer(1) {0, 0})
        '            End If
        '            .Rows("1:11").Insert(Excel.XlInsertShiftDirection.xlShiftDown)
        '            'set the pivot page setup.
        '            Dim pagesetup As Excel.PageSetup = .PageSetup
        '            With pagesetup
        '                .PrintTitleRows = "$1:$12"
        '                .PrintTitleColumns = ""
        '                .RightHeader =
        '"&""Arial""&14Certification Turnaround Time Report by Placement Month" & Chr(10) & "&12" & strTitle & Chr(10) & strDept
        '                .LeftHeader = "&G"
        '                .LeftHeaderPicture.Filename = "C:\Inetpub\wwwroot\CHNWebPortal\Images\chn.pn g"
        '                .LeftHeaderPicture.Height = 43
        '                .LeftHeaderPicture.Width = 190
        '                .LeftFooter = Today.Date()
        '                .CenterFooter = "Confidential"
        '                .RightFooter = "Â©2009 Cardon Healthcare Network, Inc."
        '                .TopMargin = m_xlApp.InchesToPoints(0.5)
        '                .BottomMargin = m_xlApp.InchesToPoints(0.8)
        '                .HeaderMargin = m_xlApp.InchesToPoints(0.25)
        '                .FooterMargin = m_xlApp.InchesToPoints(0.25)
        '                .LeftMargin = m_xlApp.InchesToPoints(0.03)
        '                .RightMargin = m_xlApp.InchesToPoints(0.03)
        '                .CenterHorizontally = True
        '                .Orientation = XlPageOrientation.xlLandscape
        '            End With
        '        End With

        '        Dim temp() As Integer = _totals(strDept)
        '        temp(0) += objPivotTable.GetData("'Number of Accounts' 'Grand Total'")
        '        temp(1) += objPivotTable.GetData("'Average Turnaround from Placement to Certification' 'Grand Total'")
        '        _totals(strDept) = temp

        '        If Not objField Is Nothing Then
        '            System.Runtime.InteropServices.Marshal.ReleaseComO bject(objField)
        'objField = Nothing
        '        End If

        '        If Not objPivotTable Is Nothing Then
        '            System.Runtime.InteropServices.Marshal.ReleaseComO bject(objPivotTable)
        'objPivotTable = Nothing
        '        End If
    End Sub
    Public Sub CreatePivotTable2(tableName As String)

        Dim ExcelApp = New Excel.Application

        Dim awb = ExcelApp.ActiveWorkbook
        Dim aws = ExcelApp.ActiveSheet

        Dim targetSheet As Excel.Worksheet = ExcelApp.Sheets.Add
        Dim ptName As String = "MyPivotTable"

        'We'll assume the passed table name exists in the ActiveWorkbook
        targetSheet.PivotTableWizard(Excel.XlPivotTableSourceType.xlDatabase,
        tableName, targetSheet.Range("A5"))
        targetSheet.Select()

        Dim pt As Excel.PivotTable = targetSheet.PivotTables(1)

        'To be professional or merely resuable, the name could be passed as parameter
        With pt.PivotFields("Order Date")
            .Orientation = Excel.XlPivotFieldOrientation.xlRowField
            .Position = 1
        End With

        pt.AddDataField(pt.PivotFields("Order Total"), "Order Count",
        Excel.XlConsolidationFunction.xlCount)
        pt.AddDataField(pt.PivotFields("Order Total"), "Total for Date",
        Excel.XlConsolidationFunction.xlSum)

        '--OR--
        'AddPivotFields(pt, "Order Total", "Order Count", _
        '   Excel.XlConsolidationFunction.xlCount)
        'AddPivotFields(pt, "Order Total", "Total For Date", _
        '   Excel.XlConsolidationFunction.xlSum)

        Marshal.ReleaseComObject(pt)
        Marshal.ReleaseComObject(targetSheet)
    End Sub
    Public Sub CreateExcelSchedule()

        Dim xlApp As Excel.Application = Nothing
        Dim xlWorkBooks As Excel.Workbooks = Nothing
        Dim xlWorkBook As Excel.Workbook = Nothing
        Dim xlWorkSheet As Excel.Worksheet = Nothing
        Dim xlWorkSheets As Excel.Sheets = Nothing
        xlApp = New Excel.Application
        xlApp.DisplayAlerts = False
        xlWorkBooks = xlApp.Workbooks

        Dim Newfile = xlApp.NewWorkbook()

        Dim testspec = System.IO.Path.Combine(AppointmentSchedulePath, Filename)

        Dim cols = AppointmentScheduleTableAdapter.GetData.Columns

        Dim rows = (From row In AppointmentScheduleTableAdapter.GetData).ToList

        xlWorkBook = xlWorkBooks.Open(Filename)
        xlApp.Visible = False

        xlWorkSheets = xlWorkBook.Sheets


    End Sub

    Public Sub LoadExcelProtocol()

        Try
            Dim xlApp As Excel.Application = Nothing
            Dim xlWorkBooks As Excel.Workbooks = Nothing
            Dim xlWorkBook As Excel.Workbook = Nothing
            Dim xlWorkSheet As Excel.Worksheet = Nothing
            Dim xlWorkSheets As Excel.Sheets = Nothing
            xlApp = New Excel.Application
            xlApp.DisplayAlerts = False
            xlWorkBooks = xlApp.Workbooks
            xlWorkBook = xlWorkBooks.Open(Filename)
            xlApp.Visible = False

            xlWorkSheets = xlWorkBook.Sheets

            Dim RowsUsed As Integer = -1
            Dim ColsUsed As Integer = -1
            For x As Integer = 1 To xlWorkSheets.Count

                xlWorkSheet = CType(xlWorkSheets(x), Excel.Worksheet)

                Dim xlCells As Excel.Range = Nothing
                xlCells = xlWorkSheet.Cells

                Dim xlTempRange As Excel.Range =
                    xlCells.SpecialCells(Excel.XlCellType.xlCellTypeLastCell)

                RowsUsed = xlTempRange.Row
                ColsUsed = xlTempRange.Column


                '                mExcelDataTable = New DataTable("Excel Table")

                For cidx = 1 To ColsUsed
                    mExcelDataTable.Columns.Add()
                Next

                For I = 1 To RowsUsed - 1
                    Dim r As DataRow = mExcelDataTable.NewRow
                    For J = 1 To ColsUsed
                        r(J - 1) = xlWorkSheet.Cells(I, J).Value
                    Next J
                    mExcelDataTable.Rows.Add(r)
                Next I
                Runtime.InteropServices.Marshal.FinalReleaseComObject(xlTempRange)
                xlTempRange = Nothing

                Runtime.InteropServices.Marshal.FinalReleaseComObject(xlCells)
                xlCells = Nothing

                Exit For

                Runtime.InteropServices.Marshal.FinalReleaseComObject(xlWorkSheet)
                xlWorkSheet = Nothing

            Next

            xlWorkBook.Close()
            xlApp.UserControl = True
            xlApp.Quit()

        Catch ex As Exception

        End Try

    End Sub

End Class
