Imports DivaArchiveDatabase

Public Class DivaArchiveLog

    Private mNihUser = Nothing
    Public ReadOnly Property NihUser() As String
        Get
            If mNihUser Is Nothing Then mNihUser = DivaXmlApi.NciUser
            Return mNihUser
        End Get
    End Property

    Private mRxxxxx = Nothing
    Public ReadOnly Property Rxxxxx() As String
        Get
            If mRxxxxx Is Nothing Then mRxxxxx = DivaXmlApi.Rxxxxx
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
    Public ReadOnly Property ArchiveDateTime() As DateTime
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

    Private mDivaXmlApi As DivaExperModel.DivaXmlApi
    Public Property DivaXmlApi() As DivaExperModel.DivaXmlApi
        Get
            Return mDivaXmlApi
        End Get
        Set(ByVal value As DivaExperModel.DivaXmlApi)
            mDivaXmlApi = value
        End Set
    End Property

    Private mNormalDate = Nothing
    Public ReadOnly Property NormalDate() As DateTime
        Get
            If mNormalDate Is Nothing Then mNormalDate = DivaXmlApi.NormExperDate
            Return mNormalDate
        End Get
    End Property

    Private mDateYYYYMMDD = Nothing
    Public ReadOnly Property DateYYYYMMDD As String
        Get
            If mDateYYYYMMDD Is Nothing Then mDateYYYYMMDD = Format(NormalDate, "yyyyMMdd")
            Return mDateYYYYMMDD
        End Get
    End Property

    Private mDateYYYY = Nothing
    Public ReadOnly Property DateYYYY As String
        Get
            If mDateYYYY Is Nothing Then mDateYYYY = Format(NormalDate, "yyyy")
            Return mDateYYYY
        End Get
    End Property

    Private mCytometer = Nothing
    Public ReadOnly Property Cytometer As String
        Get
            If mCytometer Is Nothing Then mCytometer = DivaXmlApi.SerialNumber
            Return mCytometer
        End Get
    End Property

    Private mRunNumber = Nothing
    Public ReadOnly Property RunNumber As Integer
        Get
            If mRunNumber Is Nothing Then mRunNumber = CInt(Rxxxxx.Substring(1, 5))
            Return mRunNumber
        End Get
    End Property


    Private SourceDivaExper As DivaExper
    Private TargetDivaExper As DivaExper
    Public Sub New(source As String, target As String)

        mSourcePath = source
        mServerPath = target
        DivaXmlApi = New DivaExperModel.DivaXmlApi(source)
        SourceDivaExper = New DivaExper(mSourcePath)
        TargetDivaExper = New DivaExper(mServerPath)
        mCheckSum = TargetDivaExper.Checksum
        If mCheckSum = SourceDivaExper.Checksum Then mSuccessful = True
        mFileCount = System.IO.Directory.GetFiles(ServerPath).Count
        mRunSize = 0
        For Each item In System.IO.Directory.GetFiles(SourcePath)
            mRunSize += New IO.FileInfo(item).Length / 1024 / 1024
        Next

    End Sub

    Private mDivaArchiveLogTableAdapter = Nothing
    Public ReadOnly Property DivaArchiveLogTableAdapter() As ArchiveDataSetTableAdapters.DivaArchiveLogTableAdapter
        Get
            If mDivaArchiveLogTableAdapter Is Nothing Then mDivaArchiveLogTableAdapter = New ArchiveDataSetTableAdapters.DivaArchiveLogTableAdapter
            Return mDivaArchiveLogTableAdapter
        End Get
    End Property


    Public Sub RecordUpload()

        Try
            DivaArchiveLogTableAdapter.Insert(ServerPath, NihUser, Rxxxxx, ArchiveDateTime, FileCount, Successful, CheckSum, RunSize, SourceMachine)

        Catch ex As Exception

        End Try


    End Sub
End Class
