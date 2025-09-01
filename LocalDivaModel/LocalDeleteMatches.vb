Public Class LocalDeleteMatches

    Private mLocalMatchList As List(Of String)
    Public ReadOnly Property LocalMatchList() As List(Of String)
        Get
            Return mLocalMatchList
        End Get
    End Property

    Public Sub New(lst As List(Of String))

        mLocalMatchList = lst

    End Sub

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

    Public Event DeleteErrorEvent(path As String)
    Public Event DeleteSuccessEvent(path As String)
    Public Event DeleteDoneEvent(flg As Boolean)

    Public Sub DeleteMatchList()

        For Each item In LocalMatchList
            If System.IO.Directory.Exists(item) Then
                Try
                    For Each fil In System.IO.Directory.GetFiles(item)
                        System.IO.File.Delete(fil)
                    Next
                    Dim delpath = item
                    While System.IO.Directory.GetFiles(delpath).Count = 0 And System.IO.Directory.GetDirectories(delpath).Count = 0
                        System.IO.Directory.Delete(delpath, True)
                        delpath = System.IO.Path.GetDirectoryName(delpath)
                    End While
                    mSuccessList.Add(item)
                    RaiseEvent DeleteSuccessEvent(item)
                Catch ex As Exception
                    mErrorList.Add(ex.Message)
                    mFailureList.Add(item)
                    RaiseEvent DeleteErrorEvent(item)
                End Try
            Else
                mErrorList.Add(String.Format("Path missing {0}", item))
                mFailureList.Add(item)
                RaiseEvent DeleteErrorEvent(String.Format("Missing {0}", item))
            End If
        Next
        RaiseEvent DeleteDoneEvent(mErrorList.Count = 0)

    End Sub

End Class
