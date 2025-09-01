Imports System.IO
Imports System.Text.RegularExpressions
Imports System.Xml

Public Class SearchFileInfo

    Private mSearchFileSpec As String
    Public ReadOnly Property SearchFileSpec() As String
        Get
            Return mSearchFileSpec
        End Get
    End Property

    Public Sub New(spec As String)

        mSearchFileSpec = spec

    End Sub

    Private mAllText As String
    Public ReadOnly Property AllText() As String
        Get
            Return mAllText
        End Get
    End Property

    Private mSurroundingText = Nothing
    Public ReadOnly Property SurroundingText() As String
        Get
            If mSurroundingText Is Nothing Then SearchText()
            Return mSurroundingText
        End Get
    End Property

    Private mRegExFlag As Boolean = True
    Public Property RegExFlag() As Boolean
        Get
            Return mRegExFlag
        End Get
        Set(ByVal value As Boolean)
            mRegExFlag = value
        End Set
    End Property

    Private mSearchExpression As String = ""
    Public Property SearchExpression() As String
        Get
            Return mSearchExpression
        End Get
        Set(ByVal value As String)
            mSearchExpression = value
        End Set
    End Property

    Private mBuffer As Integer = 50
    Public Property Buffer() As Integer
        Get
            Return mBuffer
        End Get
        Set(ByVal value As Integer)
            mBuffer = value
        End Set
    End Property

    Private Sub SearchText()
        Try
            Dim sr As StreamReader = New StreamReader(SearchFileSpec)
            mAllText = sr.ReadToEnd()
            sr.Close()
            Dim index = 0
            Dim found = ""
            If RegExFlag Then
                If (Regex.IsMatch(AllText, SearchExpression, RegexOptions.IgnoreCase)) Then
                    Dim Results = Regex.Match(AllText, SearchExpression, RegexOptions.IgnoreCase)
                    index = Results.Index
                    found = Results.Value
                End If
            Else
                If AllText.ToLower.Contains(SearchExpression.ToLower) Then
                    index = AllText.ToLower.IndexOf(SearchExpression.ToLower)
                    found = SearchExpression
                End If
            End If
            Dim start = index - Buffer
            If start < 0 Then start = 0
            Dim snipLength = Buffer * 2 + found.Length
            If snipLength + start > AllText.Length Then snipLength = AllText.Length - start
            mSurroundingText = AllText.Substring(start, snipLength)
        Catch ex As Exception

        End Try

    End Sub


End Class
