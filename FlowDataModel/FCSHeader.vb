Imports System.IO

Public Class FCSHeader

    Private mValid As Boolean = False
    Private mErrorMessage As String

    Private mFullSpec As String
    Public ReadOnly Property FullSpec As String
        Get
            Return mFullSpec
        End Get
    End Property
    Private mStreamReader As StreamReader
    Private mFixedHeaderSize As Integer = 59
    Private mFixedHeaderChar = Nothing
    Private mFixedHeaderString = Nothing

    Public ReadOnly Property FixedHeaderChar As Char()
        Get
            If mFixedHeaderChar Is Nothing Then ReadFixed()
            Return mFixedHeaderChar
        End Get
    End Property

    Public ReadOnly Property FixedHeaderString As String
        Get
            If mFixedHeaderString Is Nothing Then ReadFixed()
            Return mFixedHeaderString
        End Get
    End Property

    Private mKeepOpenFlag As Boolean = False

    Private mHeaderHash = Nothing
    Private mHeaderKeyOrder = Nothing

    Public ReadOnly Property HeaderHash As Hashtable
        Get
            If mHeaderHash Is Nothing Then
                mHeaderHash = New Hashtable
                mHeaderKeyOrder = New ArrayList
                Dim str_arr = HeaderText.Substring(1, HeaderText.Length - 2).Split(Separator)
                Dim idx As Int16
                For idx = 0 To str_arr.Length - 2 Step 2
                    If (mHeaderHash.ContainsKey(str_arr(idx))) Then
                        mHeaderHash.Item(str_arr(idx)) = str_arr(idx + 1)
                        mHeaderKeyOrder.Add(str_arr(idx))
                    Else
                        mHeaderHash.Add(str_arr(idx), str_arr(idx + 1))
                        mHeaderKeyOrder.Add(str_arr(idx))
                    End If
                Next
            End If
            Return mHeaderHash
        End Get
    End Property

    Private Function ReadFixed() As Boolean

        ReadFixed = True
        ' read fixed header area
        Dim tmp_Char(mFixedHeaderSize) As Char



        Try
            mStreamReader = New StreamReader(FullSpec)
            If (mStreamReader.ReadBlock(tmp_Char, 0, mFixedHeaderSize) = mFixedHeaderSize) Then
                mValid = True
            Else
                mErrorMessage = "Read Error - fixed header"
            End If
        Catch ex As Exception
        End Try
        If (Not mKeepOpenFlag) Then mStreamReader.Close()
        mFixedHeaderChar = tmp_Char
        Dim tmp_String As String = tmp_Char
        mFixedHeaderString = tmp_String

    End Function

    Private mPointers = Nothing
    Public ReadOnly Property Pointers As Integer()
        Get
            If mPointers Is Nothing Then
                Dim idx
                Dim val
                Dim offset As Int16 = 10
                ' read in the pointers
                Dim tmp(6) As Int32
                For idx = 1 To 4
                    val = Convert.ToInt32(FixedHeaderString.Substring(offset, 8))
                    tmp(idx) = val
                    offset += 8
                Next
                mPointers = tmp
            End If
            Return mPointers
        End Get
    End Property

    Private mHeaderText = Nothing
    Private mSeparator = Nothing
    Public ReadOnly Property Separator As Char
        Get
            Return mSeparator
        End Get
    End Property

    Private Sub ReadHeaderText()

        Dim parse_str As String
        Dim txt_len As Integer = Pointers(2) - Pointers(1) + 1
        Dim block_len As Integer = Pointers(2)

        Dim block(block_len) As Char

        Dim txt_Reader As New StreamReader(FullSpec)

        If (txt_Reader.ReadBlock(block, 0, block_len) = block_len) Then
            Dim tmp(txt_len) As Char
            Array.Copy(block, Pointers(1), tmp, 0, txt_len)
            parse_str = tmp
            mHeaderText = parse_str
            mSeparator = tmp(0)
        Else
            Return
        End If

        txt_Reader.Close()

    End Sub

    Public ReadOnly Property HeaderText As String
        Get
            If mHeaderText Is Nothing Then ReadHeaderText()
            Return mHeaderText
        End Get
    End Property

    Public ReadOnly Property IsFCS As Boolean
        Get
            '            Return FixedHeaderInfo(0).ToString.ToUpper = "F" And FixedHeaderInfo(1).ToString.ToUpper = "C" And FixedHeaderInfo(2).ToString.ToUpper = "S"
            Return FixedHeaderString.Substring(0, 3).ToString.ToUpper = "FCS"
        End Get
    End Property

    Private Sub GetHeader()

        mHeaderHash = New Hashtable
        If ReadFixed() Then
        Else
            mErrorMessage = String.Format("Reading error - {0}", FullSpec)
        End If

    End Sub

    Public Sub New(filespec As String)

        mFullSpec = filespec

    End Sub

End Class
