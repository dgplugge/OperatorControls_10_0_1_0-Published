Public Class RunTrackerInfo

    Private mFullSpec As String
    Public ReadOnly Property FullSpec() As String
        Get
            Return mFullSpec
        End Get
    End Property

    Private mFullName = Nothing
    Public ReadOnly Property FullName() As String
        Get
            If mFullName Is Nothing Then mFullName = System.IO.Path.GetFileNameWithoutExtension(FullSpec)
            Return mFullName
        End Get
    End Property

    Private Sub ParseRunNum()

        mRunNum = 0
        If FullNameParts.Count = 5 Then
            If RunName.Substring(0, 1).ToLower = "r" Then
                If Long.TryParse(RunName.Substring(1, 5), mRunNum) Then

                End If
            End If
        End If

    End Sub

    Private mRunNum = Nothing
    Public ReadOnly Property RunNum() As Integer
        Get
            If mRunNum Is Nothing Then ParseRunNum()
            Return mRunNum
        End Get
    End Property

    Private mRunName = Nothing
    Public ReadOnly Property RunName() As String
        Get
            If mRunName Is Nothing Then mRunName = ExtractRunFromFullName()
            Return mRunName
        End Get
    End Property

    Private mFullNameParts = Nothing
    Public ReadOnly Property FullNameParts() As String()
        Get
            If mFullNameParts Is Nothing Then mFullNameParts = FullName.ToString.Split("_")
            Return mFullNameParts
        End Get
    End Property

    Private mReservedFlag = Nothing
    Public ReadOnly Property ReservedFlag() As Boolean
        Get
            If mReservedFlag Is Nothing Then mReservedFlag = IsReserved()
            Return mReservedFlag
        End Get
    End Property

    Private Function IsReserved() As Boolean

        Dim text = FullNameParts(FullNameParts.Count - 2)
        text = FullNameParts(FullNameParts.Length - 2)
        IsReserved = text.ToLower = "reserved"

    End Function

    Private Function ExtractRunFromFullName() As String

        ExtractRunFromFullName = ""
        If FullNameParts.Count = 5 Then
            Try
                Dim run = FullNameParts(FullNameParts.Count - 1)
                run = FullNameParts(FullNameParts.Length - 1)
                If run.Length = 6 Then
                    If (run.ToString.Substring(0, 1).ToUpper = "R") Then
                        ExtractRunFromFullName = run
                    End If
                End If
            Catch ex As Exception

            End Try
        End If

    End Function
    Public Sub New(path As String)

        mFullSpec = path

    End Sub

End Class
