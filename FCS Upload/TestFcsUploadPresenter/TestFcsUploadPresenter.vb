Public Class TestFcsUploadPresenter

    Private mTestFcsUploadView = Nothing
    Public ReadOnly Property TestFcsUploadView() As TestFcsUploadView.TestFcsUploadView
        Get
            If mTestFcsUploadView Is Nothing Then mTestFcsUploadView = New TestFcsUploadView.TestFcsUploadView
            Return mTestFcsUploadView
        End Get
    End Property

    Public Sub OpenForm()

        AddHandler TestFcsUploadView.LoadEvent, AddressOf DivaLocateViewLoadEventHandler
        TestFcsUploadView.OpenForm()

    End Sub

    Private Sub DivaLocateViewLoadEventHandler()

        TestFcsUploadView.LastUploadFcsRunRoot = FcsRunServerLibrary.ServerFcsUserRunInfo.LastUploadFcsRunRoot
        TestFcsUploadView.Form.ReflectLastUploadFcsRunRoot()
        TestFcsUploadView.ServerFcsRunList = ServerConfigLibrary.ServerPaths.ServerFcsRunList
        TestFcsUploadView.ServerFcsCapacityList = New ArrayList
        For Each item In ServerConfigLibrary.ServerPaths.ServerFcsRunList
            Try
                TestFcsUploadView.ServerFcsCapacityList.Add(ServerConfigLibrary.ServerDiskInfo.SharePathCapacity(item))
            Catch ex As Exception
                TestFcsUploadView.ServerFcsCapacityList.Add(0)
            End Try
        Next
        TestFcsUploadView.ServerFcsFreeSpaceList = New ArrayList
        For Each item In ServerConfigLibrary.ServerPaths.ServerFcsRunList
            Try
                TestFcsUploadView.ServerFcsFreeSpaceList.Add(ServerConfigLibrary.ServerDiskInfo.SharePathFree(item))
            Catch ex As Exception
                TestFcsUploadView.ServerFcsFreeSpaceList.Add(0)
            End Try
        Next

        TestFcsUploadView.Form.ReflectServerFcsFreeSpaceList()
        TestFcsUploadView.Form.ReflectServerFcsCapacityList()
        TestFcsUploadView.Form.ReflectServerFcsRunList()

    End Sub



End Class
