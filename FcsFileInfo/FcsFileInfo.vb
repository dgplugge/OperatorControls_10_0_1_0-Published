Imports System.IO

Public Class FcsFileInfo

    Private mFullFileSpec As String
    Public ReadOnly Property FullFileSpec() As String
        Get
            Return mFullFileSpec
        End Get
    End Property

    Private mFcsFilePrefix = Nothing
    Public ReadOnly Property FcsFilePrefix() As FcsFilePrefix
        Get
            If mFcsFilePrefix Is Nothing Then mFcsFilePrefix = New FcsFilePrefix(FullFileSpec)
            Return mFcsFilePrefix
        End Get
    End Property

    Private mFcsFileHeader = Nothing
    Public ReadOnly Property FcsFileHeader() As FcsFileHeader
        Get
            If mFcsFileHeader Is Nothing Then mFcsFileHeader = New FcsFileHeader(FullFileSpec)
            Return mFcsFileHeader
        End Get
    End Property

    Private mValidFCSFlag = Nothing
    Public ReadOnly Property ValidFCSFlag() As Boolean
        Get
            If mValidFCSFlag Is Nothing Then mValidFCSFlag = FcsFilePrefix.ValidFCSFlag
            Return mValidFCSFlag
        End Get
    End Property

    Private mBeginTime = Nothing
    Public ReadOnly Property BeginTime() As DateTime
        Get
            If mBeginTime Is Nothing Then GetDateTime()
            Return mBeginTime
        End Get
    End Property

    Private mEndTime = Nothing
    Public ReadOnly Property EndTime() As DateTime
        Get
            If mEndTime Is Nothing Then GetDateTime()
            Return mEndTime
        End Get
    End Property

    Private Sub GetDateTime()

        mBeginTime = Now
        mEndTime = Now
        If FcsFilePrefix.ValidFCSFlag Then
            If FcsFileHeader.Header.ContainsKey("$BTIM") Then mBeginTime = DateTime.Parse(String.Format("{0} {1}", FcsFileHeader.Header("$DATE"), FcsFileHeader.Header("$BTIM")))
            If FcsFileHeader.Header.ContainsKey("$ETIM") Then mEndTime = DateTime.Parse(String.Format("{0} {1}", FcsFileHeader.Header("$DATE"), FcsFileHeader.Header("$ETIM")))
        End If

    End Sub

    Public Sub New(file As String)

        mFullFileSpec = file

    End Sub

End Class
