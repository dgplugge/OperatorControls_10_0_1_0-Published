Public Class DivaTime


    Public ReadOnly Property UniquePath As String
        Get
            Return String.Format("{0}\{1}\{2}\{3}\{4}", SerialNumber, Year, YYYYMMDD, NciUser, Rxxxxx)
        End Get
    End Property

    Public ReadOnly Property YYYYMMDD As String
        Get
            Return Format(DivaDate, "yyyyMMdd")
        End Get
    End Property

    Public ReadOnly Property Year As String
        Get
            Return Format(DivaDate, "yyyy")
        End Get
    End Property

    Private mSerialNumber As String = ""
    Public ReadOnly Property SerialNumber As String
        Get
            Return mSerialNumber
        End Get
    End Property

    Private mRxxxxx As String = ""
    Public ReadOnly Property Rxxxxx() As String
        Get
            Return mRxxxxx
        End Get
    End Property

    Private mRunNumber As Integer = 0
    Public ReadOnly Property RunNumber() As Integer
        Get
            Return mRunNumber
        End Get
    End Property

    Private mDivaDate = Nothing
    Public ReadOnly Property DivaDate() As Date
        Get
            Return mDivaDate
        End Get
    End Property

    Private mUser As String = ""
    Public ReadOnly Property User() As String
        Get
            Return mUser
        End Get
    End Property

    Private mNciUser As String = ""
    Public Property NciUser() As String
        Get
            Return mNciUser
        End Get
        Set(value As String)
            mNciUser = value
        End Set
    End Property

    Public ReadOnly Property UserAssignedFlag() As Boolean
        Get
            Return Not NciUser = ""
        End Get
    End Property

    Private mLocalPath As String = ""
    Public ReadOnly Property LocalPath() As String
        Get
            Return mLocalPath
        End Get
    End Property


    Private mValid As Boolean = False
    Public ReadOnly Property Valid() As String
        Get
            Return mValid
        End Get
    End Property

    Private Function ParseRunNum(runstr As String) As Integer

        ParseRunNum = 0
        Try
            If runstr.Substring(0, 1).ToLower = "r" Then
                Dim runnum = 0
                If Long.TryParse(runstr.Substring(1, runstr.Length - 1), runnum) Then
                    ParseRunNum = runnum
                End If
            End If

        Catch ex As Exception

        End Try

    End Function

    Private mFcsFileList = Nothing
    Public ReadOnly Property FcsFileList() As List(Of String)
        Get
            If mFcsFileList Is Nothing Then mFcsFileList = DivaXmlApi.FcsFileList
            Return mFcsFileList
        End Get
    End Property

    Private mDurationSeconds = Nothing
    Public ReadOnly Property DurationSeconds() As Long
        Get
            If mDurationSeconds Is Nothing Then
                mDurationSeconds = DateDiff(DateInterval.Second, StartTime, EndTime)
            End If
            Return mDurationSeconds
        End Get
    End Property


    Private mDivaTubeTimeInfoList = Nothing
    Public ReadOnly Property DivaTubeTimeInfoList() As List(Of DivaTubeTimeInfo)
        Get
            If mDivaTubeTimeInfoList Is Nothing Then
                mDivaTubeTimeInfoList = (From row In DivaXmlApi.DivaTubeTimeInfoList Where Not row.DurationSeconds = 0 Order By row.StartTime).ToList
            End If
            Return mDivaTubeTimeInfoList
        End Get
    End Property

    Private mDivaXmlApi As DivaXmlApi
    Public Property DivaXmlApi() As DivaXmlApi
        Get
            Return mDivaXmlApi
        End Get
        Set(ByVal value As DivaXmlApi)
            mDivaXmlApi = value
        End Set
    End Property

    Public Sub New(path As String)

        mLocalPath = path.Trim

        Try
            mDivaXmlApi = New DivaXmlApi(path.Trim)
            mUser = mDivaXmlApi.ExperName
            mSerialNumber = mDivaXmlApi.SerialNumber
            If mDivaXmlApi.AssignedNCIFlag Then mNciUser = mDivaXmlApi.NciUser
            mRxxxxx = mDivaXmlApi.Rxxxxx
            mRunNumber = ParseRunNum(mRxxxxx)
            mDivaDate = mDivaXmlApi.NormExperDate.ToString
            mValid = mDivaXmlApi.ValidDivaXml
        Catch ex As Exception
            mValid = False
        End Try
    End Sub

    Private mStartTime = Nothing
    Public ReadOnly Property StartTime() As DateTime
        Get
            If mStartTime Is Nothing Then
                mStartTime = DivaTubeTimeInfoList(0).StartTime
            End If
            Return mStartTime
        End Get
    End Property

    Private mEndTime = Nothing
    Public ReadOnly Property EndTime() As DateTime
        Get
            If mEndTime Is Nothing Then
                mEndTime = DivaTubeTimeInfoList(DivaTubeTimeInfoList.Count - 1).EndTime
            End If
            Return mEndTime
        End Get
    End Property

    ' DivaTubeTimeInfoList(DivaTubeTimeInfoList.Count - 1).EndTime

    Private mMinutes As Integer
    Public ReadOnly Property Minutes() As Integer
        Get
            Return mMinutes
        End Get
    End Property

    Private mHour As Integer
    Public ReadOnly Property Hour() As Integer
        Get
            Return mHour
        End Get
    End Property

    Private mHHMMFormat = Nothing
    Public ReadOnly Property HHMMFormat() As String
        Get
            If mHHMMFormat Is Nothing Then
                mHHMMFormat = String.Format("{0}!{1}", StartTime.Hour.ToString("D2"), StartTime.Minute.ToString("D2"))
            End If
            Return mHHMMFormat
        End Get
    End Property

End Class
