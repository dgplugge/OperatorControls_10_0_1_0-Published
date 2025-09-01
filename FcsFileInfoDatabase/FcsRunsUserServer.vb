Public Class FcsRunsUserServer

    Private mUsername As String
    Public ReadOnly Property Username() As String
        Get
            Return mUsername
        End Get
    End Property

    Private mServer As String
    Public ReadOnly Property Server() As String
        Get
            Return mServer
        End Get
    End Property

    Private Shared mFcsUploadLogTableAdapter = Nothing
    Public Shared ReadOnly Property FcsUploadLogTableAdapter() As FcsFileInfoDataSetTableAdapters.FcsUploadLogTableAdapter
        Get
            If mFcsUploadLogTableAdapter Is Nothing Then mFcsUploadLogTableAdapter = New FcsFileInfoDataSetTableAdapters.FcsUploadLogTableAdapter
            Return mFcsUploadLogTableAdapter
        End Get
    End Property

    Public Sub New(srvr As String, user As String)

        mServer = srvr
        mUsername = user

    End Sub

    Private mUniqueServerList As List(Of String)
    Public ReadOnly Property UniqueServerList() As List(Of String)
        Get
            If mUniqueServerList Is Nothing Then
                mUniqueServerList = (From row In FcsUploadLogTableAdapter.GetDataByUserOnly(Username) Select row.ServerPath.Trim.Split("\")(2) Distinct).ToList
            End If
            Return mUniqueServerList
        End Get
    End Property



    Private mServerPathList As List(Of String)
    Public ReadOnly Property ServerPathList() As List(Of String)
        Get
            If mServerPathList Is Nothing Then
                mServerPathList = (From row In FcsUploadLogTableAdapter.GetDataByServerUser(Server, Username) Select row.ServerPath.Trim).ToList
            End If
            Return mServerPathList
        End Get
    End Property

    Private mServerRunList = Nothing
    Public ReadOnly Property ServerRunList() As List(Of String)
        Get
            If mServerRunList Is Nothing Then
                mServerRunList = New List(Of String)
                For Each item In ServerPathList
                    mServerRunList.add(System.IO.Path.GetFileNameWithoutExtension(item))
                Next
            End If
            Return mServerRunList
        End Get
    End Property


End Class
