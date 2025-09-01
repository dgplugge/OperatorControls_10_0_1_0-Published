Public Class DivaRunList

    Public Class UniqueInfo

        Private mFolderName As String
        Public ReadOnly Property FolderName() As String
            Get
                Return mFolderName
            End Get
        End Property

        Private mFileName As String
        Public ReadOnly Property FileName() As String
            Get
                Return mFileName
            End Get
        End Property

        Private mFileDate As DateTime
        Public ReadOnly Property FileDate() As DateTime
            Get
                Return mFileDate
            End Get
        End Property

        Private mFullSpec As String
        Public ReadOnly Property FullSpec() As String
            Get
                Return mFullSpec
            End Get
        End Property

        Public Sub New(spec As String)

            mFullSpec = spec
            mFolderName = System.IO.Path.GetFileName(IO.Path.GetDirectoryName(spec))
            mFileName = System.IO.Path.GetFileName(spec)
            mFileDate = System.IO.File.GetLastWriteTime(spec)

        End Sub

        Public Overrides Function Equals(ByVal x As Object) As Boolean

            Dim otherMyObject As UniqueInfo = TryCast(x, UniqueInfo)
            If otherMyObject Is Nothing Then
                Return False
            Else
                Return Me.FileName = otherMyObject.FileName And Me.FolderName = otherMyObject.FolderName And Me.FileDate = otherMyObject.FileDate
            End If

        End Function
    End Class

    Public Class InfoComparer

        Implements IComparer

        Public Function Compare(ByVal x As Object, ByVal y As Object) As Integer Implements IComparer.Compare
            Return New CaseInsensitiveComparer().Compare(
                         CType(y, UniqueInfo).FileDate, CType(x, UniqueInfo).FileDate)
        End Function

    End Class

    Private mUniqueFileList = Nothing
    Public ReadOnly Property UniqueFileList() As ArrayList
        Get
            If mUniqueFileList Is Nothing Then CreateUniqueLists()
            Return mUniqueFileList
        End Get
    End Property

    Private mUniqueFullSpecList = Nothing
    Public ReadOnly Property UniqueFullSpecList() As ArrayList
        Get
            If mUniqueFullSpecList Is Nothing Then CreateUniqueLists()
            Return mUniqueFullSpecList
        End Get
    End Property

    Private mUniqueDateList = Nothing
    Public ReadOnly Property UniqueDateList() As ArrayList
        Get
            If mUniqueDateList Is Nothing Then CreateUniqueLists()
            Return mUniqueDateList
        End Get
    End Property

    Private Sub CreateUniqueLists()

        mUniqueFileList = New ArrayList
        mUniqueFolderList = New ArrayList
        mUniqueDateList = New ArrayList
        mUniqueFullSpecList = New ArrayList
        Dim item As UniqueInfo
        For Each item In UniqueInfoList
            mUniqueFileList.add(item.FileName)
            mUniqueFolderList.add(item.FolderName)
            mUniqueDateList.add(item.FileDate)
            mUniqueFullSpecList.add(item.FullSpec)
        Next

    End Sub

    Private mUniqueFolderList = Nothing
    Public ReadOnly Property UniqueFolderList() As ArrayList
        Get
            If mUniqueFolderList Is Nothing Then CreateUniqueLists()
            Return mUniqueFolderList
        End Get
    End Property

    Private mUniqueInfoList As ArrayList
    Public ReadOnly Property UniqueInfoList() As ArrayList
        Get
            Return mUniqueInfoList
        End Get
    End Property

    Private Shared mListSorter As ArrayList
    Public Shared Property ListSorter As ArrayList
        Get
            Return mListSorter
        End Get
        Set(value As ArrayList)
            mListSorter = value
            mListSorter.Sort(New InfoComparer)
        End Set
    End Property

    Public Sub New(lst As ArrayList)

        mUniqueInfoList = New ArrayList
        For Each item In lst

            Dim tmp = New UniqueInfo(item)
            If mUniqueInfoList.Contains(tmp) Then
                Dim info = mUniqueInfoList.IndexOf(tmp)
            Else
                mUniqueInfoList.Add(tmp)
            End If

        Next
        mUniqueInfoList.Sort(New InfoComparer)

    End Sub

End Class
