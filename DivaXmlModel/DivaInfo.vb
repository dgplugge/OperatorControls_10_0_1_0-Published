Public Class DivaInfo

    Public ReadOnly Property UniquePath As String
        Get
            Return String.Format("{0}\{1}\{2}\{3}\{4}", SerialNumber, Year, DateYYYYMMDD, NciUser, Rxxxxx)
        End Get
    End Property

    Public ReadOnly Property DateYYYYMMDD As String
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

    Private mReadyFlag As Boolean
    Public Property ReadyFlag() As Boolean
        Get
            Return mReadyFlag
        End Get
        Set(value As Boolean)
            mReadyFlag = value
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

    Public Sub New(path As String)

        mLocalPath = path.Trim

        Try
            Dim tmp As DivaXmlApi = New DivaXmlApi(path.Trim)
            mUser = tmp.ExperName
            mSerialNumber = tmp.SerialNumber
            If tmp.AssignedNCIFlag Then mNciUser = tmp.NciUser
            mRxxxxx = tmp.Rxxxxx
            mRunNumber = ParseRunNum(mRxxxxx)
            mDivaDate = tmp.NormExperDate.ToString
            mValid = tmp.ValidDivaXml
        Catch ex As Exception
            mValid = False
        End Try
    End Sub

End Class

