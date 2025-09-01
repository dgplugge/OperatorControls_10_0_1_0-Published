Imports System.IO
Imports System.Text.RegularExpressions
Imports System.Threading
Imports CodeAnalysisDatabase

Public Class AdvancedSearch

    Private mFullCodeList As List(Of String)
    Public ReadOnly Property FullCodeList() As List(Of String)
        Get
            Return mFullCodeList
        End Get
    End Property


    Private mValid As Boolean = False
    Public ReadOnly Property Valid() As Boolean
        Get
            Return mValid
        End Get
    End Property

    Public Sub New(lst As List(Of String))

        mFullCodeList = lst

    End Sub

    Public Event FileSearchEvent(folder As String)
    Public Event FileSearchDoneEvent()
    Public Event FileScanEvent(folder As String)
    Public Event FileScanDoneEvent()
    Private objThread As Thread

    Public Sub ClearSearchResults()

        mCurrentResultsList = Nothing

    End Sub

    Private mCurrentSearchList = Nothing
    Public ReadOnly Property CurrentSearchList() As List(Of String)
        Get
            If CurrentResultsList IsNot Nothing Then
                mCurrentSearchList = CurrentResultsList
            Else
                mCurrentSearchList = FullCodeList
            End If
            Return mCurrentSearchList
        End Get
    End Property

    Private mLoadResultsFolderList As List(Of String)
    Public Property LoadResultsFolderList() As List(Of String)
        Get
            Return mLoadResultsFolderList
        End Get
        Set(ByVal value As List(Of String))
            mLoadResultsFolderList = value
        End Set
    End Property

    Private Sub FileSearch()

        Dim tmp = CurrentSearchList
        mCurrentResultsList = New List(Of String)
        For Each file In tmp
            If SearchText(file) Then
                mCurrentResultsList.Add(file)
                RaiseEvent FileSearchEvent(file)
            End If
        Next

    End Sub

    Private mUniqueList As UniqueListClass
    Public ReadOnly Property UniqueList() As UniqueListClass
        Get
            Return mUniqueList
        End Get
    End Property

    Private Sub StartFileSearch()

        FileSearch()
        RaiseEvent FileSearchDoneEvent()

    End Sub

    Private mApplicationOnly As Boolean = False
    Public Property ApplicationOnly() As Boolean
        Get
            Return mApplicationOnly
        End Get
        Set(ByVal value As Boolean)
            mApplicationOnly = value
        End Set
    End Property

    Private mWildFolderName As String = ""
    Public Property WildFolderName() As String
        Get
            Return mWildFolderName
        End Get
        Set(ByVal value As String)
            mWildFolderName = value
        End Set
    End Property

    Private mWildFolderFile As String = ""
    Public Property WildFolderFile() As String
        Get
            Return mWildFolderFile
        End Get
        Set(ByVal value As String)
            mWildFolderFile = value
        End Set
    End Property

    Private mWildParentName As String = ""
    Public Property WildParentName() As String
        Get
            Return mWildParentName
        End Get
        Set(ByVal value As String)
            mWildParentName = value
        End Set
    End Property

    Private mCurrentResultsList As List(Of String)
    Public ReadOnly Property CurrentResultsList() As List(Of String)
        Get
            Return mCurrentResultsList
        End Get
    End Property

    Private mWildFilename As String
    Public Property WildFilename() As String
        Get
            Return mWildFilename
        End Get
        Set(ByVal value As String)
            mWildFilename = value
        End Set
    End Property


    Private mSearchExpression As String
    Public Property SearchExpression() As String
        Get
            Return mSearchExpression
        End Get
        Set(ByVal value As String)
            mSearchExpression = value
        End Set
    End Property

    Private mAllText As String
    Public Property AllText() As String
        Get
            Return mAllText
        End Get
        Set(ByVal value As String)
            mAllText = value
        End Set
    End Property

    Private mSurroundingText As String
    Public Property SurroundingText() As String
        Get
            Return mSurroundingText
        End Get
        Set(ByVal value As String)
            mSurroundingText = value
        End Set
    End Property

    Public Function SearchText(filename As String) As Boolean

        Try
            Dim sr As StreamReader = New StreamReader(filename)
            AllText = sr.ReadToEnd()
            sr.Close()
            If RegExFlag Then
                '            SearchText = (Regex.IsMatch(alltext, SearchExpression, RegexOptions.IgnoreCase))
                SearchText = (Regex.IsMatch(AllText, SearchExpression, RegexOptions.IgnoreCase))
            Else
                SearchText = AllText.ToLower.Contains(SearchExpression.ToLower)
            End If


        Catch ex As Exception
            SearchText = False

        End Try

    End Function

    Public Sub LaunchFileSearch()

        objThread = New Thread(New ThreadStart(AddressOf StartFileSearch))
        objThread.Name = "Folder Scan"
        objThread.Start()

    End Sub

    Private mAfterDateFileList As List(Of String)
    Public ReadOnly Property AfterDateFileList() As List(Of String)
        Get
            Return mAfterDateFileList
        End Get
    End Property

    Private mAfterDateFileDateList As List(Of String)
    Public ReadOnly Property AfterDateFileDateList() As List(Of String)
        Get
            Return mAfterDateFileDateList
        End Get
    End Property

    Public Property RegExFlag As Boolean

End Class
