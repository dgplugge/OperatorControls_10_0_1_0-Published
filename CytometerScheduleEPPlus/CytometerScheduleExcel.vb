Imports System.IO
Imports System.Reflection.Emit
Imports CytometerScheduleDatabase
Imports OfficeOpenXml

Public Class CytometerScheduleExcel

    Private mFilename As String = "George.xlsx"
    Public ReadOnly Property Filename() As String
        Get
            Return mFilename
        End Get
    End Property

    Private mStatus As List(Of String) = New List(Of String)
    Public ReadOnly Property Status() As List(Of String)
        Get
            Return mStatus
        End Get
    End Property


    Private mFirstDate As Date
    Public ReadOnly Property FirstDate() As Date
        Get
            Return mFirstDate
        End Get
    End Property

    Private mLastDate As Date
    Public ReadOnly Property LastDate() As Date
        Get
            Return mLastDate
        End Get
    End Property

    Public Sub New(fst As Date, lst As Date)

        mFirstDate = fst
        mLastDate = lst

        mFilename = String.Format("Cytometer Schedule {0} {1}", mFirstDate.ToString("yyyy-MM-dd"), mLastDate.ToString("yyyy-MM-dd"))
        mFilename = String.Format("{0}.xlsx", mFilename)

        mStatus.Add(String.Format("Filename: {0}", mFilename))

    End Sub

    Private mFilePath = Nothing
    Public ReadOnly Property FilePath() As String
        Get
            If mFilePath Is Nothing Then mFilePath = System.IO.Path.GetDirectoryName(FileSpec)
            Return mFilePath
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

    Private mColumnNames As List(Of String)
    Public ReadOnly Property ColumnNames() As List(Of String)
        Get
            If mColumnNames Is Nothing Then ExtractColumnNames()
            Return mColumnNames
        End Get
    End Property

    Private Sub ExtractColumnNames()

        mColumnNames = New List(Of String)
        For Each item In AppointmentScheduleTableAdapter.GetData.Columns
            mColumnNames.Add(item.ToString)
        Next

    End Sub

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

    Private mScheduleTable = Nothing
    Public ReadOnly Property ScheduleTable() As List(Of List(Of String))
        Get
            If mScheduleTable Is Nothing Then LoadTable()
            Return mScheduleTable
        End Get
    End Property

    Private Sub LoadTable()

        mScheduleTable = New List(Of List(Of String))

        Try
            Dim rows = (From row In AppointmentScheduleTableAdapter.GetDataByDates(FirstDate, LastDate)).ToList
            For Each row In rows
                Try
                    Dim SingleRow = New List(Of String)
                    For Each col In row.ItemArray
                        SingleRow.Add(col)
                    Next
                    mScheduleTable.Add(New List(Of String))
                    mScheduleTable(mScheduleTable.Count - 1).AddRange(SingleRow)
                Catch ex As Exception
                    mStatus.Add(String.Format("Load Error: {0}", ex.Message))

                End Try
            Next
            RowCnt = mScheduleTable.Count
            ColCnt = mScheduleTable(0).Count

            mStatus.Add(String.Format("Load Table: {0} rows, {1} cols", RowCnt, ColCnt))

        Catch ex As Exception
            mStatus.Add(String.Format("Load Error: {0}", ex.Message))

        End Try


    End Sub

    Private mExcelPackage = Nothing
    Public ReadOnly Property ExcelPackage() As ExcelPackage
        Get
            If mExcelPackage Is Nothing Then CreatePackage()
            Return mExcelPackage
        End Get
    End Property

    Private mScheduleSheet = Nothing
    Public ReadOnly Property ScheduleSheet() As ExcelWorksheet
        Get
            If mScheduleSheet Is Nothing Then FillScheduleSheet()
            Return mScheduleSheet
        End Get
    End Property
    Private Sub CreatePackage()

        Try
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial
            If System.IO.File.Exists(FileSpec) Then System.IO.File.Delete(FileSpec)
            mExcelPackage = New ExcelPackage(New FileInfo(FileSpec))
            FillScheduleSheet()
            mStatus.Add(String.Format("Create Package "))

        Catch ex As Exception
            mStatus.Add(String.Format("Package Error: {0}", ex.Message))

        End Try

    End Sub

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

    Private Sub FillScheduleSheet()

        Try
            mScheduleSheet = mExcelPackage.Workbook.Worksheets.Add("Schedule")
            For colidx = 1 To ColumnNames.Count
                mScheduleSheet.Cells(1, colidx).Value = ColumnNames(colidx - 1)
                '            If ColumnNames(colidx - 1).ToLower.Contains("date") Then ScheduleSheet.DataValidations.AddDateTimeValidation(colidx)
                'ScheduleSheet.Cells(1, colidx).AutoFitColumns(20, 50)
            Next

            For RowIdx = 1 To ScheduleTable.Count
                For ColIdx = 1 To ScheduleTable(0).Count
                    '                    If ColIdx = 3 Then mScheduleSheet.Cells(RowIdx + 1, ColIdx).Style.Numberformat.Format = "yyyy-mm-dd HH:mm"
                    mScheduleSheet.Cells(RowIdx + 1, ColIdx).Value = ScheduleTable(RowIdx - 1)(ColIdx - 1)
                Next
            Next

            For colidx = 1 To ColumnNames.Count
                'mScheduleSheet.Cells(1, colidx).Value = ColumnNames(colidx - 1)
                mScheduleSheet.Cells(1, colidx).AutoFitColumns(30, 100)
                mScheduleSheet.Cells(1, colidx).EntireColumn.Width = 30
            Next
            mScheduleSheet.Cells(1, 1, RowCnt, ColCnt).AutoFilter = True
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

End Class
