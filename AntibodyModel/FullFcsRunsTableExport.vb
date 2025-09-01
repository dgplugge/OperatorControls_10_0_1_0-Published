
Imports System.IO
'Imports ExcelReportDatabase
Imports OfficeOpenXml

Public Class FullFcsRunsTableExport

    Private mFilename As String = "George.xlsx"
    Public Property Filename() As String
        Get
            Return mFilename
        End Get
        Set(value As String)
            mFilename = value
        End Set
    End Property

    Private mStatus As List(Of String) = New List(Of String)
    Public ReadOnly Property Status() As List(Of String)
        Get
            Return mStatus
        End Get
    End Property

    Private mAppointmentSchedulePath As String = "D:\DatabaseExport"
    Public Property AppointmentSchedulePath() As String
        Get
            Return mAppointmentSchedulePath
        End Get
        Set(ByVal value As String)
            mAppointmentSchedulePath = value
        End Set
    End Property


    Private mFileSpec = Nothing
    Public ReadOnly Property FileSpec() As String
        Get
            If mFileSpec Is Nothing Then
                mFileSpec = System.IO.Path.Combine(AppointmentSchedulePath, Filename)
                mStatus.Add(String.Format("Path: {0}", AppointmentSchedulePath))
            End If
            Return mFileSpec
        End Get
    End Property


    Private Sub CreatePackage()

        Try
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial
            If System.IO.File.Exists(FileSpec) Then System.IO.File.Delete(FileSpec)
            mExcelPackage = New ExcelPackage(New FileInfo(FileSpec))
            FillDatabaseSheet()
            mStatus.Add(String.Format("Create Package "))

        Catch ex As Exception
            mStatus.Add(String.Format("Package Error: {0}", ex.Message))

        End Try

    End Sub

    'Private mFullDivaTableTableAdapter = Nothing
    'Public ReadOnly Property FullDivaTableTableAdapter() As ExcelReportDatabase.DivaReportDataSetTableAdapters.FullDivaTableTableAdapter
    '    Get
    '        If mFullDivaTableTableAdapter Is Nothing Then mFullDivaTableTableAdapter = New ExcelReportDatabase.DivaReportDataSetTableAdapters.FullDivaTableTableAdapter
    '        Return mFullDivaTableTableAdapter
    '    End Get
    'End Property

    'Private mFullFcsRunsTableTableAdapter = Nothing
    'Public ReadOnly Property FullFcsRunsTableTableAdapter() As ExcelReportDatabase.DivaReportDataSetTableAdapters.FullFcsRunsTableTableAdapter
    '    Get
    '        If mFullFcsRunsTableTableAdapter Is Nothing Then mFullFcsRunsTableTableAdapter = New ExcelReportDatabase.DivaReportDataSetTableAdapters.FullFcsRunsTableTableAdapter
    '        Return mFullFcsRunsTableTableAdapter
    '    End Get
    'End Property


    Private mCurrentYear As String
    Public Property CurrentYear() As String
        Get
            Return mCurrentYear
        End Get
        Set(ByVal value As String)
            mCurrentYear = value
        End Set
    End Property

    Private Sub ExtractColumnNames()

        'mColumnNames = New List(Of String)
        'For Each item In FullFcsRunsTableTableAdapter.GetDataByFixed.Columns
        '    mColumnNames.Add(item.ToString)
        'Next

    End Sub


    Private mColumnNames As List(Of String)
    Public ReadOnly Property ColumnNames() As List(Of String)
        Get
            If mColumnNames Is Nothing Then ExtractColumnNames()
            Return mColumnNames
        End Get
    End Property

    Private mRowCnt As Integer
    Public Property RowCnt() As Integer
        Get
            Return mRowCnt
        End Get
        Set(ByVal value As Integer)
            mRowCnt = value
        End Set
    End Property

    Private mColCnt As Integer
    Public Property ColCnt() As Integer
        Get
            Return mColCnt
        End Get
        Set(ByVal value As Integer)
            mColCnt = value
        End Set
    End Property

    Private Sub LoadDataTable()

        'Try
        '    mDivaDataTable = New DivaReportDataSet.FullFcsRunsTableDataTable
        '    FullFcsRunsTableTableAdapter.FillByFixed(mDivaDataTable)

        'Catch ex As Exception
        '    mStatus.Add(String.Format("Load Data Error: {0}", ex.Message))
        'End Try
        'mStatus.Add(String.Format("Loading: {0} Rows {1} Cols", mDivaDataTable.Rows.Count, mDivaDataTable.Columns.Count))

    End Sub

    'Private mDivaDataTable As DivaReportDataSet.FullDivaTableDataTable
    'Public ReadOnly Property DivaDataTable() As DivaReportDataSet.FullDivaTableDataTable
    '    Get
    '        If mDivaDataTable Is Nothing Then LoadDataTable()
    '        Return mDivaDataTable
    '    End Get
    'End Property

    'Private mDivaDataTable As DivaReportDataSet.FullFcsRunsTableDataTable
    'Public ReadOnly Property DivaDataTable() As DivaReportDataSet.FullFcsRunsTableDataTable
    '    Get
    '        If mDivaDataTable Is Nothing Then LoadDataTable()
    '        Return mDivaDataTable
    '    End Get
    'End Property

    'Private Sub LoadTable()

    '    mExcelTable = New List(Of List(Of String))

    '    Try
    '        Dim rows = (From row In FullFcsRunsTableTableAdapter.GetDataByFixed()).ToList
    '        For Each row In rows
    '            Try
    '                Dim SingleRow = New List(Of String)
    '                For Each col In row.ItemArray
    '                    SingleRow.Add(col)
    '                Next
    '                mExcelTable.Add(New List(Of String))
    '                mExcelTable(mExcelTable.Count - 1).AddRange(SingleRow)
    '            Catch ex As Exception
    '                mStatus.Add(String.Format("Load Error: {0}", ex.Message))

    '            End Try
    '        Next
    '        RowCnt = mExcelTable.Count
    '        ColCnt = mExcelTable(0).Count

    '        mStatus.Add(String.Format("Load Table: {0} rows, {1} cols", RowCnt, ColCnt))

    '    Catch ex As Exception
    '        mStatus.Add(String.Format("Load Error: {0}", ex.Message))

    '    End Try

    'End Sub

    Private Sub LoadTable()

    End Sub

    Private mExcelTable = Nothing
    Public ReadOnly Property ExcelTable() As List(Of List(Of String))
        Get
            If mExcelTable Is Nothing Then LoadTable()
            Return mExcelTable
        End Get
    End Property

    Private Sub FillDatabaseSheet()

        Try
            mDatabaseWorkSheet = mExcelPackage.Workbook.Worksheets.Add("Schedule")
            For colidx = 1 To ColumnNames.Count
                mDatabaseWorkSheet.Cells(1, colidx).Value = ColumnNames(colidx - 1)
                '            If ColumnNames(colidx - 1).ToLower.Contains("date") Then ScheduleSheet.DataValidations.AddDateTimeValidation(colidx)
                'ScheduleSheet.Cells(1, colidx).AutoFitColumns(20, 50)
            Next

            For RowIdx = 1 To ExcelTable.Count
                For ColIdx = 1 To ExcelTable(0).Count
                    '                    If ColIdx = 3 Then mScheduleSheet.Cells(RowIdx + 1, ColIdx).Style.Numberformat.Format = "yyyy-mm-dd HH:mm"
                    mDatabaseWorkSheet.Cells(RowIdx + 1, ColIdx).Value = ExcelTable(RowIdx - 1)(ColIdx - 1)
                Next
            Next

            For colidx = 1 To ColumnNames.Count
                'mScheduleSheet.Cells(1, colidx).Value = ColumnNames(colidx - 1)
                mDatabaseWorkSheet.Cells(1, colidx).AutoFitColumns(30, 100)
                mDatabaseWorkSheet.Cells(1, colidx).EntireColumn.Width = 30
            Next
            mDatabaseWorkSheet.Cells(1, 1, RowCnt, ColCnt).AutoFilter = True
            mStatus.Add(String.Format("Save: {0} rows, {1} cols", RowCnt, ColCnt))

        Catch ex As Exception
            mStatus.Add(String.Format("Sheet Error: {0}", ex.Message))

        End Try

    End Sub

    Public Function Save() As Boolean

        Save = True
        Try
            ExcelPackage.Save()
            mStatus.Add(String.Format("Saved"))
            mStatus.Add(String.Format("Sheet Autofilter: {0} rows, {1} cols", RowCnt, ColCnt))

        Catch ex As Exception
            Save = False
            mStatus.Add(String.Format("Save Error: {0}", ex.Message))
        End Try

    End Function


    Private mExcelPackage = Nothing
    Public ReadOnly Property ExcelPackage() As OfficeOpenXml.ExcelPackage
        Get
            If mExcelPackage Is Nothing Then CreatePackage()
            Return mExcelPackage
        End Get
    End Property

    Private mDatabaseWorkSheet = Nothing

    Public Sub New(year As String)

        mCurrentYear = year

    End Sub

    Public ReadOnly Property DatabaseWorkSheet() As OfficeOpenXml.ExcelWorksheet
        Get
            If mDatabaseWorkSheet Is Nothing Then FillDatabaseSheet()
            Return mDatabaseWorkSheet
        End Get
    End Property

End Class
