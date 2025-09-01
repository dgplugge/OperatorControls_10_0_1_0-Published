Public Class TransferPresenter

    Private mTransferView = Nothing
    Public ReadOnly Property TransferView() As UploadViews.TransferView
        Get
            If mTransferView Is Nothing Then mTransferView = New UploadViews.TransferView
            Return mTransferView
        End Get
    End Property

    Public Sub OpenForm()

        ' dgp rev 8/18/2020
        AddHandler TransferView.LoadEvent, AddressOf TransferViewLoadEventHandler
        AddHandler TransferView.TransferEvent, AddressOf TransferViewTransferEventHandler
        AddHandler TransferView.FormClearEvent, AddressOf TransferViewFormClearEventHandler

        ' dgp rev 8/18/2020
        AddHandler TransferView.StartUploadEvent, AddressOf TransferViewStartUploadEventHandler

        TransferView.OpenForm()

    End Sub

    Public Sub TransferEventHandler()

        TransferView.BusyFlag = False
        TransferView.Form.Reflect_Status()

        '        If (objTransferRun Is Nothing) Then Exit Sub

        TransferView.AssignedUser = TransferView.AssignedUser
        TransferView.Form.ReflectUser()
        TransferView.ReserveList = TransferView.ReserveList

        TransferView.Form.Reflect_Reserve()
        TransferView.Form.Reflect_Status()

    End Sub


    Private Sub TransferViewStartUploadEventHandler()
        ' dgp rev 8/18/2020


    End Sub

    Private Sub TransferViewFormClearEventHandler()

        mTransferView = New UploadViews.TransferView

    End Sub

    Private Sub TransferViewTransferEventHandler()


    End Sub

    Private Sub TransferViewLoadEventHandler()

        ' dgp rev 8/18/2020
        TransferView.Form.Reflect_Reserve()

        TransferView.Form.ReflectUser()

    End Sub

    Friend Sub MasterUploadTransferProgressEventHandler(idx As Integer, total As Integer)
    End Sub

    Friend Sub MasterUploadBackupProgressEventHandler(idx As Integer, total As Integer)
    End Sub
End Class
