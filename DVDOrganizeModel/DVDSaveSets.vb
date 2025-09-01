Public Class DVDSaveSets

    'Private mXXX = Nothing
    'Public ReadOnly Property XXX() As String
    '    Get
    '        If mXXX Is Nothing Then mXXX = ""
    '        Return mXXX
    '    End Get
    'End Property

    Private mNewName As String
    Public ReadOnly Property NewName() As String
        Get
            Return mNewName
        End Get
    End Property

    Private mSaveSetNo As Integer = 0
    Public ReadOnly Property SaveSetNo() As Integer
        Get
            Return mSaveSetNo
        End Get
    End Property

    Private mTooBig As Boolean = False
    Public ReadOnly Property TooBig() As Boolean
        Get
            Return mTooBig
        End Get
    End Property

    Private mSaveSetName As String
    Public ReadOnly Property SaveSetName() As String
        Get
            Return mSaveSetName
        End Get
    End Property

    Private mRoot = Nothing
    Public ReadOnly Property Root() As String
        Get
            If mRoot Is Nothing Then mRoot = ""
            Return mRoot
        End Get
    End Property

    Private mRenameFlag As Boolean = True
    Public ReadOnly Property RenameFlag() As Boolean
        Get
            Return mRenameFlag
        End Get
    End Property

    Private mFileCnt As Integer = 0
    Public ReadOnly Property FileCnt() As Integer
        Get
            Return mFileCnt
        End Get
    End Property

    Private mExperSize As Integer = 0
    Public ReadOnly Property ExperSize() As Integer
        Get
            Return mExperSize
        End Get
    End Property

    Private mUniqueName As String
    Public ReadOnly Property UniqueName() As String
        Get
            Return mUniqueName
        End Get
    End Property

    Private mExperName As String
    Public ReadOnly Property ExperName() As String
        Get
            Return mExperName
        End Get
    End Property

    Private mExperDate As Date
    Public ReadOnly Property ExperDate() As Date
        Get
            Return mExperDate
        End Get
    End Property

    Private mMachine As String = "UNK"
    Public ReadOnly Property Machine() As String
        Get
            Return mMachine
        End Get
    End Property


    Private mCurrentPath As String
    Public ReadOnly Property CurrentPath() As String
        Get
            Return mCurrentPath
        End Get
    End Property

    Public Sub New(path As String, sz As Integer, unq As String, exp As String, ed As Date, mach As String)

        mCurrentPath = path
        mExperSize = sz
        mUniqueName = unq
        mExperName = exp
        mExperDate = ed
        mMachine = mach

    End Sub

End Class
