Imports Word = Microsoft.Office.Interop.Word
Imports Microsoft.Office
Imports System.Runtime.InteropServices
Imports System.Data
Imports System.Collections

Public Class WordTable

    ' dgp rev 4/15/2011 Extracted DataTable
    Private mWordDataTable As DataTable
    Public ReadOnly Property WordDataTable As DataTable
        Get
            Return mWordDataTable
        End Get
    End Property

    ' dgp rev 4/15/2011 read the new style .XML tables
    Public Function CreateDataSet() As Boolean

        CreateDataSet = False

        mWordDataTable = New DataTable("XML Table")

        Dim idx
        For idx = 1 To mHeader.Count
            mWordDataTable.Columns.Add()
        Next

        Dim index
        For index = 0 To mHeader.Count - 1
            '            mDT.Columns.Item(index).ColumnName = dgvExcel.Rows.Item(mHeaderRow).Cells.Item(cols(index)).formattedvalue.ToString
            If mHeader.Item(index) = "" Then mHeader.Item(index) = String.Format("Col {0}", index + 1)
            mWordDataTable.Columns.Item(index).ColumnName = mHeader.Item(index)
        Next

        Dim row_index
        Dim col_index
        For row_index = 1 To mRowArr.Count - 1
            Try
                mWordDataTable.Rows.Add()
                CreateDataSet = True
                For col_index = 0 To mHeader.Count - 1
                    Try
                        '                mDT.Rows.Item(mDT.Rows.Count - 1).Item(col_index) = dgvExcel.Rows.Item(mValidRows(row_index)).Cells.Item(cols(col_index)).formattedvalue.ToString
                        mWordDataTable.Rows.Item(mWordDataTable.Rows.Count - 1).Item(col_index) = mRowArr.Item(row_index)(col_index)
                    Catch ex As Exception

                    End Try
                Next
            Catch ex As Exception

            End Try
        Next

    End Function

    Private mRowArr As ArrayList
    Private mHeader As ArrayList

    ' dgp rev 4/15/2011 Extract Table from Word Document
    Public Function ExtractTable(ByVal path As String) As Boolean

        ExtractTable = False

        Dim ColArr As New ArrayList

        Dim row As Integer = 0
        Dim column As Integer = 0
        Dim wa As New Word.Application

        Dim doc As Word.Document
        Dim docTable As Word.Table
        Dim docRow As Word.Row
        Dim docCell As Word.Cell
        Try
            doc = wa.Documents.Open(path, [ReadOnly]:=True, Visible:=False, ConfirmConversions:=False)
        Catch ex As Exception

        End Try
        '        Dim dlvVersions As Microsoft.Office.Interop.Word.Document
        '       Dim ver = doc.DocumentLibraryVersions
        mRowArr = New ArrayList
        Dim CellText As String

        Try
            For Each docTable In doc.Tables
                For Each docRow In docTable.Rows
                    For Each docCell In docRow.Cells
                        'Somehow asign this cell to the correct position in the DataTable
                        CellText = docCell.Range.Text
                        ColArr.Add(CellText.Substring(0, CellText.Length - 2))
                        column += 1
                    Next
                    If mRowArr.Count = 0 Then
                        ExtractTable = True
                        mHeader = ColArr
                    End If
                    mRowArr.Add(ColArr)
                    ColArr = New ArrayList
                    row += 1
                Next
            Next

            doc.Close()
        Catch ex As Exception

        End Try
        If ExtractTable Then ExtractTable = CreateDataSet()

    End Function


End Class
