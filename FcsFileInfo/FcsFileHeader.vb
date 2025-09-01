Imports System.IO
Imports System.Text.RegularExpressions

Public Class FcsFileHeader

    Private mFullFileSpec As String
    Public ReadOnly Property FullFileSpec() As String
        Get
            Return mFullFileSpec
        End Get
    End Property

    Public Sub New(file As String)

        mFullFileSpec = file

    End Sub

    Private mFcsFilePrefix = Nothing
    Public ReadOnly Property FcsFilePrefix() As FcsFilePrefix
        Get
            If mFcsFilePrefix Is Nothing Then mFcsFilePrefix = New FcsFilePrefix(FullFileSpec)
            Return mFcsFilePrefix
        End Get
    End Property

    ' Text Block as character array
    Private m_textblock As Char()
    Public Property Text_Block() As Char()
        Get
            Return m_textblock
        End Get
        Set(ByVal Value As Char())
            m_textblock = Value
        End Set
    End Property

    ' Separator character
    Private m_separator As Char
    Public Property Separator() As Char
        Get
            Return m_separator
        End Get
        Set(ByVal value As Char)
            m_separator = value
        End Set
    End Property

    ' has table information
    Private m_table_flag = Nothing
    Public ReadOnly Property Table_Flag() As Boolean
        Get
            If (m_table_flag Is Nothing) Then Read_Header()
            Return m_table_flag
        End Get
    End Property

    Private mProtOrder As ArrayList
    Public ReadOnly Property ProtocolOrder() As ArrayList
        Get
            Return mProtOrder
        End Get
    End Property

    ' Text Header as broken into hash

    Private mStatusMessage As String
    Public ReadOnly Property StatusMessage
        Get
            Return mStatusMessage
        End Get
    End Property

    Private mValidHeader As Boolean
    Public ReadOnly Property ValidHeader
        Get
            Return mValidHeader
        End Get
    End Property

    Private m_header = Nothing
    Public ReadOnly Property Header As Hashtable
        Get
            If m_header Is Nothing Then Read_Header()
            Return m_header
        End Get
    End Property

    Private Sub Read_Header()

        Dim parse_str As String
        Dim str_arr() As String
        Dim header_hash As New Hashtable
        Dim txt_len As Integer = FcsFilePrefix.PointerList(1) - FcsFilePrefix.PointerList(0) + 1
        Dim block_len As Integer = FcsFilePrefix.PointerList(1)

        Dim block(block_len) As Char

        Dim txt_Reader As New StreamReader(FullFileSpec)

        If (txt_Reader.ReadBlock(block, 0, block_len) = block_len) Then
            ReDim m_textblock(txt_len)
            Array.Copy(block, FcsFilePrefix.PointerList(0), m_textblock, 0, txt_len)
            parse_str = m_textblock
            m_separator = m_textblock(0)
            m_table_flag = Regex.IsMatch(m_textblock, m_separator + "#")
            mProtOrder = New ArrayList
            If (m_table_flag) Then
                Dim info As System.Text.RegularExpressions.MatchCollection
                If m_separator = "\"c Then
                    info = Regex.Matches(m_textblock, "\\(#.+?)\\")
                Else
                    info = Regex.Matches(m_textblock, m_separator + "(#.+?)" + m_separator)
                End If
                Dim item
                For Each item In info
                    Try
                        mProtOrder.Add(item.ToString.Substring(1, item.ToString.Length - 2))
                    Catch ex As Exception
                    End Try
                Next
            End If
            str_arr = parse_str.Substring(1, txt_len - 2).Split(m_separator)
            Dim idx As Int16
            For idx = 0 To str_arr.Length - 2 Step 2
                If (header_hash.ContainsKey(str_arr(idx))) Then
                    header_hash.Item(str_arr(idx)) = str_arr(idx + 1)
                Else
                    If str_arr(idx) = "$TOT" Then
                        Dim info = str_arr(idx + 1)
                    End If
                    header_hash.Add(str_arr(idx), str_arr(idx + 1))
                End If
            Next
            m_header = header_hash
        Else
            mValidHeader = False
            mStatusMessage = "Read Error - Text Header"
            m_header = New Hashtable
            Return
        End If

        txt_Reader.Close()

    End Sub


End Class
