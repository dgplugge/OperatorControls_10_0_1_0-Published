Public Class IssueReportingVariables

    Private Shared mUserList = Nothing
    Public Shared ReadOnly Property UserList() As List(Of String)
        Get
            If mUserList Is Nothing Then
                mUserList = New List(Of String)
                mUserList.add("Don")
                mUserList.add("Assie")
                mUserList.add("William")
                mUserList.add("Susan")
                mUserList.add("Tengfei")
                mUserList.add("Tony")
                mUserList.add("Larry")
                mUserList.add("User")
            End If
            Return mUserList
        End Get
    End Property

End Class
