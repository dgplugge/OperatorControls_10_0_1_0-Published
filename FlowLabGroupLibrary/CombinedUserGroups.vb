Public Class CombinedUserGroups

    Private Shared mFlowLabUsers = Nothing
    Public Shared ReadOnly Property FlowLabUsers() As ArrayList
        Get
            If mFlowLabUsers Is Nothing Then ScanAllGroups()
            Return mFlowLabUsers
        End Get
    End Property

    Private Shared Sub ScanAllGroups()

        mFlowLabUsers = New ArrayList
        Try
            For Each user In ActiveDirectoryGroup.FlowLabMembershipList
                If Not mFlowLabUsers.contains(user.ToString.ToLower) Then mFlowLabUsers.add(user.ToString.ToLower)
            Next
        Catch ex As Exception

        End Try
        Try
            For Each user In ServerDiskGroups.FlowLabUsers
                If Not mFlowLabUsers.contains(user.ToString.ToLower) Then mFlowLabUsers.add(user.ToString.ToLower)
            Next
        Catch ex As Exception

        End Try
        Try
            For Each user In UserGroups.FlowLabUsers
                If Not mFlowLabUsers.contains(user.ToString.ToLower) Then mFlowLabUsers.add(user.ToString.ToLower)
            Next
        Catch ex As Exception

        End Try
        If mFlowLabUsers.Count = 0 Then
            mFlowLabUsers.Add(Environment.UserName)
        Else
            If (mFlowLabUsers.Count > 1) Then mFlowLabUsers.Sort()
        End If

    End Sub

End Class
