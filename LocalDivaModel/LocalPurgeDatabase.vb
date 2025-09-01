Public Class LocalPurgeDatabase

    Private mPurgePathList As List(Of String) = New List(Of String)
    Public ReadOnly Property PurgePathList() As List(Of String)
        Get
            Return mPurgePathList
        End Get
    End Property

    Public Sub New(lst As List(Of String))

        mPurgePathList = lst

    End Sub

    Private mLocalDivaInfoTableAdapter = Nothing
    Public ReadOnly Property LocalDivaInfoTableAdapter() As LocalDivaDatabase.LocalDivaDataSetTableAdapters.LocalDivaInfoTableAdapter
        Get
            If mLocalDivaInfoTableAdapter Is Nothing Then mLocalDivaInfoTableAdapter = New LocalDivaDatabase.LocalDivaDataSetTableAdapters.LocalDivaInfoTableAdapter
            Return mLocalDivaInfoTableAdapter
        End Get
    End Property

    Public Event PurgeErrorEvent(path As String)
    Public Event PurgeSuccessEvent(path As String)
    Public Event PurgeDoneEvent(flg As Boolean)

    Private mSuccessList As List(Of String) = New List(Of String)
    Public ReadOnly Property SuccessList() As List(Of String)
        Get
            Return mSuccessList
        End Get
    End Property


    Private mFailureList As List(Of String) = New List(Of String)
    Public ReadOnly Property FailureList() As List(Of String)
        Get
            Return mFailureList
        End Get
    End Property

    Private mErrorList As List(Of String) = New List(Of String)
    Public ReadOnly Property ErrorList() As List(Of String)
        Get
            Return mErrorList
        End Get
    End Property

    Public Sub PurgeList()

        For Each item In PurgePathList
            If Not System.IO.Directory.Exists(item) Then
                Try
                    LocalDivaInfoTableAdapter.DeleteQueryByPath(item)
                    mSuccessList.Add(item)
                    RaiseEvent PurgeSuccessEvent(item)
                Catch ex As Exception
                    mErrorList.Add(ex.Message)
                    mFailureList.Add(item)
                    RaiseEvent PurgeErrorEvent(item)
                End Try
            End If
        Next
        RaiseEvent PurgeDoneEvent(mErrorList.Count = 0)

    End Sub

End Class
