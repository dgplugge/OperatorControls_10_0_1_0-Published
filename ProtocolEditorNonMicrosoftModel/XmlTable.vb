Imports System.Data

Public Class XmlTable

    Private mXmlTable As DataTable
    Public Property XmlTable() As DataTable
        Get
            Return mXmlTable
        End Get
        Set(ByVal value As DataTable)
            mXmlTable = value
        End Set
    End Property

    ' dgp rev 3/16/06 read the new style .XML tables
    Public Function Read_XML(ByVal filespec As String) As Boolean

        Dim ds As New DataSet
        mXmlTable = New DataTable("XML Table")
        Read_XML = ds.ReadXml(filespec)
        If (Read_XML) Then
            mXmlTable = ds.Tables.Item(0)
        End If

    End Function

End Class
