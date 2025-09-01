' dgp rev 3/6/09 Authorize Resource
Imports System.Net.Sockets
Imports System.Management

Public Class AuthResource

    Public Delegate Sub Event_AuthorizeHand(ByVal info As Object)
    Public Shared Event Event_Authorize As Event_AuthorizeHand

    Private mListener As TcpListener
    Private mListenerThread As Threading.Thread

    ' dgp rev 3/6/09 
    Public ReadOnly Property ListenerThread()
        Get
            Return mListenerThread
        End Get
    End Property

    Private mPath As String
    Private mError As Boolean = False
    Private mValidated As Boolean = False

    ' dgp rev 3/6/09 
    Public ReadOnly Property Validated() As Boolean
        Get
            Return mValidated
        End Get
    End Property

    Private mDataServer As String = "NCI-01855598.nih.gov"
    Public ReadOnly Property DataServer()
        Get
            Return mDataServer
        End Get
    End Property

    Private mValidNCI As Boolean = False


    ' dgp rev 3/6/09 
    Private Sub ValidationThread()

        Threading.Thread.Sleep(100)
        mValidated = System.IO.Directory.Exists(mPath)
        RaiseEvent Event_Authorize(Validated)

    End Sub

    ' dgp rev 3/6/09 New Authentication Path
    Public Sub New(ByVal path As String)

        mPath = path
        mListenerThread = New Threading.Thread(New Threading.ThreadStart(AddressOf ValidationThread))

        'mListenerThread = New Threading.Thread(AddressOf ValidationThread)
        Try
            mListenerThread.Name = "Validation Thread"
            '            mListenerThread.IsBackground = True
            mListenerThread.Start()
        Catch ex As Exception
            mError = False
            Exit Sub
        End Try

    End Sub

End Class
