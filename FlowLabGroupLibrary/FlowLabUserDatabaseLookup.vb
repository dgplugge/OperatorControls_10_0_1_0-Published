Imports FlowLabGroupDatabase

Public Class FlowLabUserDatabaseLookup

    Private Shared mFlowLabGroup As FlowLabGroupDatabase.FlowLabGroup
    Public Shared ReadOnly Property FlowLabGroup() As FlowLabGroupDatabase.FlowLabGroup
        Get
            Return mFlowLabGroup
        End Get
    End Property

    Private Shared mUserList As List(Of String)
    Public Shared ReadOnly Property UserList() As List(Of String)
        Get
            Return FlowLabGroupDatabase.FlowLabGroup.UserList
        End Get
    End Property

    Private Shared mPeeEyeList As List(Of String)
    Public Shared ReadOnly Property PeeEyeList() As List(Of String)
        Get
            Return FlowLabGroupDatabase.FlowLabGroup.PeeEyeList
        End Get
    End Property

    Private Shared mUserInfoList = Nothing
    Public Shared ReadOnly Property UserInfoList() As List(Of UserInfo)
        Get
            If mUserInfoList Is Nothing Then mUserInfoList = FlowLabGroupDatabase.FlowLabGroup.UserInfoList
            Return mUserInfoList
        End Get
    End Property

    Public Shared ReadOnly Property DynamicUserInfoList() As List(Of UserInfo)
        Get
            Return FlowLabGroupDatabase.FlowLabGroup.DynamicUserInfoList
        End Get
    End Property


    Public Shared ReadOnly Property DynamicUserList() As List(Of String)
        Get
            Return FlowLabGroupDatabase.FlowLabGroup.DynamicUserList
        End Get
    End Property

    Public Shared Sub UpdateUserList(lst As List(Of String))

        FlowLabGroupDatabase.FlowLabGroup.UpdateList(lst)

    End Sub

    Public Shared Sub UpdateUserList(lst As List(Of UserInfo))

        FlowLabGroupDatabase.FlowLabGroup.UpdateList(lst)

    End Sub


End Class
