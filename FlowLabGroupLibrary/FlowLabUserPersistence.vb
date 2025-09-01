Public Class FlowLabUserPersistence

    Public Sub New()

    End Sub

    Private mPersistentList = Nothing
    Public Property PersistentList() As UtilityHubClass.PersistentXmlList
        Get
            Return mPersistentList
        End Get
        Set(value As UtilityHubClass.PersistentXmlList)
            mPersistentList = value
        End Set
    End Property

    Private mFlowUserPresistentList = Nothing
    Public ReadOnly Property FlowUserPresistentList() As List(Of String)
        Get
            If mFlowUserPresistentList Is Nothing Then mFlowUserPresistentList = FlowLabUserDatabaseLookup.UserList()
            Return mFlowUserPresistentList
        End Get
    End Property

    Private Sub LoadList()

        mFlowUserPresistentList = New List(Of String)
        If System.IO.File.Exists(FlowLabUsersSpec.XMLStaticFileSpec) Then
            PersistentList = New UtilityHubClass.PersistentXmlList(FlowLabUsersSpec.XMLStaticFileSpec)
            Try
                For Each run In PersistentList.PathList
                    mFlowUserPresistentList.Add(run)
                Next
            Catch ex As Exception

            End Try
        End If

    End Sub

    Public Sub LoadList(lst As List(Of String))

        PersistentList = New UtilityHubClass.PersistentXmlList(FlowLabUsersSpec.XMLStaticFileSpec)
        PersistentList.SetList(New ArrayList(lst))
        PersistentList.Save()

    End Sub


End Class
