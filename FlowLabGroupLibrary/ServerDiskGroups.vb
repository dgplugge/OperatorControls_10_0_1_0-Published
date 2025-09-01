Public Class ServerDiskGroups

    Private Shared mFlowLabUsers = Nothing
    Public Shared ReadOnly Property FlowLabUsers() As ArrayList
        Get
            If mFlowLabUsers Is Nothing Then ScanDisks()
            Return mFlowLabUsers
        End Get
    End Property

    Private Shared Sub ScanDisks()

        mFlowLabUsers = New ArrayList
        For Each item In ServerConfigLibrary.ServerPaths.ServerUsersSpaceRootList
            For Each user In System.IO.Directory.GetDirectories(item)
                Dim name = System.IO.Path.GetFileNameWithoutExtension(user).ToLower
                If Not mFlowLabUsers.Contains(name) Then mFlowLabUsers.Add(name)
            Next
        Next

    End Sub

End Class
