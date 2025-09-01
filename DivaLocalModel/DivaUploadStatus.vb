Public Class DivaUploadStatus

    Private mDivaInfo As DivaXmlModel.DivaInfo
    Public ReadOnly Property DivaInfo() As DivaXmlModel.DivaInfo
        Get
            Return mDivaInfo
        End Get
    End Property

    Private mLocalPath As String
    Public ReadOnly Property LocalPath() As String
        Get
            Return mLocalPath
        End Get
    End Property

    Private mValidDivaUserFlag As Boolean = False
    Public ReadOnly Property ValidDivaUserFlag() As Boolean
        Get
            Return mValidDivaUserFlag
        End Get
    End Property

    Private mServerLocationList As List(Of String)
    Public ReadOnly Property ServerLocationList() As List(Of String)
        Get
            If mServerLocationList Is Nothing Then
                mServerLocationList = New List(Of String)
                If ValidDivaUserFlag Then mServerLocationList = DivaServerCheck.DivaServerPathList
            End If
            Return mServerLocationList
        End Get
    End Property

    Private mNIHUser As String
    Public ReadOnly Property NIHUser() As String
        Get
            Return mNIHUser
        End Get
    End Property

    Private mRxxxxx As String
    Public ReadOnly Property Rxxxxx() As String
        Get
            Return mRxxxxx
        End Get
    End Property

    Private mDivaServerCheck = Nothing
    Public ReadOnly Property DivaServerCheck() As DivaServerDatabase.DivaServerCheck
        Get
            If mDivaServerCheck Is Nothing Then mDivaServerCheck = New DivaServerDatabase.DivaServerCheck(NIHUser, Rxxxxx)
            Return mDivaServerCheck
        End Get
    End Property


    Public Sub New(path As String)

        mLocalPath = path
        If System.IO.Directory.Exists(mLocalPath) Then
            mDivaInfo = New DivaXmlModel.DivaInfo(mLocalPath)
            If mDivaInfo.Valid Then
                mValidDivaUserFlag = mDivaInfo.UserAssignedFlag
                mNIHUser = mDivaInfo.NciUser
                mRxxxxx = mDivaInfo.Rxxxxx
            End If
        End If

    End Sub

End Class
