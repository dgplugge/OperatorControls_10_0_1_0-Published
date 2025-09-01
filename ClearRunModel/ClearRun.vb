Public Class ClearRun

    Private mClearRunDB As ClearRunDatabase.ClearRunDB
    Public Property ClearRunDB() As ClearRunDatabase.ClearRunDB
        Get
            Return mClearRunDB
        End Get
        Set(ByVal value As ClearRunDatabase.ClearRunDB)
            mClearRunDB = value
        End Set
    End Property

    Private mFullUserRunName As String
    Public ReadOnly Property FullUserRunName() As String
        Get
            Return mFullUserRunName
        End Get
    End Property

    Private mUsername As String
    Public ReadOnly Property Username() As String
        Get
            Return mUsername
        End Get
    End Property

    Private mRXXXXX As String
    Public ReadOnly Property RXXXXX() As String
        Get
            Return mRXXXXX
        End Get
    End Property

    Private mDistinctClearRunPathList As List(Of String)
    Public Property DistinctClearRunPathList() As List(Of String)
        Get
            Return mDistinctClearRunPathList
        End Get
        Set(ByVal value As List(Of String))
            mDistinctClearRunPathList = value
        End Set
    End Property

    Public Sub New(full As String)

        mFullUserRunName = full
        ClearRunDB = New ClearRunDatabase.ClearRunDB(full)
        ClearRunDB.GetRunList()
        mUsername = ClearRunDB.Username
        mRXXXXX = ClearRunDB.RXXXXX
        mDistinctClearRunPathList = ClearRunDB.FullClearRunList

    End Sub

    Public Sub ClearAllDataForRun()

        ' Delete files and folders

        For Each item In DistinctClearRunPathList
            Try
                System.IO.Directory.Delete(item, True)
            Catch ex As Exception

            End Try
        Next

        ' Remnove from Database
        ClearRunDB.RemoveFromDatabase(Username, RXXXXX)

    End Sub
End Class
