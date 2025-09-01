
Public Class PostFCSUploadReporting

    Private mNciUser As String
    Public ReadOnly Property NciUser() As String
        Get
            Return mNciUser
        End Get
    End Property

    Private mTargetPath As String
    Public Property TargetPath() As String
        Get
            Return mTargetPath
        End Get
        Set(ByVal value As String)
            mTargetPath = value
        End Set
    End Property

    Private mBackupPath As String
    Public Property BackupPath() As String
        Get
            Return mBackupPath
        End Get
        Set(ByVal value As String)
            mBackupPath = value
        End Set
    End Property

    Private mLocalPath As String
    Public Property LocalPath() As String
        Get
            Return mLocalPath
        End Get
        Set(ByVal value As String)
            mLocalPath = value
        End Set
    End Property

    Private mProcessThread As Threading.Thread
    Public Property ProcessThread As Threading.Thread
        Get
            Return mProcessThread
        End Get
        Set(ByVal value As Threading.Thread)
            mProcessThread = value
        End Set
    End Property

    Private Sub VerificationThread()

    End Sub

    Public Event VerificationThreadDoneEvent()

    Public Sub LaunchVerification()

        AddHandler VerificationThreadDoneEvent, AddressOf VerificationThreadDoneEventHandler
        ProcessThread = New Threading.Thread(New Threading.ThreadStart(AddressOf VerificationThread))
        ProcessThread.Name = "FileScan"
        ProcessThread.Start()

    End Sub

    Private Sub VerificationThreadDoneEventHandler()



    End Sub

    Public Function VerifyBackup() As Boolean

        VerifyBackup = False
        If (Not System.IO.Directory.Exists(BackupPath)) Then Exit Function

        Return FcsCompareRunsByChecksum.CompareRuns(New FCSRun(Me.LocalPath), New FCSRun(Me.BackupPath))

    End Function

    Public Sub New(user As String)

        mNciUser = user

    End Sub

End Class
