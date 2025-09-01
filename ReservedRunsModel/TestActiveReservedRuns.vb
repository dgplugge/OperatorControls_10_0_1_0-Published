Public Class TestActiveReservedRuns

    Public Sub New(user As String)

        mCurrentUser = user

    End Sub

    Private mCurrentUser As String
    Public ReadOnly Property CurrentUser() As String
        Get
            Return mCurrentUser
        End Get
    End Property

    Public Sub New()


    End Sub

    Private mOrmCompositeFcsRunList = Nothing
    Public ReadOnly Property OrmCompositeFcsRunList() As ORMFcsRunsModel.OrmCompositeFcsRunList
        Get
            If mOrmCompositeFcsRunList Is Nothing Then mOrmCompositeFcsRunList = New ORMFcsRunsModel.OrmCompositeFcsRunList(CurrentUser)
            Return mOrmCompositeFcsRunList
        End Get
    End Property

    Private Sub QueryAllReservedRuns()

        mAllReservedRuns = New List(Of DBTableClasses.FullFcsRunsTable)
        For Each item In OrmCompositeFcsRunList.FullFcsUserRunsList
            If item.FcsRunPath.ToLower.Contains("reserved") Then mAllReservedRuns.add(item)
        Next

    End Sub

    Private mAllReservedRuns = Nothing
    Public ReadOnly Property AllReservedRuns() As List(Of DBTableClasses.FullFcsRunsTable)
        Get
            If mAllReservedRuns Is Nothing Then QueryAllReservedRuns
            Return mAllReservedRuns
        End Get
    End Property



End Class
