Public Class FlowLabGroup

    Private Shared Sub RetrieveUsers()

        mUserList = (From row In FlowLabGroupTableAdapter.GetDataByUserSort Order By row.NihUser Select row.NihUser.ToString.Trim).ToList

        mPeeEyeList = (From row In FlowLabGroupTableAdapter.GetDataByUserSort Order By row.NihUser Select If(row.IsPrimaryInvestigatorNull, "", row.PrimaryInvestigator.Trim)).ToList


    End Sub

    Private Shared Sub RetrieveAllInfo()

        Try
            mUserInfoList = (From row In FlowLabGroupTableAdapter.GetDataByUserSort
                             Order By row.NihUser Select New UserInfo(row.NihUser.ToString.Trim,
                                                      row.FirstName.ToString.Trim, row.LastName.ToString.Trim,
                                                      If(row.IsPrimaryInvestigatorNull, "", row.PrimaryInvestigator.Trim))).ToList
        Catch ex As Exception

        End Try

    End Sub


    Public Shared ReadOnly Property DynamicUserList() As List(Of String)
        Get
            RetrieveUsers()
            Return mUserList
        End Get
    End Property

    Private Shared mUserInfoList = Nothing
    Public Shared ReadOnly Property UserInfoList() As List(Of UserInfo)
        Get
            If mUserInfoList Is Nothing Then RetrieveAllInfo()
            Return mUserInfoList
        End Get
    End Property

    Public Shared ReadOnly Property DynamicUserInfoList() As List(Of UserInfo)
        Get
            RetrieveAllInfo()
            Return mUserInfoList
        End Get
    End Property

    Private Shared mPeeEyeList As List(Of String)
    Public Shared ReadOnly Property PeeEyeList() As List(Of String)
        Get
            If mPeeEyeList Is Nothing Then RetrieveUsers()
            Return mPeeEyeList
        End Get
    End Property

    Private Shared mUserList As List(Of String)
    Public Shared ReadOnly Property UserList() As List(Of String)
        Get
            If mUserList Is Nothing Then RetrieveUsers()
            Return mUserList
        End Get
    End Property

    Private Shared mFlowLabGroupTableAdapter = Nothing
    Public Shared ReadOnly Property FlowLabGroupTableAdapter() As FlowLabGroupDataSetTableAdapters.FlowLabGroupTableAdapter
        Get
            If mFlowLabGroupTableAdapter Is Nothing Then mFlowLabGroupTableAdapter = New FlowLabGroupDataSetTableAdapters.FlowLabGroupTableAdapter
            Return mFlowLabGroupTableAdapter
        End Get
    End Property

    Public Shared Sub UpdatePrimary(hsh As Hashtable)

        For Each item In hsh
            If Not FlowLabGroupTableAdapter.ScalarQueryUserExists(item.key) = 0 Then
                Try
                    FlowLabGroupTableAdapter.UpdateQueryPrimary(item.key, item.value)
                Catch ex As Exception

                End Try
            End If
        Next

    End Sub

    Public Shared Sub UpdateList(lst As List(Of UserInfo))

        For Each item In lst
            If FlowLabGroupTableAdapter.ScalarQueryUserExists(item.Username) = 0 Then
                FlowLabGroupTableAdapter.InsertQueryFull(item.Username, item.Firstname, item.Lastname, item.PIName)
            End If
        Next

    End Sub

    Public Shared Sub UpdateList(lst As List(Of String))

        For Each item In lst
            If FlowLabGroupTableAdapter.ScalarQueryUserExists(item) = 0 Then
                Insert(item)
            End If
        Next

    End Sub

    Public Shared Sub Insert(user As String)

        Try
            FlowLabGroupTableAdapter.Insert(user, "", "", "")
        Catch ex As Exception

        End Try

    End Sub

End Class
