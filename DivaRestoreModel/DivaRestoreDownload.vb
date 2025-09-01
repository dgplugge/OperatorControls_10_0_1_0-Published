Imports System.IO

Public Class DivaRestoreDownload

    Private mServerSourcePath As String
    Public ReadOnly Property ServerSourcePath() As String
        Get
            Return mServerSourcePath
        End Get
    End Property

    Private mLocalTargetPath As String
    Public ReadOnly Property LocalTargetPath() As String
        Get
            Return mLocalTargetPath
        End Get
    End Property

    Private mSourceValid As Boolean
    Public ReadOnly Property SourceValid() As Boolean
        Get
            Return mSourceValid
        End Get
    End Property

    Private mAlreadyExists As Boolean
    Public ReadOnly Property AlreadyExists() As Boolean
        Get
            Return mAlreadyExists
        End Get
    End Property

    Public Sub New(src As String, targ As String)

        mServerSourcePath = src
        mLocalTargetPath = targ
        mSourceValid = System.IO.Directory.Exists(src)
        mAlreadyExists = System.IO.Directory.Exists(targ)

    End Sub

    Public Event TransferEvent(cnt As Long)
    Public Event TransferDoneEvent()

    Private mTransferFilesThread As Threading.Thread
    Public Property TransferFilesThread() As Threading.Thread
        Get
            Return mTransferFilesThread
        End Get
        Set(ByVal value As Threading.Thread)
            mTransferFilesThread = value
        End Set
    End Property
    ' dgp rev 8/31/2010 
    Public Sub LaunchTransferFiles()

        TransferFilesThread = New Threading.Thread(New Threading.ThreadStart(AddressOf TransferFiles))
        TransferFilesThread.Name = "Transfer Files"
        TransferFilesThread.Start()

    End Sub

    Private mTransferInfoList = Nothing
    Public ReadOnly Property TransferInfoList() As List(Of TransferInfo)
        Get
            If mTransferInfoList Is Nothing Then ProcessFiles()
            Return mTransferInfoList
        End Get
    End Property

    Public Class TransferInfo

        Private mServerSourceSpec As String
        Public ReadOnly Property ServerSourceSpec() As String
            Get
                Return mServerSourceSpec
            End Get
        End Property
        Private mLocalTargetSpec As String
        Public ReadOnly Property LocalTargetSpec() As String
            Get
                Return mLocalTargetSpec
            End Get
        End Property
        Private mFileName As String
        Public ReadOnly Property FileName() As String
            Get
                Return mFileName
            End Get
        End Property

        Public Sub New(sourcespec As String, targetpath As String)

            mServerSourceSpec = sourcespec
            mFileName = System.IO.Path.GetFileName(sourcespec)
            mLocalTargetSpec = System.IO.Path.Combine(targetpath, mFileName)

        End Sub

    End Class

    Private Sub ProcessFiles()

        mTransferInfoList = New List(Of TransferInfo)
        For Each item In System.IO.Directory.GetFiles(ServerSourcePath)
            Try
                mTransferInfoList.add(New TransferInfo(item, LocalTargetPath))
            Catch ex As Exception

            End Try
        Next

    End Sub

    Private mTransferLog As List(Of String)
    Public ReadOnly Property TransferLog() As List(Of String)
        Get
            Return mTransferLog
        End Get
    End Property

    Public Sub TransferFiles()

        mTransferLog = New List(Of String)
        If HelperClasses.Utility.Create_Tree(LocalTargetPath) Then
            For idx = 0 To TransferInfoList.Count - 1
                Try
                    System.IO.File.Copy(TransferInfoList(idx).ServerSourceSpec, TransferInfoList(idx).LocalTargetSpec, True)
                    mTransferLog.Add(TransferInfoList(idx).LocalTargetSpec)
                    RaiseEvent TransferEvent(idx)
                Catch ex As Exception
                    mTransferLog.Add(ex.Message)
                End Try
            Next
        End If
        RaiseEvent TransferDoneEvent()

    End Sub

End Class
