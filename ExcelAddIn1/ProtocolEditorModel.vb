Imports Excel = Microsoft.Office.Interop.Excel
Imports Microsoft.Office
Imports System.Runtime.InteropServices
Imports System.Data
Imports System.Collections

Public Class ProtocolEditorModel

    Public Sub New(filename As String)

        mFilename = filename

    End Sub

    Public Sub New(dt As DataTable)

        mOriginalTable = dt

    End Sub

    '    Private mMyDataSet = Nothing
    '    Public ReadOnly Property MyDateSet() As DataSet
    '        Get
    '            If mMyDataSet Is Nothing Then LoadProtocol()
    '            Return mMyDataSet
    '        End Get
    '    End Property

    Private mFilename As String
    Public ReadOnly Property Filename() As String
        Get
            Return mFilename
        End Get
    End Property

    Public Sub LoadProtocol()

        If IO.File.Exists(Filename) Then

            If System.IO.Path.GetExtension(Filename).ToLower.Contains("doc") Then
                LoadWordProtocol()
            ElseIf System.IO.Path.GetExtension(Filename).ToLower.Contains("xls") Then
                LoadExcelProtocol()
            ElseIf System.IO.Path.GetExtension(Filename).ToLower.Contains("xml") Then
                LoadXmlProtocol()
            End If

            If OriginalTable IsNot Nothing Then
                Try
                    If OriginalTable.DataSet Is Nothing Then
                        If Not (OriginalTable.Columns(0).ColumnName.ToLower.Contains("tube")) And
                            Not (OriginalTable.Columns(0).ColumnName.ToLower.Contains("smno")) Then
                            Dim nc As New DataColumn
                            nc.ColumnName = "Tube"
                            nc.Caption = "Tube"
                            OriginalTable.Columns.Add(nc)
                            OriginalTable.Columns(OriginalTable.DataSet.Tables(0).Columns.Count - 1).SetOrdinal(0)
                            For ridx = 0 To OriginalTable.Rows.Count - 1
                                OriginalTable.Rows(ridx).Item(0) = String.Format("{0}", ridx + 1)
                            Next
                        End If
                    Else
                        If Not (OriginalTable.DataSet.Tables(0).Columns(0).ColumnName.ToLower.Contains("tube")) And
                            Not (OriginalTable.DataSet.Tables(0).Columns(0).ColumnName.ToLower.Contains("smno")) Then
                            Dim nc As New DataColumn
                            nc.ColumnName = "Tube"
                            nc.Caption = "Tube"
                            OriginalTable.DataSet.Tables(0).Columns.Add(nc)
                            OriginalTable.DataSet.Tables(0).Columns(OriginalTable.DataSet.Tables(0).Columns.Count - 1).SetOrdinal(0)
                            For ridx = 0 To OriginalTable.DataSet.Tables(0).Rows.Count - 1
                                OriginalTable.DataSet.Tables(0).Rows(ridx).Item(0) = String.Format("{0}", ridx + 1)
                            Next
                        End If
                    End If
                Catch ex As Exception

                End Try
            End If

        End If

    End Sub

    Private mWordTable As WordTable
    Public Property WordTable() As WordTable
        Get
            Return mWordTable
        End Get
        Set(ByVal value As WordTable)
            mWordTable = value
        End Set
    End Property

    Private mExcelTable As ExcelTable
    Public Property ExcelTable() As ExcelTable
        Get
            Return mExcelTable
        End Get
        Set(ByVal value As ExcelTable)
            mExcelTable = value
        End Set
    End Property

    Public Sub LoadWordProtocol()

        Try
            WordTable = New WordTable
            If WordTable.ExtractTable(Filename) Then
                '                mOriginalTable = New DataSet("WordTable")
                mOriginalTable = WordTable.WordDataTable
            End If
        Catch ex As Exception

        End Try

    End Sub

    Public Sub LoadExcelProtocol()

        Try
            ExcelTable = New ExcelTable(Filename)
            mOriginalTable = ExcelTable.ExcelDataTable
        Catch ex As Exception

        End Try

    End Sub

    Private mNewProtocol = Nothing
    Public ReadOnly Property NewProtocol() As DataTable
        Get
            If mNewProtocol Is Nothing Then
                mNewProtocol = New DataTable(Filename)
                Dim Cols As New ArrayList
                Dim idx

                For idx = 0 To 0
                    mNewProtocol.Columns.Add("#Cells")
                Next
                mOriginalTable = mNewProtocol

            End If
            Return mNewProtocol
        End Get
    End Property

    Private mOriginalTable As DataTable
    Public ReadOnly Property OriginalTable() As DataTable
        Get
            If mOriginalTable Is Nothing Then LoadProtocol()
            Return mOriginalTable
        End Get
    End Property

    Private mReorganizedTable = Nothing
    Public ReadOnly Property ReorganizedTable() As DataTable
        Get
            Return mReorganizedTable
        End Get
    End Property

    Public Sub Reorganize(StartRow As Object, StartColumn As Object, HeaderText As ArrayList)

        mReorganizedTable = New DataTable("Reorganize")
        '        If mMyDataSet.Tables.count = 1 Then mMyDataSet.Tables.Add(NewTable)

        For idx = 0 To HeaderText.Count - 1
            Dim nc As New DataColumn
            If (HeaderText.Item(idx) = "") Then HeaderText.Item(idx) = "#Column" + CStr(idx + 1)
            nc.ColumnName = HeaderText.Item(idx)
            nc.Caption = HeaderText.Item(idx)
            mReorganizedTable.Columns.Add(nc)
        Next

        Dim myRow As DataRow

        For ridx = StartRow + 1 To OriginalTable.Rows.Count - StartRow + 2
            Try
                myRow = mReorganizedTable.NewRow()
                For cidx = 0 To mReorganizedTable.Columns.Count - 1
                    myRow(cidx) = OriginalTable.Rows.Item(ridx).ItemArray(cidx + StartColumn)
                Next
                mReorganizedTable.Rows.Add(myRow)
            Catch ex As Exception

            End Try
        Next

    End Sub

    Private mXmlTable As XmlTable
    Public Property XmlTable() As XmlTable
        Get
            Return mXmlTable
        End Get
        Set(ByVal value As XmlTable)
            mXmlTable = value
        End Set
    End Property

    Private Sub LoadXmlProtocol()

        Try
            XmlTable = New XmlTable
            If XmlTable.Read_XML(Filename) Then
                '                mOriginalTable = XmlTable.XmlTable
                mOriginalTable = XmlTable.XmlTable
            End If
        Catch ex As Exception

        End Try

    End Sub

    Private mServerProtocol As ServerConfigLibrary.ServerProtocols
    Public Property ServerProtocol() As ServerConfigLibrary.ServerProtocols
        Get
            Return mServerProtocol
        End Get
        Set(ByVal value As ServerConfigLibrary.ServerProtocols)
            mServerProtocol = value
        End Set
    End Property

    ' dgp rev 7/26/07 Save the Protocol
    Public Sub Save_Table(ByVal filename As String)

        Dim new_table As DataTable

        Try
            If (System.IO.Directory.Exists(filename)) Then
                If (MsgBox("Overwrite " + filename, MsgBoxStyle.OkCancel) <> MsgBoxResult.Ok) Then Exit Sub
            End If
        Catch ex As Exception
            MsgBox("No access to " + filename, MsgBoxStyle.OkCancel)
            Exit Sub
        End Try

        Dim SaveSet As New DataSet

        If ReorganizedTable Is Nothing Then
            OriginalTable.AcceptChanges()
            new_table = OriginalTable.Copy()
        Else
            ReorganizedTable.AcceptChanges()
            new_table = ReorganizedTable.Copy()
        End If

        SaveSet.Tables.Add(new_table)

        '        If (Not ObjImpersonate Is Nothing) Then ObjImpersonate.ImpersonateStart()
        Try
            SaveSet.WriteXml(filename, XmlWriteMode.WriteSchema)
        Catch ex As Exception
            MsgBox("Save Error - " + filename, MsgBoxStyle.Information)
            Exit Sub
        End Try
        MsgBox("Protocol Saved - " + filename, MsgBoxStyle.Information)

    End Sub

End Class
