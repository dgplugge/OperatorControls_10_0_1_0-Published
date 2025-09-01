Public Class ServerDataStorage

    Private Shared mLocalDrives = Nothing
    Public Shared ReadOnly Property LocalDrives() As List(Of String)
        Get
            If mLocalDrives Is Nothing Then
                mLocalDrives = New List(Of String)
                For Each item In System.IO.DriveInfo.GetDrives
                    If item.DriveType = IO.DriveType.Fixed Then
                        mLocalDrives.Add(item.Name)
                    End If
                Next
            End If
            Return mLocalDrives
        End Get
    End Property

End Class
