Imports System.DirectoryServices
Imports FlowLabGroupDatabase

Public Class ActiveDirectoryGroup

    Private Shared mUserPersistence As FlowLabUserPersistence
    Public Shared Property UserPersistence() As FlowLabUserPersistence
        Get
            Return mUserPersistence
        End Get
        Set(ByVal value As FlowLabUserPersistence)
            mUserPersistence = value
        End Set
    End Property

    Private Shared Sub LoadList()

        UserPersistence = New FlowLabUserPersistence()
        mFlowLabMembershipList = UserPersistence.FlowUserPresistentList
        mFlowLabMembershipToList = UserPersistence.FlowUserPresistentList

    End Sub

    Private Shared mFlowLabMembershipList = Nothing
    Public Shared ReadOnly Property FlowLabMembershipList() As ArrayList
        Get
            If mFlowLabMembershipList Is Nothing Then LoadList()
            Return mFlowLabMembershipList
        End Get
    End Property

    Private Shared mFlowLabMembershipToList = Nothing
    Public Shared ReadOnly Property FlowLabMembershipToList() As List(Of String)
        Get
            If mFlowLabMembershipToList Is Nothing Then LoadList()
            Return mFlowLabMembershipToList
        End Get
    End Property

    Public Shared Event RetriveFlowLabGroupListDoneEvent()

    Private Shared ProcessThread As Threading.Thread
    Public Shared Sub LaunchRetriveFlowLabGroupList()

        '        AddHandler RetriveFlowLabGroupListDoneEvent, AddressOf RetriveFlowLabGroupListDoneEventHandler
        ProcessThread = New Threading.Thread(New Threading.ThreadStart(AddressOf RetriveFlowLabGroupList))
        ProcessThread.Name = "UserScan"
        ProcessThread.Start()

    End Sub

    Private Shared Sub RetriveFlowLabGroupListDoneEventHandler()



    End Sub

    Private Shared mUserInfoList = Nothing
    Public Shared ReadOnly Property UserInfoList() As List(Of UserInfo)
        Get
            If mUserInfoList Is Nothing Then mUserInfoList = FlowLabGroupDatabase.FlowLabGroup.UserInfoList
            Return mUserInfoList
        End Get
    End Property

    Private Shared Sub RetriveFlowLabGroupList()

        mFlowLabMembershipList = New ArrayList
        mFlowLabMembershipToList = New List(Of String)
        mUserInfoList = New List(Of UserInfo)
        Dim GroupName = "NCI EIB Flowlab"
        '        Dim oroot As DirectoryEntry = New DirectoryEntry("LDAP://CN=NCI+EIB+Flowlab,OU=Groups,DC=nih,DC=gov")
        Dim NihLdapPath As DirectoryEntry = New DirectoryEntry("LDAP://nih.gov")
        Dim GroupSearch As DirectorySearcher = New DirectorySearcher(NihLdapPath, "(CN=" & GroupName & ")")
        Dim DirectorySearchCollection As SearchResultCollection

        Try
            DirectorySearchCollection = GroupSearch.FindAll()

            For Each DirectorySearchResult As SearchResult In DirectorySearchCollection
                Dim GroupResultsPropertyCollection As ResultPropertyCollection = DirectorySearchResult.Properties
                Dim GroupMemberDN As String
                For Each GroupMemberDN In GroupResultsPropertyCollection("member")
                    Dim FlowLabMember As New DirectoryEntry("LDAP://" & GroupMemberDN)
                    Dim FlowLabProperties As System.DirectoryServices.PropertyCollection = FlowLabMember.Properties

                    Dim info = New UserInfo(FlowLabMember.Properties)
                    If info.Valid Then
                        UserInfoList.Add(info)
                    End If

                    Dim FlowLabAccountName As Object = FlowLabProperties("sAMAccountName").Value
                    If Nothing IsNot FlowLabAccountName Then
                        mFlowLabMembershipList.Add(FlowLabAccountName.ToString())
                        mFlowLabMembershipToList.Add(FlowLabAccountName.ToString())
                    End If
                Next GroupMemberDN
                mFlowLabMembershipList.Sort()
            Next DirectorySearchResult

        Catch ex As Exception

        End Try
        RaiseEvent RetriveFlowLabGroupListDoneEvent()

    End Sub

End Class
