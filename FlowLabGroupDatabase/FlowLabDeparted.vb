Public Class FlowLabDeparted

    Private Shared mFlowLabDepartedTableAdapter = Nothing
    Public Shared ReadOnly Property FlowLabDepartedTableAdapter() As FlowLabGroupDataSetTableAdapters.FlowLabDepartedTableAdapter
        Get
            If mFlowLabDepartedTableAdapter Is Nothing Then mFlowLabDepartedTableAdapter = New FlowLabGroupDataSetTableAdapters.FlowLabDepartedTableAdapter
            Return mFlowLabDepartedTableAdapter
        End Get
    End Property

    Private mUserInfoList = Nothing
    Public ReadOnly Property UserInfoList() As List(Of UserInfo)
        Get
            If mUserInfoList Is Nothing Then
                mUserInfoList =
                    (From row In FlowLabDepartedTableAdapter.GetData
                     Select New UserInfo(row.NihUser.Trim, row.FirstName.Trim,
                         row.LastName.Trim, row.PrimaryInvestigator.Trim)).ToList
            End If
            Return mUserInfoList
        End Get
    End Property

    Public Sub ChangeUser(usr As UserInfo)

        If (From row In FlowLabDepartedTableAdapter.GetData
            Where row.NihUser.Trim = usr.Username.Trim).Count = 0 Then
            Try
                FlowLabDepartedTableAdapter.InsertQuery(usr.Username, usr.Firstname, usr.Lastname, usr.PIName)
            Catch ex As Exception

            End Try
        Else
            Try
                FlowLabDepartedTableAdapter.UpdateQuery(usr.Username, usr.Firstname, usr.Lastname, usr.PIName)
            Catch ex As Exception

            End Try
        End If

    End Sub

    Public Shared Sub UpdatePrimary(hsh As Hashtable)

        For Each item In hsh
            If Not FlowLabDepartedTableAdapter.GetDataByScalarQueryUserExists(item.key).Count = 0 Then
                Try
                    FlowLabDepartedTableAdapter.UpdateQueryPrimary(item.key, item.value)
                Catch ex As Exception

                End Try
            End If
        Next

    End Sub

    Public Shared Sub UpdateEntry(info As UserInfo)

        If Not FlowLabDepartedTableAdapter.GetDataByScalarQueryUserExists(info.Username).Count = 0 Then
            FlowLabDepartedTableAdapter.UpdateQuery(info.Username, info.Firstname, info.Lastname, info.PIName)
        End If

    End Sub

    Public Shared Sub DeleteUser(user As String)

        If Not FlowLabDepartedTableAdapter.GetDataByScalarQueryUserExists(user).Count = 0 Then
            FlowLabDepartedTableAdapter.DeleteQueryUser(user)
        End If

    End Sub


End Class
