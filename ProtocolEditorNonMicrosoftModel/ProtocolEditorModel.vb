Public Class ProtocolEditorModel

    Public Sub New(dt As DataTable)

        mOriginalTable = dt

    End Sub

    Public Sub New(filename As String)

        mFilename = filename

    End Sub

    Private mFilename As String
    Public ReadOnly Property Filename() As String
        Get
            Return mFilename
        End Get
    End Property

    Private mOriginalTable As DataTable
    Public ReadOnly Property OriginalTable() As DataTable
        Get
            If mOriginalTable Is Nothing Then LoadProtocol()
            Return mOriginalTable
        End Get
    End Property

    Private Sub FormatProtocol()

        If OriginalTable IsNot Nothing Then
            Try
                'If OriginalTable.DataSet Is Nothing Then
                If Not (OriginalTable.Columns(0).ColumnName.ToLower.Contains("tube")) And
                        Not (OriginalTable.Columns(0).ColumnName.ToLower.Contains("smno")) Then
                    Dim nc As New DataColumn
                    nc.ColumnName = "Tube"
                    nc.Caption = "Tube"
                    OriginalTable.Columns.Add(nc)
                    OriginalTable.Columns(OriginalTable.Columns.Count - 1).SetOrdinal(0)
                    For ridx = 0 To OriginalTable.Rows.Count - 1
                        OriginalTable.Rows(ridx).Item(0) = String.Format("{0}", ridx + 1)
                    Next
                End If
                'Else
                '    If Not (OriginalTable.DataSet.Tables(0).Columns(0).ColumnName.ToLower.Contains("tube")) And
                '            Not (OriginalTable.DataSet.Tables(0).Columns(0).ColumnName.ToLower.Contains("smno")) Then
                '        Dim nc As New DataColumn
                '        nc.ColumnName = "Tube"
                '        nc.Caption = "Tube"
                '        OriginalTable.DataSet.Tables(0).Columns.Add(nc)
                '        OriginalTable.DataSet.Tables(0).Columns(OriginalTable.DataSet.Tables(0).Columns.Count - 1).SetOrdinal(0)
                '        For ridx = 0 To OriginalTable.DataSet.Tables(0).Rows.Count - 1
                '            OriginalTable.DataSet.Tables(0).Rows(ridx).Item(0) = String.Format("{0}", ridx + 1)
                '        Next
                '    End If
                'End If
            Catch ex As Exception

            End Try
        End If

    End Sub

    Private mFreeSpireFile As FreeSpireModel.ProtocolFile
    Public Property FreeSpireFile() As FreeSpireModel.ProtocolFile
        Get
            Return mFreeSpireFile
        End Get
        Set(ByVal value As FreeSpireModel.ProtocolFile)
            mFreeSpireFile = value
        End Set
    End Property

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
                mOriginalTable = XmlTable.XmlTable.DataSet.Tables(0)
            End If
        Catch ex As Exception

        End Try

    End Sub

    Private mReorganizedTable = Nothing
    Public ReadOnly Property ReorganizedTable() As DataTable
        Get
            Return mReorganizedTable
        End Get
    End Property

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

    Public Sub LoadProtocol()

        If IO.File.Exists(Filename) Then

            If System.IO.Path.GetExtension(Filename).ToLower.Contains("doc") Then
                FreeSpireFile = New FreeSpireModel.ProtocolFile(Filename)
                mOriginalTable = FreeSpireFile.SpireDataTable
            ElseIf System.IO.Path.GetExtension(Filename).ToLower.Contains("xls") Then
                FreeSpireFile = New FreeSpireModel.ProtocolFile(Filename)
                mOriginalTable = FreeSpireFile.SpireDataTable
            ElseIf System.IO.Path.GetExtension(Filename).ToLower.Contains("xml") Then
                LoadXmlProtocol()
            End If

            FormatProtocol()

        End If

    End Sub


End Class
