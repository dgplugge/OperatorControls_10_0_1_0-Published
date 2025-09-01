Imports System.IO

Public Class OneTimeMessages

    Private mLocalMessageFolder = Nothing
    Public ReadOnly Property LocalMessageFolder() As String
        Get
            If mLocalMessageFolder Is Nothing Then
                Dim LogPath = System.Environment.GetEnvironmentVariable("APPDATA")
                LogPath = System.IO.Path.Combine(LogPath, "Flow Control")
                mLocalMessageFolder = System.IO.Path.Combine(LogPath, "Messages")
            End If
            Return mLocalMessageFolder
        End Get
    End Property

    Private mRemoteMessageFolder = "\\NCI-01855598.nih.gov\Software\Messages"
    Public ReadOnly Property RemoteMessageFolder() As String
        Get
            Return mRemoteMessageFolder
        End Get
    End Property



    Private mNewMessageList = Nothing
    Public ReadOnly Property NewMessageList() As ArrayList
        Get
            If mNewMessageList Is Nothing Then
                mNewMessageList = New ArrayList
                For Each item In System.IO.Directory.GetFiles(RemoteMessageFolder)
                    Dim name = System.IO.Path.GetFileName(item)
                    Dim local = System.IO.Path.Combine(LocalMessageFolder, name)
                    If Not System.IO.File.Exists(local) Then mNewMessageList.add(item)
                Next
            End If
            Return mNewMessageList
        End Get
    End Property

    Private mCurrentIndex As Integer = 0
    Public ReadOnly Property CurrentIndex() As Integer
        Get
            Return mCurrentIndex
        End Get
    End Property

    Private mCurrentMessage As String
    Public ReadOnly Property CurrentMessage() As String
        Get
            mCurrentMessage = ""
            Try
                Dim filespec As String = RemoteMessageList(CurrentIndex)
                Dim sr As StreamReader = New StreamReader(filespec)
                mCurrentMessage = sr.ReadToEnd
                sr.Close()
            Catch ex As Exception

            End Try
            Return mCurrentMessage
        End Get
    End Property

    Public ReadOnly Property NewMessageFlag() As Boolean
        Get
            Return Not NewMessageList.Count = 0
        End Get
    End Property

    Private mLocalMessageList = Nothing
    Public ReadOnly Property LocalMessageList() As ArrayList
        Get
            If mLocalMessageList Is Nothing Then
                mLocalMessageList = New ArrayList
                If HelperClasses.Utility.Create_Tree(LocalMessageFolder) Then
                    For Each item In System.IO.Directory.GetFiles(LocalMessageFolder)
                        mLocalMessageList.add(item)
                    Next
                End If
            End If
            Return mLocalMessageList
        End Get
    End Property

    Private mRemoteMessageList = Nothing
    Public ReadOnly Property RemoteMessageList() As ArrayList
        Get
            If mRemoteMessageList Is Nothing Then
                mRemoteMessageList = New ArrayList
                If System.IO.Directory.Exists(RemoteMessageFolder) Then
                    For Each item In System.IO.Directory.GetFiles(RemoteMessageFolder)
                        mRemoteMessageList.add(item)
                    Next
                End If
            End If
            Return mRemoteMessageList
        End Get
    End Property

    Private mErrorMessage As String = ""
    Public ReadOnly Property ErrorMessage() As String
        Get
            Return mErrorMessage
        End Get
    End Property

    Public Function Accepted(messageId As String) As Boolean

        Accepted = False

        For idx = 0 To RemoteMessageList.Count - 1

            If RemoteMessageList(idx).Contains(messageId) Then

                mCurrentIndex = idx
                If MsgBox(CurrentMessage, MsgBoxStyle.OkCancel) = MsgBoxResult.Ok Then

                    Dim remote = RemoteMessageList(idx)
                    Dim name = System.IO.Path.GetFileName(remote)
                    Dim local = System.IO.Path.Combine(LocalMessageFolder, name)
                    Try
                        If HelperClasses.Utility.Create_Tree(LocalMessageFolder) Then
                            System.IO.File.Copy(remote, local, True)
                            Accepted = True
                        End If
                    Catch ex As Exception
                        mErrorMessage = ex.Message
                    End Try
                End If
            End If
        Next

    End Function

End Class
