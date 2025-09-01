Imports System.Reflection.Emit
Imports CytometerScheduleDatabase
Imports SwiftExcel

Public Class CytometerScheduleExcel

    Private mFilename As String
    Public ReadOnly Property Filename() As String
        Get
            Return mFilename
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

        mFilename = String.Format("Cytometer Schedule {0} - {1}", mFirstDate.ToString("yyyy-MM-dd"), mLastDate.ToString("yyyy-MM-dd"))

        mFilename = String.Format("{0}.xlsx", mFilename)

    End Sub

    ' dgp rev 4/15/2011 Extracted DataTable
    Private mExcelDataTable = Nothing
    Public ReadOnly Property ExcelDataTable As DataTable
        Get
            '            If mExcelDataTable Is Nothing Then LoadExcelProtocol()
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

    Private mSheet = Nothing
    Public Property Sheet() As SwiftExcel.Sheet
        Get
            If mSheet Is Nothing Then NewSheet()
            Return mSheet
        End Get
        Set(ByVal value As SwiftExcel.Sheet)
            mSheet = value
        End Set
    End Property

    Private mExcelWriter = Nothing
    Public ReadOnly Property ExcelWriter() As SwiftExcel.ExcelWriter
        Get
            If mExcelWriter Is Nothing Then mExcelWriter = New SwiftExcel.ExcelWriter(FileSpec, Sheet)
            '            If mExcelWriter Is Nothing Then mExcelWriter = New SwiftExcel.ExcelWriter(FileSpec)
            Return mExcelWriter
        End Get
    End Property

    Private mFileSpec = Nothing
    Public ReadOnly Property FileSpec() As String
        Get
            If mFileSpec Is Nothing Then mFileSpec = System.IO.Path.Combine(AppointmentSchedulePath, Filename)
            Return mFileSpec
        End Get
    End Property

    Private mScheduleTable As List(Of List(Of String))
    Public Property ScheduleTable() As List(Of List(Of String))
        Get
            Return mScheduleTable
        End Get
        Set(ByVal value As List(Of List(Of String)))
            mScheduleTable = value
        End Set
    End Property

    Private Sub LoadTable()

        ScheduleTable = New List(Of List(Of String))

        Dim rows = (From row In AppointmentScheduleTableAdapter.GetDataByDates(FirstDate, LastDate)).ToList
        For Each row In rows
            Dim SingleRow = New List(Of String)
            For Each col In row.ItemArray
                SingleRow.Add(col)
            Next
            ScheduleTable.Add(New List(Of String))
            ScheduleTable(ScheduleTable.Count - 1).AddRange(SingleRow)
        Next


    End Sub

    Private Sub NewSheet()

        Sheet = New SwiftExcel.Sheet
        Sheet.Name = "Test"
        'Sheet.Name = String.Format("Cytometer Schedule {0}", Now.ToShortDateString)
        Sheet.ColumnsWidth = New List(Of Double)({30, 30, 30, 30, 30, 30, 30, 30})

    End Sub

    Public Sub CreatExcellFile()

        LoadTable()

        For colidx = 1 To ColumnNames.Count
            ExcelWriter.Write(ColumnNames(colidx - 1), colidx, 1)
        Next

        For RowIdx = 1 To ScheduleTable.Count
            For ColIdx = 1 To ScheduleTable(0).Count
                ExcelWriter.Write(ScheduleTable(RowIdx - 1)(ColIdx - 1), ColIdx, RowIdx + 1)
            Next
        Next

        ExcelWriter.Save()

    End Sub

End Class
