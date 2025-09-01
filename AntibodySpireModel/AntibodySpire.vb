Imports Spire.Xls

Public Class AntibodySpire

    Private mFileSpec As String = "George.xlsx"
    Public ReadOnly Property FileSpec() As String
        Get
            Return mFileSpec
        End Get
    End Property

    Private mFileType As String
    Public Property FileType() As String
        Get
            Return mFileType
        End Get
        Set(ByVal value As String)
            mFileType = value
        End Set
    End Property

    Public Sub New(spec As String)

        mFileSpec = spec
        mFileType = System.IO.Path.GetExtension(spec)

    End Sub

    Private mSpireDataTable = Nothing
    Public ReadOnly Property SpireDataTable() As DataTable
        Get
            If mSpireDataTable Is Nothing Then FillTableExcel()
            Return mSpireDataTable
        End Get
    End Property

    Private mErrorMessage As String = ""
    Public ReadOnly Property ErrorMessage() As String
        Get
            Return mErrorMessage
        End Get
    End Property

    Private mTableValid = Nothing
    Public ReadOnly Property TableValid() As Boolean
        Get
            If mTableValid Is Nothing Then FillTableExcel()
            Return mTableValid
        End Get
    End Property

    Public Sub FillTableExcel()

        Try
            mTableValid = False
            mSpireDataTable = New DataTable("XML Table")

            Dim workbook As New Workbook()

            workbook.LoadFromFile(FileSpec)

            Dim worksheet As Worksheet = workbook.Worksheets(0)

            Dim ExcelTable As DataTable = worksheet.ExportDataTable

            Dim headerflag = True

            mSpireDataTable = New DataTable("XML Table")

            For col_index = 0 To ExcelTable.Columns.Count - 1
                Dim newcol As DataColumn = New DataColumn
                newcol.ColumnName = ExcelTable.Columns(col_index).ColumnName
                mSpireDataTable.Columns.Add(newcol)
            Next

            For row_index = 0 To ExcelTable.Rows.Count - 1
                mSpireDataTable.Rows.Add()
                For col_index = 0 To ExcelTable.Columns.Count - 1
                    mSpireDataTable.Rows.Item(mSpireDataTable.Rows.Count - 1).Item(col_index) = ExcelTable.Rows.Item(row_index).ItemArray(col_index)
                    mTableValid = True
                Next
            Next

        Catch ex As Exception
            mErrorMessage = ex.Message
            mTableValid = False
        End Try

    End Sub

End Class
