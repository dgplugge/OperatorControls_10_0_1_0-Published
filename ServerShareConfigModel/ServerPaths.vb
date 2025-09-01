Public Class ServerPaths



    Public Shared Sub ScanAllShares()

        mServerDatabaseList = New ArrayList
        mServerFcsRunList = New ArrayList
        mServerExperimentsList = New ArrayList

        For Each item In ServerShareConfigModel.ServerShareInfoList.FullList

            Dim datbasetmp = System.IO.Path.Combine(item, "Database")
            If System.IO.Directory.Exists(datbasetmp) Then mServerDatabaseList.add(datbasetmp)

            Dim runfcstmp = System.IO.Path.Combine(item, "FcsRun")
            If System.IO.Directory.Exists(runfcstmp) Then mServerFcsRunList.add(runfcstmp)

            Dim divatmp = System.IO.Path.Combine(item, "Experiments")
            If System.IO.Directory.Exists(divatmp) Then mServerExperimentsList.add(divatmp)

        Next
    End Sub

    Private Shared mServerFcsRunList = Nothing
    Public Shared ReadOnly Property ServerFcsRunList As ArrayList
        Get
            If mServerFcsRunList Is Nothing Then ScanAllShares()
            Return mServerFcsRunList
        End Get
    End Property

    Private Shared mServerExperimentsList = Nothing
    Public Shared ReadOnly Property ServerExperimentsList As ArrayList
        Get
            If mServerExperimentsList Is Nothing Then ScanAllShares()
            Return mServerExperimentsList
        End Get
    End Property

    Private Shared mServerDatabaseList = Nothing
    Public Shared ReadOnly Property ServerDatabaseList As ArrayList
        Get
            If mServerDatabaseList Is Nothing Then ScanAllShares()
            Return mServerDatabaseList
        End Get
    End Property


End Class
