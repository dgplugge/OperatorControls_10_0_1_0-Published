Public Class ServerRunInfo

    Private mCurrentPath As String
    Public ReadOnly Property CurrentPath() As String
        Get
            Return mCurrentPath
        End Get
    End Property

    Public Sub New(path As String)

        If System.IO.Directory.Exists(path) Then mCurrentPath = path

    End Sub

    Private Shared Sub ScanAllServerRuns()

        mAllServerRuns = New ArrayList
        For Each root In FcsRunConfigModel.FcsRunConfig.ServerFcsRunList
            For Each user In System.IO.Directory.GetDirectories(root)
                For Each run In System.IO.Directory.GetDirectories(user)
                    mAllServerRuns.add(run)
                Next
            Next
        Next

    End Sub

    Public Class RunInfo
        'Fields
        Private mPathSpec As String
        Private mWriteDate As Date

        Private mParent As String
        Public ReadOnly Property Parent As String
            Get
                Return Me.mParent
            End Get
        End Property

        Private mFolder As String
        Public ReadOnly Property Folder As String
            Get
                Return mFolder
            End Get
        End Property

        Private mFilename As String
        Public ReadOnly Property Filename As String
            Get
                Return mFilename
            End Get
        End Property

        Private mExactDateText As String
        Public ReadOnly Property ExactDateText As String
            Get
                Return mExactDateText
            End Get
        End Property

        Private mNormDate As DateTime
        Public ReadOnly Property NormDate As DateTime
            Get
                Return mNormDate
            End Get
        End Property

        Private mExt As String
        Public ReadOnly Property Ext As String
            Get
                Return mExt
            End Get
        End Property

        Private mNewVal As String
        Public ReadOnly Property NewVal As String
            Get
                Return mNewVal
            End Get
        End Property

        Public Shared Function CalcNormDate(m_Date As String) As DateTime
            Dim m_NormDate As DateTime
            If (m_Date = "") Then Return ""
            Try
                m_NormDate = DateTime.Parse(m_Date)
            Catch ex As Exception
                If (DateTime.TryParse(m_Date, m_NormDate)) Then
                    Return m_NormDate
                End If
                Return ""
            End Try
            Return m_NormDate
        End Function

        'Constructor
        Public Sub New(ByVal path As String)
            mPathSpec = path
            mWriteDate = System.IO.File.GetLastWriteTime(path)
            mParent = System.IO.Path.GetDirectoryName(path)
            mFolder = System.IO.Path.GetFileNameWithoutExtension(Parent)
            mFilename = System.IO.Path.GetFileName(path)
            mExt = System.IO.Path.GetExtension(path)
            mNewVal = String.Format("{0}\{1}", mFolder, mFilename)
            Dim TestFile As FCS_Classes.FCS_File
            mValid = False
            mExactDateText = ""

            Dim Found = False
            For Each fil In System.IO.Directory.GetFiles(path)
                Try
                    TestFile = New FCS_Classes.FCS_File(fil)
                    If TestFile.Valid Then
                        Found = True
                        Exit For
                    End If
                Catch ex As Exception

                End Try
            Next
            If Found Then
                If TestFile.Header.ContainsKey("$DATE") Then
                    Try
                        mExactDateText = TestFile.Header("$DATE")
                        mNormDate = CalcNormDate(mExactDateText)
                        mValid = True
                    Catch ex As Exception

                    End Try
                End If
            End If

        End Sub

        Private mValid As Boolean
        Public ReadOnly Property Valid As Boolean
            Get
                Return Me.mValid
            End Get
        End Property

        'Properties
        Public ReadOnly Property PathSpec As String
            Get
                Return Me.mPathSpec
            End Get
        End Property

        Public ReadOnly Property WriteDate As Date
            Get
                Return Me.mWriteDate
            End Get
        End Property

    End Class

    Public Class DateComparer

        Implements IComparer

        Public Function Compare(ByVal x As Object, ByVal y As Object) As Integer Implements IComparer.Compare
            Return New CaseInsensitiveComparer().Compare(
                         CType(y, RunInfo).NormDate, CType(x, RunInfo).NormDate)
        End Function

    End Class

    Private Shared Sub ScanAllServerRunDates()

        mAllServerRunDates = New ArrayList
        mAllServerInvalidPaths = New ArrayList
        Dim Found = False
        For Each path In AllServerRuns
            Dim val = New RunInfo(path)
            If val.Valid Then
                mAllServerRunDates.add(val)
            Else
                mAllServerInvalidPaths.add(val)
            End If
        Next
        mAllServerRunDates.Sort(New DateComparer)

    End Sub

    Private Shared mAllServerRunDates = Nothing
    Public Shared ReadOnly Property AllServerRunDates() As ArrayList
        Get
            If mAllServerRunDates Is Nothing Then ScanAllServerRunDates()
            Return mAllServerRunDates
        End Get
    End Property

    Private Shared mAllServerInvalidPaths = Nothing
    Public Shared ReadOnly Property AllServerInvalidPaths() As ArrayList
        Get
            If mAllServerInvalidPaths Is Nothing Then ScanAllServerRunDates()
            Return mAllServerInvalidPaths
        End Get
    End Property

    Private Shared mAllServerRuns = Nothing
    Public Shared ReadOnly Property AllServerRuns() As ArrayList
        Get
            If mAllServerRuns Is Nothing Then ScanAllServerRuns()
            Return mAllServerRuns
        End Get
    End Property

End Class
