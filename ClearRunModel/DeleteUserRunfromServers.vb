Imports HelperClasses

Public Class DeleteUserRunfromServers

    Public Sub New(user As String, run As String)

        mNihUser = user
        mRxxxxx = run

    End Sub

    Private mNihUser = Nothing
    Public ReadOnly Property NihUser() As String
        Get
            Return mNihUser
        End Get
    End Property

    Private mRxxxxx = Nothing
    Public ReadOnly Property Rxxxxx() As String
        Get
            Return mRxxxxx
        End Get
    End Property

    Private mDatabaseServerPathList As ClearRunDatabase.DatabaseServerPathList
    Public ReadOnly Property DatabaseServerPathList() As ClearRunDatabase.DatabaseServerPathList
        Get
            If mDatabaseServerPathList Is Nothing Then
                mDatabaseServerPathList = New ClearRunDatabase.DatabaseServerPathList(mNihUser, mRxxxxx)
            End If
            Return mDatabaseServerPathList
        End Get
    End Property
    Private Sub RetrieveServerPathList()

        mServerPathList = DatabaseServerPathList.ServerPathList

    End Sub

    Private mDeletedPathList = New List(Of String)
    Public ReadOnly Property DeletedPathList() As List(Of String)
        Get
            Return mDeletedPathList
        End Get
    End Property

    Private mServerPathList = Nothing
    Public ReadOnly Property ServerPathList() As List(Of String)
        Get
            If mServerPathList Is Nothing Then RetrieveServerPathList()
            Return mServerPathList
        End Get
    End Property

    Private mInitialCount As Integer
    Public ReadOnly Property InitialCount() As Integer
        Get
            mInitialCount = DatabaseServerPathList.ServerPathList.Count
            Return mInitialCount
        End Get
    End Property

    Private mDeleteUserRunfromDatabase As ClearRunDatabase.DeleteUserRunfromDatabase
    Public Property DeleteUserRunfromDatabase() As ClearRunDatabase.DeleteUserRunfromDatabase
        Get
            Return mDeleteUserRunfromDatabase
        End Get
        Set(ByVal value As ClearRunDatabase.DeleteUserRunfromDatabase)
            mDeleteUserRunfromDatabase = value
        End Set
    End Property

    Private mErrorMessage As String = ""
    Public ReadOnly Property ErrorMessage() As String
        Get
            Return mErrorMessage
        End Get
    End Property

    Private mErrorFlag As Boolean = False
    Public ReadOnly Property ErrorFlag() As Boolean
        Get
            Return mErrorFlag
        End Get
    End Property

    Private mRunAsAuth As HelperClasses.RunAs_Impersonator
    Public Property RunAsAuth() As HelperClasses.RunAs_Impersonator
        Get
            Return mRunAsAuth
        End Get
        Set(ByVal value As HelperClasses.RunAs_Impersonator)
            mRunAsAuth = value
        End Set
    End Property

    Public Function LaunchPathDeleteProcess(auth As HelperClasses.RunAs_Impersonator) As Integer

        RunAsAuth = auth
        RunAsAuth.ImpersonateStart()
        LaunchPathDeleteProcess = 0
        For Each item In ServerPathList
            Try
                If System.IO.Directory.Exists(item) Then
                    If Utility.DeleteTree(item) Then
                        mDeletedPathList.add(item)
                        If System.IO.Directory.Exists(item) Then
                            mErrorFlag = True
                            mErrorMessage = String.Format("{0} not deleted", item)
                        End If
                        LaunchPathDeleteProcess += 1
                    End If
                End If
            Catch ex As Exception
                mErrorMessage = ex.Message
                mErrorFlag = True
            End Try
        Next
        RunAsAuth.ImpersonateStop()

    End Function


    Public Function LaunchPathDeleteProcess() As Integer

        LaunchPathDeleteProcess = 0
        For Each item In ServerPathList
            Try
                If System.IO.Directory.Exists(item) Then
                    If Utility.DeleteTree(item) Then
                        mDeletedPathList.add(item)
                        If System.IO.Directory.Exists(item) Then
                            mErrorFlag = True
                            mErrorMessage = String.Format("{0} not deleted", item)
                        End If
                        LaunchPathDeleteProcess += 1
                    End If
                End If
            Catch ex As Exception
                mErrorMessage = ex.Message
                mErrorFlag = True
            End Try
        Next

    End Function


End Class
