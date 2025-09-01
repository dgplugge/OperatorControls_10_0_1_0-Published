Imports Excel = Microsoft.Office.Interop.Excel
Imports Microsoft.Office
Imports System.Runtime.InteropServices
Imports System.Data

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


                mExcelDataTable = New DataTable("Excel Table")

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
