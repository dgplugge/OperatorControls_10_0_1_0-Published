Imports System.Net.Sockets
Imports HelperClasses

' dgp rev 4/8/08 TCP Communication between VB.Net Server and PV-Wave Client
Public Class TCPComm

    Private mLogger As Logger
    Public Property Logger() As Logger
        Get
            Return mLogger
        End Get
        Set(ByVal value As Logger)
            mLogger = value
        End Set
    End Property

    Private Sub Log_Info(ByVal text As String)

        If (mLogger Is Nothing) Then Exit Sub

        mLogger.Log_Info(text)

    End Sub

    Private Sub Clean_Up()

        If (mLogger Is Nothing) Then Exit Sub

        mLogger.Clean_Up()

    End Sub


    Const PORT_NUM As Integer = 10000

    Private LastClient As UserConnection
    Public BufferSize As Integer
    Private clients As New Hashtable()
    Private mListener As TcpListener
    Private mListenerThread As Threading.Thread
    Public ReadOnly Property ListenerThread()
        Get
            Return mListenerThread
        End Get
    End Property

    Public Delegate Sub DelegateType(ByVal Param As String)
    Public DelegateList As DelegateType

    ' dgp rev 5/20/08 shifting all process information into module
    Public cmd_path As String
    Public cmd_name As String = "my_cmd"
    Public common_cmd As String = "C:\Windows\System32\CMD.exe"
    Public Test_Path As String = "F:\FlowRoot\Distribution\Test"

    ' dgp rev 5/20/08 
    Private mPVWproc As System.Diagnostics.Process
    Public Property PVWproc() As System.Diagnostics.Process
        Get
            Return mPVWproc
        End Get
        Set(ByVal value As System.Diagnostics.Process)
            mPVWproc = value
        End Set
    End Property

    ' dgp rev 4/8/08 Get Status
    Public Function Get_Status() As ArrayList

        Dim cnt As Integer = mServerStatus.Count - mStatPos
        Get_Status = mServerStatus.GetRange(mStatPos, cnt)
        mStatPos = mStatPos + cnt

    End Function

    Private mStatPos As Integer = 0

    ' dgp rev 4/8/08 Server On
    Private ServerOn As Boolean = False
    Private mServerStatus As New ArrayList

    Private mTestStartup As String
    Private mCurFile As String = "PVtoVBClient.pro"
    Public ReadOnly Property CurFile() As String
        Get
            Return mCurFile
        End Get
    End Property

    ' dgp rev 4/13/07 create a startup file for Flow Control
    Private Sub Create_Startup()

        mTestStartup = system.io.path.combine(Test_Path, "dynamic_startup.pro")

        Dim sw As New IO.StreamWriter(mTestStartup, False)
        sw.WriteLine(mCurFile.Split(".")(0))
        sw.Close()

    End Sub

    ' event handler
    Friend Sub ProcessExited(ByVal sender As Object, _
       ByVal e As System.EventArgs)
        Dim myProcess As Process = DirectCast( _
           sender, Process)
        '        MessageBox.Show("The process exited, raising " & _
        '          "the Exited event at: " & myProcess.ExitTime & _
        '         "." & System.Environment.NewLine & _
        '        "Exit Code: " & myProcess.ExitCode)
        myProcess.Close()
    End Sub

    ' dgp rev 5/8/08 Run the PV-Wave client
    Public Sub Run_Test()

        If (Not System.IO.file.exists(common_cmd)) Then Exit Sub

        Utility.Create_Tree(Test_Path)
        If (Not System.IO.Directory.exists(Test_Path)) Then Exit Sub

        cmd_path = system.io.path.combine(Test_Path, cmd_name + ".exe")
        If (Not System.IO.file.exists(cmd_path)) Then
            System.IO.file.copy(common_cmd, cmd_path)
        End If

        PVWproc = New Process

        ' a new process is created from running the PV-Wave program
        PVWproc.StartInfo.UseShellExecute = False
        ' redirect IO
        ' PVWCmd.StartInfo.RedirectStandardOutput = True
        '       PVWCmd.StartInfo.RedirectStandardError = True
        '      PVWCmd.StartInfo.RedirectStandardInput = True
        ' don't even bring up the console window
        PVWproc.StartInfo.CreateNoWindow = False
        ' executable command line info

        PVWproc.StartInfo.FileName = cmd_path
        Create_Startup()
        PVWproc.StartInfo.WorkingDirectory = Test_Path
        PVWproc.StartInfo.EnvironmentVariables("WAVE_STARTUP") = mTestStartup
        PVWproc.StartInfo.Arguments = "/K wave "
        PVWproc.EnableRaisingEvents = True
        AddHandler PVWproc.Exited, AddressOf ProcessExited

        Try
            PVWproc.Start()
            mPVWaveActive = True
        Catch ex As Exception
            mPVWaveActive = False
        End Try

    End Sub

    ' This subroutine adds line to the Status listbox
    Private Sub UpdateStatus(ByVal statusMessage As String)
        mServerStatus.Add(statusMessage)
        If (Not DelegateList Is Nothing) Then DelegateList(statusMessage)
    End Sub
    ' dgp rev 4/13/08 Clear all communications ports
    Public Sub ClearComm()

        If (LastClient.Connected) Then
            UpdateStatus("Clear " & LastClient.Name)
            LastClient.SendData("x")
        End If

    End Sub

    ' Send a chat message to all clients except sender.
    Private Sub EchoSingles(ByVal message As String, ByVal sender As UserConnection)
        UpdateStatus(message)
        sender.Singles(message)
    End Sub

    ' Send a chat message to all clients except sender.
    Private Sub ExportPPT(ByVal message As String, ByVal sender As UserConnection)
        UpdateStatus(message)
        Try
            If (ExportPVW.ToPPT(message)) Then
                Log_Info("Successful Export " + message)
                sender.Acknowledge("E", "Export")
            Else
                Log_Info("Export Failed " + message)
                sender.Acknowledge("F", "Failed")
            End If
        Catch ex As Exception
            sender.Acknowledge("F", "Failed")
            Log_Info(ex.Message)
        End Try
    End Sub

    ' Send a chat message to all clients except sender.
    Private Sub EchoMessage(ByVal message As String, ByVal sender As UserConnection)
        UpdateStatus(message)
        sender.SendReply("E", message)
    End Sub

    ' This subroutine sends a response to the sender.
    Private Sub ReplyToSender(ByVal strMessage As String, ByVal sender As UserConnection)
        sender.SendData(strMessage)
        UpdateStatus("Sending " & sender.Name & ": " & strMessage)
    End Sub

    ' This subroutine checks to see if username already exists in the clients 
    ' Hashtable.  If it does, send a REFUSE message, otherwise confirm with a JOIN.
    Private Sub PV_Init(ByVal userName As String, ByVal sender As UserConnection)
        If clients.Contains(userName) Then
            ReplyToSender("|R|Init Failure|", sender)
        Else
            sender.Name = userName
            UpdateStatus(userName & " connected")
            clients.Add(userName, sender)
            ReplyToSender("|R|Init Successful|", sender)
        End If
    End Sub

    ' Send a chat message to all clients except sender.
    Private Sub ChangeBuffer(ByVal message As String, ByVal sender As UserConnection)
        sender.WriteLength = CInt(message)
        UpdateStatus(sender.Name & " Changed Length:" & CStr(sender.WriteLength))
        sender.SendData("|S|Length Changed|")
    End Sub

    ' This subroutine checks to see if username already exists in the clients 
    ' Hashtable.  If it does, send a REFUSE message, otherwise confirm with a JOIN.
    Private Sub Invalid(ByVal userName As String, ByVal sender As UserConnection)
        ReplyToSender("|R|Invalid Command|", sender)
        UpdateStatus(sender.Name & " invalid command")
    End Sub

    ' This is the event handler for the UserConnection when it receives a full line.
    ' Parse the cammand and parameters and take appropriate action.
    Private Sub OnLineReceived(ByVal sender As UserConnection, ByVal data As String)

        Dim dataArray() As String
        Log_Info("Receive: " + Format(Now(), "MMddhhmmss"))
        BufferSize = data.Length + 1
        sender.BufferSize = BufferSize

        LastClient = sender

        UpdateStatus("Processing: " & data)
        UpdateStatus("Buffer Size: " & BufferSize)
        ' Message parts are divided by "|"  Break the string into an array accordingly.
        dataArray = data.Split(data(0))
        UpdateStatus("Command: " & dataArray(1))
        Log_Info(data)

        ' dataArray(0) is the command.
        Select Case dataArray(1)
            Case "X"
                '                ConnectUser(dataArray(2), sender)
            Case "H"
                PV_Init(dataArray(2), sender)
            Case "S"
                '              SendChat(dataArray(2), sender)
            Case "O"
                ' dgp rev 6/16/08 export to PPT
                Log_Info("Export")
                Try
                    ExportPPT(dataArray(2), sender)
                Catch ex As Exception
                    Log_Info("Export Error " + ex.Message)
                End Try
            Case "E"
                EchoMessage(dataArray(2), sender)
            Case "F"
                EchoSingles(dataArray(2), sender)
            Case "V"
                ChangeBuffer(dataArray(2), sender)
            Case "B"
                '           DisconnectUser(sender)
            Case "REQUESTUSERS"
                '          ListUsers(sender)
            Case Else
                Invalid(dataArray(2), sender)
        End Select

    End Sub

    Private mListenerActive As Boolean = False
    Public ReadOnly Property ListenerActive() As Boolean
        Get
            Return mListenerActive
        End Get
    End Property

    Private mPVWaveActive As Boolean = False
    Public ReadOnly Property PVWaveActive() As Boolean
        Get
            Return mPVWaveActive
        End Get
    End Property

    ' This subroutine is used as a background listener thread to allow reading incoming
    ' messages without lagging the user interface.
    Private Sub DoListen()

        Log_Info("Starting Listener")

        Try

            ' Listen for new connections.
            mListener = New TcpListener(System.Net.IPAddress.Any, PORT_NUM)
            mListener.Start()
            mListenerActive = True
            Log_Info("Listener 1: " + Format(Now(), "MMddhhmmss"))
            Do
                ' Create a new user connection using TcpClient returned by
                ' TcpListener.AcceptTcpClient()
                '                UpdateStatus("Waiting...")
                Dim client As New UserConnection(mListener.AcceptTcpClient)
                Log_Info("Listener 2: " + Format(Now(), "MMddhhmmss"))

                ' Create an event handler to allow the UserConnection to communicate
                ' with the window.
                AddHandler client.LineReceived, AddressOf OnLineReceived
                '                UpdateStatus("New Client Connected")
                Log_Info("Listener 3: " + Format(Now(), "MMddhhmmss"))
            Loop Until False
        Catch
            Log_Info("Listener Shutdown")
            mListenerActive = False
        End Try
        Log_Info("Listener 4: " + Format(Now(), "MMddhhmmss"))
        Clean_Up()

    End Sub

    ' dgp rev 5/508 Server On
    Public Sub ServerListen()

        Log_Info("Starting Server...")

        If (ServerOn) Then
            mListener.Stop()
            UpdateStatus("Listener restarting...")
        Else
            UpdateStatus("Listener starting...")
        End If
        mListenerThread = New Threading.Thread(AddressOf DoListen)
        Try
            mListenerThread.Name = "PV-Wave Listener"
            mListenerThread.Start()
            ServerOn = True
            UpdateStatus(mListenerThread.Name.ToString)
        Catch ex As Exception
            ServerOn = False
            UpdateStatus("Listener Shutdown")
        End Try

    End Sub

    ' dgp rev 5/508 Server On
    Public Sub ServerClose()

        If (ServerOn) Then
            mListener.Stop()
            mListenerThread.Abort()
            UpdateStatus("Listener stopped...")
        End If
        ServerOn = False

    End Sub

    Public Sub New()

        ServerListen()

    End Sub

End Class
