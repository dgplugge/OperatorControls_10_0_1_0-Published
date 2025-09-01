Public Class FullFcsRunsTable

    Private mFcsUser = Nothing
    Public ReadOnly Property FcsUser() As String
        Get
            If mFcsUser Is Nothing Then
                Dim parent = System.IO.Directory.GetParent(FcsRunPath)
                mFcsUser = parent.Name
            End If
            Return mFcsUser
        End Get
    End Property

    Private mCreationDate = Nothing
    Public ReadOnly Property CreationDate() As DateTime
        Get
            If mCreationDate Is Nothing Then mCreationDate = System.IO.Directory.GetCreationTime(FcsRunPath)
            Return mCreationDate
        End Get
    End Property

    Private mRxxxxx As String = ""
    Public ReadOnly Property Rxxxxx() As String
        Get
            Return mRxxxxx
        End Get
    End Property

    Private mFcsRunPath As String
    Public ReadOnly Property FcsRunPath() As String
        Get
            Return mFcsRunPath
        End Get
    End Property

    Private mFcsRunNumber As Integer = 0
    Public ReadOnly Property FcsRunNumber() As Integer
        Get
            Return mFcsRunNumber
        End Get
    End Property

    Private mRunDate As DateTime
    Public ReadOnly Property RunDate() As DateTime
        Get
            Return mRunDate
        End Get
    End Property

    Public Sub New(path As String)

        mFcsRunPath = path
        Try
            Dim namearr = System.IO.Path.GetFileNameWithoutExtension(path).Split("_")
            mRxxxxx = namearr(namearr.Length - 1)
            mFcsRunNumber = mRxxxxx.Substring(1, 5)
            If namearr.Length = 5 Then
                mRunDate = namearr(1)
            Else
                mRunDate = CreationDate
            End If
        Catch ex As Exception

        End Try

    End Sub

End Class
