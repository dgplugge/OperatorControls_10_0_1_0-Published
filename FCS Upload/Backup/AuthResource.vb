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

    Private mDataServer As String = "NT-EIB-10-6B16"
    Public ReadOnly Property DataServer()
        Get
            Return mDataServer
        End Get
    End Property

    Private mValidNCI As Boolean = False

    ' dgp rev 1/26/07
    Private Sub NCI_Auth()

        Dim mCIMV2 As String = "\\" & DataServer & "\root\cimv2:Win32_GroupUser"
        Dim mClass As ManagementClass = New ManagementClass("Win32_GroupUser")
        Dim myScope = New ManagementScope(mCIMV2, objUpload.wmiOptions)

        '* connect to WMI namespace
        Try
            myScope.Connect()
        Catch ex As Exception
            MsgBox("Connection Error to " + objUpload.DataServer, MsgBoxStyle.Information)
        End Try

        Dim Parts As New Collection

        If myScope.IsConnected Then

            Dim QStr2 As String = String.Format("Select PartComponent from Win32_GroupUser where GroupComponent=""Win32_Group.Domain='{0}',Name='Flow User'""", objUpload.DataServer)
            Dim mQuery As New ObjectQuery(QStr2)
            Dim mSearcher As New ManagementObjectSearcher(myScope, mQuery)

            mClass.Scope = myScope

            Dim PC() As String
            Dim mObj As ManagementObject
            UserList.Clear()
            Dim user As String
            For Each mObj In mSearcher.Get
                PC = mObj("PartComponent").ToString.Split("=")
                user = PC(2).ToString.Replace("""", "")
                UserList.Add(user)
            Next
            UserList.Sort()

        End If

    End Sub


    ' dgp rev 3/6/09 
    Private Sub ValidationThread()

        Threading.Thread.Sleep(100)
        mValidated = fso.FolderExists(mPath)
        NCI_Auth()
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
