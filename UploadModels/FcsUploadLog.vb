Imports UploadDatabase

Public Class FcsUploadLog

    Private mNihUser As String
    Public ReadOnly Property NihUser() As String
        Get
            Return mNihUser
        End Get
    End Property

    Private mRxxxxx As String
    Public ReadOnly Property Rxxxxx() As String
        Get
            Return mRxxxxx
        End Get
    End Property

    Private mServerPath As String
    Public ReadOnly Property ServerPath() As String
        Get
            Return mServerPath
        End Get
    End Property


    Private mUploadDateTime As DateTime = Now
    Public ReadOnly Property UploadDateTime() As DateTime
        Get
            Return mUploadDateTime
        End Get
    End Property

    Private mFileCount As Integer = 0
    Public ReadOnly Property FileCount() As Integer
        Get
            Return mFileCount
        End Get
    End Property

    Private mSuccessful As Boolean = False

    Public ReadOnly Property Successful() As Boolean
        Get
            Return mSuccessful
        End Get
    End Property

    Private mCheckSum As String
    Public ReadOnly Property CheckSum() As String
        Get
            Return mCheckSum
        End Get
    End Property

    Private mReservedPath As String
    Public Property ReservedPath() As String
        Get
            Return mReservedPath
        End Get
        Set(value As String)
            mReservedPath = value
        End Set
    End Property

    Private mRunSize As Integer
    Public ReadOnly Property RunSize() As Integer
        Get
            Return mRunSize
        End Get
    End Property

    Private mSourceMachine As String = Environment.MachineName
    Public ReadOnly Property SourceMachine() As String
        Get
            Return mSourceMachine
        End Get
    End Property

    Private mSourcePath As String
    Public ReadOnly Property SourcePath() As String
        Get
            Return mSourcePath
        End Get
    End Property

    Private mFcsVersionNumber As Double
    Public ReadOnly Property FcsVersionNumber() As Double
        Get
            Return mFcsVersionNumber
        End Get
    End Property

    Private SourceRun As FCSRun
    Private TargetRun As FCSRun
    Public Sub New(source As String, target As String)

        mSourcePath = source
        mServerPath = target
        Dim namearr = System.IO.Path.GetFileNameWithoutExtension(target).Split("_")
        mNihUser = namearr(namearr.Length - 2)
        mRxxxxx = namearr(namearr.Length - 1)
        SourceRun = New FCSRun(mSourcePath)
        TargetRun = New FCSRun(mServerPath)
        mCheckSum = TargetRun.ChkSum
        mFcsVersionNumber = Convert.ToDouble(SourceRun.FcsRunVersion.Substring(3, 3))
        If mCheckSum = SourceRun.ChkSum Then mSuccessful = True
        mFileCount = System.IO.Directory.GetFiles(ServerPath).Count
        mRunSize = 0
        For Each item In System.IO.Directory.GetFiles(SourcePath)
            mRunSize += New IO.FileInfo(item).Length / 1024 / 1024
        Next

    End Sub

    Private mFcsUploadLogTableAdapter = Nothing
    Public ReadOnly Property FcsUploadLogTableAdapter() As UploadDataSetTableAdapters.FcsUploadLogTableAdapter
        Get
            If mFcsUploadLogTableAdapter Is Nothing Then mFcsUploadLogTableAdapter = New UploadDataSetTableAdapters.FcsUploadLogTableAdapter
            Return mFcsUploadLogTableAdapter
        End Get
    End Property


    Public Sub RecordUpload()

        Try
            FcsUploadLogTableAdapter.InsertQueryWithVersion(ServerPath, NihUser, Rxxxxx, UploadDateTime, FileCount, Successful, CheckSum, ReservedPath, RunSize, SourceMachine, FcsVersionNumber)

        Catch ex As Exception

        End Try


    End Sub
End Class
