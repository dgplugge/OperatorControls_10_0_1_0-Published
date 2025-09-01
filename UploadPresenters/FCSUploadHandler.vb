Public Class FCSUploadHandler

    Public Sub UploadThreadDoneEventHandler()
        ' dgp rev 8/18/2020

    End Sub

    Public Event UploadThreadDoneEvent()
    Public Event UploadThreadFileEvent(file As String)

    Private ProcessThread As Threading.Thread

    Private mFcsUpload As FCSUploadClass
    Public Property FcsUpload() As FCSUploadClass
        Get
            Return mFcsUpload
        End Get
        Set(ByVal value As FCSUploadClass)
            mFcsUpload = value
        End Set
    End Property


    Public Sub LaunchUploadThread()

        AddHandler UploadThreadFileEvent, AddressOf UploadThreadFileEventHandler
        AddHandler UploadThreadDoneEvent, AddressOf UploadThreadDoneEventHandler
        ' dgp rev 8/18/2020
        ProcessThread = New Threading.Thread(New Threading.ThreadStart(AddressOf FcsUpload.UploadThread))
        ProcessThread.Name = "FileScan"
        ProcessThread.Start()

    End Sub

    Private Sub UploadThreadFileEventHandler(file As String)
        ' dgp rev 8/18/2020


    End Sub

End Class
