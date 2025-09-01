Public Class FcsFileInfo

    Private mFullFileSpec As String
    Public ReadOnly Property FullFileSpec() As String
        Get
            Return mFullFileSpec
        End Get
    End Property

    Private mFcsFileObj As FCS_File
    Public ReadOnly Property FcsFileObj() As FCS_File
        Get
            Return mFcsFileObj
        End Get
    End Property

    Private mValid As Boolean
    Public ReadOnly Property Valid() As Boolean
        Get
            Return mValid
        End Get
    End Property

    Public Sub New(filespec As String)

        Try
            mFullFileSpec = filespec
            mFcsFileObj = New FCS_File(filespec)
            mValid = mFcsFileObj.Valid
            If mValid Then ProcessFile()
        Catch ex As Exception
            mValid = False
        End Try

    End Sub

    Private Sub ProcessFile()

        mRunDate = Now()
        mBeginTime = mRunDate
        mTubeName = ""
        mSampleNumber = 0
        mParameterCount = 0
        mTubeNumber = 0
        If FcsFileObj.Valid Then
            If FcsFileObj.Header.ContainsKey("$DATE") Then mRunDate = FcsFileObj.Header("$DATE")
            If FcsFileObj.Header.ContainsKey("$BTIM") Then mBeginTime = FcsFileObj.Header("$BTIM")
            If FcsFileObj.Header.ContainsKey("TUBE NAME") Then mTubeName = FcsFileObj.Header("TUBE NAME")
            If FcsFileObj.Header.ContainsKey("$SMNO") Then
                If Not Integer.TryParse(FcsFileObj.Header("$SMNO"), mSampleNumber) Then
                    mSampleNumber = 0
                End If
            End If
            If FcsFileObj.Header.ContainsKey("$PAR") Then
                If Not Integer.TryParse(FcsFileObj.Header("$PAR"), mParameterCount) Then
                    mParameterCount = 0
                End If
            End If
        End If
        If mTubeName.ToString.Contains("_") Then
            Dim arr() = mTubeName.ToString.Split("_")
            Dim tmp = arr(arr.Length - 1)
            If Not Integer.TryParse(tmp, mTubeNumber) Then
                mTubeNumber = 0
            End If
        Else
            If Not Integer.TryParse(mTubeName, mTubeNumber) Then
                mTubeNumber = 0
            End If
        End If


    End Sub

    Private mRunDate = Nothing
    Public ReadOnly Property RunDate() As DateTime
        Get
            If mRunDate Is Nothing Then ProcessFile()
            Return mRunDate
        End Get
    End Property

    Private mBeginTime = Nothing
    Public ReadOnly Property BeginTime() As DateTime
        Get
            If mBeginTime Is Nothing Then ProcessFile()
            Return mBeginTime
        End Get
    End Property

    Private mTubeName = Nothing
    Public ReadOnly Property TubeName() As String
        Get
            If mTubeName Is Nothing Then ProcessFile()
            Return mTubeName
        End Get
    End Property

    Private mSampleNumber = Nothing
    Public ReadOnly Property SampleNumber() As Integer
        Get
            If mSampleNumber Is Nothing Then ProcessFile()
            Return mSampleNumber
        End Get
    End Property

    Private mParameterCount = Nothing
    Public ReadOnly Property ParameterCount() As Integer
        Get
            If mParameterCount Is Nothing Then ProcessFile()
            Return mParameterCount
        End Get
    End Property

    Private mTubeNumber As Integer
    Public Property TubeNumber() As Integer
        Get
            Return mTubeNumber
        End Get
        Set(value As Integer)
            mTubeNumber = value
        End Set
    End Property

End Class


