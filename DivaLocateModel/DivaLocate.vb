Public Class DivaLocate

    Private Shared mScanThread As Threading.Thread
    Public Sub LaunchScanThread()

        mScanThread = New Threading.Thread(New Threading.ThreadStart(AddressOf ScanThread))
        mScanThread.Name = "Scan Experiments"
        mScanThread.Start()

    End Sub

    Public Event ExperimentFound(file As String)

    Public Sub ScanThread()

        InitScanExperiments()

    End Sub

    Private mExperimentList As ArrayList
    Public Property ExperimentList() As ArrayList
        Get
            Return mExperimentList
        End Get
        Set(ByVal value As ArrayList)
            mExperimentList = value
        End Set
    End Property

    Private Sub SaveResults()



    End Sub

    Public Sub InitScanExperiments()

        mExperimentList = New ArrayList
        For Each item In ServerConfigLibrary.ServerPaths.ServerExperimentsList
            RecursiveScanExperiments(item)
        Next
        SaveResults()

    End Sub

    Public Sub RecursiveScanExperiments(path As String)

        If Not System.IO.Directory.GetFiles(path, "*.xml").Count = 0 Then
            If Not System.IO.Directory.GetFiles(path, "*.fcs").Count = 0 Then
                mExperimentList.Add(path)
                RaiseEvent ExperimentFound(path)
            End If
        End If

        For Each item In System.IO.Directory.GetDirectories(path)

            RecursiveScanExperiments(item)

        Next

    End Sub

End Class
