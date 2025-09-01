Imports Microsoft.Win32

Public Class OneClick

    Private mAppName As String
    Public ReadOnly Property AppName() As String
        Get
            Return mAppName
        End Get
    End Property



    Public Sub New(AppName)

        mAppName = AppName

    End Sub
    Private mRegPath As String = "SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall"

    Private mUninstallCommand = Nothing
    Public ReadOnly Property UninstallCommand() As String
        Get
            If mUninstallCommand Is Nothing Then RegistryScan()
            Return mUninstallCommand
        End Get
    End Property

    Private mLogFullSpec = Nothing
    Public ReadOnly Property LogFullSpec As String
        Get
            Dim LogPath = System.Environment.GetEnvironmentVariable("APPDATA")
            LogPath = System.IO.Path.Combine(LogPath, "Flow Control")
            mLogFullSpec = System.IO.Path.Combine(LogPath, String.Format("{0}Removal.Log", AppName))
            Return mLogFullSpec
        End Get
    End Property

    Public Sub RemoveApp()

        Dim RemovalString = UninstallCommand.ToUpper.Replace("/I", "/X")
        RemovalString += String.Format(" /quiet /log ""{0}""", LogFullSpec)
        ' Dim results = Shell(RemovalString, vbNormalFocus)
        UnInstallApp(RemovalString)

    End Sub

    ' dgp rev 3/21/2012
    Private Sub UnInstallApp(cmd)

        Dim PVWCmd = New Process

        ' a new process is created from running the PV-Wave program
        PVWCmd.StartInfo.UseShellExecute = False
        PVWCmd.StartInfo.UserName = "aaplugged"
        PVWCmd.StartInfo.Domain = "NIH"

        Dim pass = "Cracker44jack$$"

        Dim secret As New System.Security.SecureString
        For Each letter In pass
            secret.AppendChar(letter)
        Next

        PVWCmd.StartInfo.Password = secret

        Dim info = cmd.ToString.Split(" ")
        Dim arg = cmd.ToString.Substring(info(0).Length)

        ' redirect IO
        ' PVWCmd.StartInfo.RedirectStandardOutput = True
        '       PVWCmd.StartInfo.RedirectStandardError = True
        '      PVWCmd.StartInfo.RedirectStandardInput = True
        ' don't even bring up the console window
        PVWCmd.StartInfo.CreateNoWindow = False
        ' executable command line info


        PVWCmd.StartInfo.FileName = info(0)

        '        PVWCmd.StartInfo.EnvironmentVariables("pvwave_setup_flag") = "skip"

        '        PVWCmd.StartInfo.RedirectStandardInput = True

        '        PVWCmd.StartInfo.WorkingDirectory = Dist_Str
        '        PVWCmd.StartInfo.WorkingDirectory = mCurAppPath
        PVWCmd.StartInfo.Arguments = arg


        '            PVWCmd.EnableRaisingEvents = True
        '   
        ' Add an event handler.
        '
        '           AddHandler PVWCmd.Exited, AddressOf Me.ProcessExited

        PVWCmd.Start()
        PVWCmd.WaitForExit()

        RaiseEvent RemovalEventDoneHandler()

    End Sub


    Public Event RemovalEventDoneHandler()

    Private Function ScanRegistryProducts(ByVal RegKey) As Boolean

        ScanRegistryProducts = False
        Dim SubRegKey As RegistryKey
        Dim name As String
        Dim pub As String
        Dim item
        Dim uninstal

        Dim match
        For Each item In RegKey.GetSubKeyNames
            match = 0
            SubRegKey = RegKey.OpenSubKey(item, False)
            name = SubRegKey.GetValue("DisplayName")
            pub = SubRegKey.GetValue("Publisher")
            uninstal = SubRegKey.GetValue("UninstallString")
            If uninstal IsNot Nothing Then If uninstal.ToLower.Contains("dfshim") Then match += 1
            If pub IsNot Nothing Then If pub.ToLower.Contains("flow control") Then match += 1
            If name IsNot Nothing Then If name.ToLower.Replace(" ", "").Contains(AppName.ToLower.Replace(" ", "")) Then match += 1
            If match = 3 Then
                ScanRegistryProducts = True
                mUninstallCommand = uninstal
                Exit For
            End If
        Next

    End Function

    ' dgp rev 3/6/2012
    Private Sub RegistryScan()

        Dim RegKey As RegistryKey
        Try
            RegKey = Registry.LocalMachine.OpenSubKey(mRegPath, False)
            mIsInstalled = ScanRegistryProducts(RegKey)
            If Not mIsInstalled Then
                RegKey = Registry.CurrentUser.OpenSubKey(mRegPath, False)
                mIsInstalled = ScanRegistryProducts(RegKey)
            End If
        Catch ex As Exception

        End Try

    End Sub

    Private mIsInstalled = Nothing
    Public ReadOnly Property IsInstalled() As Boolean
        Get
            If mIsInstalled Is Nothing Then RegistryScan()
            Return mIsInstalled
        End Get
    End Property

End Class
