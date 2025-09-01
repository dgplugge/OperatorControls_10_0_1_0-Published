Public Class DivaDVD

    Private mDVDRoot = Nothing
    Public ReadOnly Property DVDRoot() As String
        Get
            If mDVDRoot Is Nothing Then ScanDVDRoot()
            Return mDVDRoot
        End Get
    End Property

    Private Sub ScanDVDRoot()

        mDVDRoot = ""
        For Each drv In HelperClasses.Utility.LocalDrives
            Dim tst = String.Format("{0}DVD", drv)
            If System.IO.Directory.Exists(tst) Then mDVDRoot = tst
        Next

    End Sub

    Public Class RunInfo

        Private mPath As String
        Public ReadOnly Property Path() As String
            Get
                Return mPath
            End Get
        End Property

        Private mRunName As String
        Public ReadOnly Property RunName() As String
            Get
                Return mRunName
            End Get
        End Property

        Private mDVDSetName As String
        Public ReadOnly Property DVDSetName() As String
            Get
                Return mDVDSetName
            End Get
        End Property

        Private mRunSize As Integer
        Public ReadOnly Property RunSize As Integer
            Get
                Return mRunSize
            End Get
        End Property

        Public Sub New(path)

            mPath = path
            mRunName = System.IO.Path.GetFileNameWithoutExtension(path)
            mDVDSetName = System.IO.Path.GetFileNameWithoutExtension(System.IO.Path.GetDirectoryName(path))
            Dim dir As IO.DirectoryInfo = New IO.DirectoryInfo(path)

        End Sub

    End Class

    Private Sub ScanDVDSets()

        mDVDSets = New ArrayList
        If DVDRoot = "" Then Exit Sub
        For Each item In System.IO.Directory.GetDirectories(DVDRoot)
            mDVDSets.add(System.IO.Path.GetFileNameWithoutExtension(item))
        Next

    End Sub

    Private mDVDSets = Nothing
    Public ReadOnly Property DVDSets() As ArrayList
        Get
            If mDVDSets Is Nothing Then ScanDVDSets()
            Return mDVDSets
        End Get
    End Property

End Class
