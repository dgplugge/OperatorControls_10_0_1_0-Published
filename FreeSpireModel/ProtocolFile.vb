Imports Spire.Doc
Imports Spire.Doc.Documents
Imports Spire.Xls

Public Class ProtocolFile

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
            If mSpireDataTable Is Nothing Then FillTable()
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
            If mTableValid Is Nothing Then FillTable()
            Return mTableValid
        End Get
    End Property

    Public Sub FillTable()

        Select Case FileType
            Case ".xlsx"
                FillTableExcel()
            Case ".xls"
                FillTableExcel()
            Case ".xdocx"
                FillTableWord()
            Case ".doc"
                FillTableWord()
            Case Else
        End Select

    End Sub

    Private mTableExists = Nothing
    Public ReadOnly Property TableExistsFlag() As Boolean
        Get
            If mTableExists Is Nothing Then
                Try
                    mTableExists = False

                    Dim workbook As New Workbook()

                    workbook.LoadFromFile(FileSpec)

                    Dim document As New Document(FileSpec)

                    For Each sec In document.Sections
                        For Each tab As Table In sec.Tables
                            mTableExists = True
                            Exit For
                        Next
                    Next

                Catch ex As Exception
                    mErrorMessage = ex.Message
                    mTableExists = False
                End Try
            End If
            Return mTableExists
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

    Public Sub FillTableWord()

        Try
            mTableValid = False
            mSpireDataTable = New DataTable("XML Table")

            Dim document As New Document(FileSpec)

            For Each sec In document.Sections
                For Each tab As Table In sec.Tables

                    mSpireDataTable = New DataTable("XML Table")

                    For idx = 1 To tab.Rows(0).Cells.Count
                        mSpireDataTable.Columns.Add()
                    Next

                    Dim cols = New List(Of String)

                    For col_index = 0 To tab.Rows(0).Cells.Count - 1
                        Dim txt As String = ""
                        For Each par As Paragraph In tab.Rows(0).Cells(col_index).Paragraphs
                            txt = String.Format("{0}{1}", txt, par.Text)
                        Next
                        mSpireDataTable.Columns.Item(col_index).ColumnName = txt
                        mSpireDataTable.Columns(col_index).SetOrdinal(col_index)
                        cols.Add(txt)
                    Next

                    For row_index = 1 To tab.Rows.Count - 1
                        mSpireDataTable.Rows.Add()
                        For col_index = 0 To tab.Rows(row_index).Cells.Count - 1
                            Dim dat As String = ""
                            For Each par As Paragraph In tab.Rows(row_index).Cells(col_index).Paragraphs
                                dat = String.Format("{0}{1}", dat, par.Text)
                            Next
                            mSpireDataTable.Rows.Item(mSpireDataTable.Rows.Count - 1).Item(col_index) = dat
                            mTableValid = True
                        Next
                    Next
                Next
            Next

        Catch ex As Exception
            mErrorMessage = ex.Message
            mTableValid = False
        End Try

    End Sub


End Class
