Imports System.Data
Imports HelperClasses

Public Class FCSProtocol

    Private mFCSDataTable As DataTable
    Public Property FCSDataTable() As DataTable
        Get
            Return mFCSDataTable
        End Get
        Set(ByVal value As DataTable)
            mFCSDataTable = value
        End Set
    End Property

    Private mProtocolName As String
    Public Property ProtocolName() As String
        Get
            Return mProtocolName
        End Get
        Set(ByVal value As String)
            If value.Contains(".") Then value = value.Substring(0, value.IndexOf("."))
            mProtocolName = value
            mFullSpec = System.IO.Path.Combine(FullPath, String.Format("{0}.xml", ProtocolName))
        End Set
    End Property

    Private mFullPath As String
    Public Property FullPath() As String
        Get
            Return mFullPath
        End Get
        Set(ByVal value As String)
            mFullPath = value
        End Set
    End Property

    Private mFullSpec As String
    Public ReadOnly Property FullSpec() As String
        Get
            Return mFullSpec
        End Get
    End Property

    Private mComments As String
    Public Property Comments() As String
        Get
            Return mComments
        End Get
        Set(ByVal value As String)
            mComments = value
        End Set
    End Property

    Public Function Read_XML(ByVal filespec As String) As Boolean

        Dim ds As New DataSet

        FCSDataTable = New DataTable("XML Table")
        Read_XML = ds.ReadXml(filespec)
        If (Read_XML) Then
            FCSDataTable = ds.Tables.Item(0)
            If (ds.ExtendedProperties.ContainsValue("Comments")) Then
                Comments = ds.ExtendedProperties.Item("Comments")
            End If
        End If

    End Function

    Public Sub New(full As String)

        If System.IO.File.Exists(full) Then
            FullPath = System.IO.Path.GetDirectoryName(full)
            ProtocolName = System.IO.Path.GetFileNameWithoutExtension(full)
            mValid = Read_XML(FullSpec)
        End If

    End Sub

    Private mValid As Boolean = False
    Public ReadOnly Property Valid() As Boolean
        Get
            If (FCSDataTable Is Nothing) Then Return False
            Return (FCSDataTable.Columns.Count > 0)
        End Get
    End Property

    Public Sub Save_Table()

        Dim new_table As DataTable

        '        filepath = Path.Combine(me.Path, me.Me.ProtocolName + ".xml")
        If (Not Utility.Create_Tree(Me.FullPath)) Then MsgBox("Directory creation error - " + FullPath.ToString, MsgBoxStyle.Information)

        Try
            If (System.IO.File.Exists(FullSpec)) Then
                If (MsgBox("Overwrite " + ProtocolName, MsgBoxStyle.OkCancel) <> MsgBoxResult.Ok) Then Exit Sub
            End If
        Catch ex As Exception
            MsgBox("No access to " + Me.ProtocolName, MsgBoxStyle.OkCancel)
            Exit Sub
        End Try

        Dim SaveSet As New DataSet
        SaveSet.ExtendedProperties.Add("Comments", Me.Comments)

        FCSDataTable.AcceptChanges()
        new_table = FCSDataTable.Copy()
        SaveSet.Tables.Add(new_table)

        '        If (Not ObjImpersonate Is Nothing) Then ObjImpersonate.ImpersonateStart()
        Try
            SaveSet.WriteXml(Me.FullSpec, XmlWriteMode.WriteSchema)
        Catch ex As Exception
            MsgBox("Save Error - " + Me.ProtocolName, MsgBoxStyle.Information)
            Exit Sub
        End Try
        MsgBox("Protocol Saved - " + ProtocolName, MsgBoxStyle.Information)

    End Sub

End Class
