Imports FCS_Classes

Public Class FCSUploadClass

    Private mNCIUser As String
    Public Property NCIUser() As String
        Get
            Return mNCIUser
        End Get
        Set(ByVal value As String)
            mNCIUser = value
        End Set
    End Property

    Private mRunName As String
    Public Property RunName() As String
        Get
            Return mRunName
        End Get
        Set(ByVal value As String)
            mRunName = value
        End Set
    End Property

    ' dgp rev 10/13/2010 Transfer Status for file transfer
    Private Sub TransferStatus(ByVal Xname As String)

        Dim x = Xname
        '        UploadModels.FlowServer.WriteStatus(Xname)

    End Sub

    ' dgp rev 10/13/2010 Upload Thread
    Public Sub UploadThread()

        'UploadModels.FlowServer.DefineLog(NCIUser, RunName)
        '        AddHandler MasterUpload.UploadEventHandler, AddressOf TransferStatus

        '        MasterUpload.StartUpload()

    End Sub

End Class
