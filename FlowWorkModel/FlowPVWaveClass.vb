Public Class FlowPVWaveClass

    Private Shared mCPRFilePath As String = "C:\VNI\VNI95\stat-6_0\lib\randomness_test.cpr"
    Public Shared Property CPRFilePath() As String
        Get
            Return mCPRFilePath
        End Get
        Set(ByVal value As String)
            mCPRFilePath = value
        End Set
    End Property

    Private Shared mLicenseFilePath As String = "C:\Users\Donald-Asus\Downloads\License20140224.lic"
    Public Shared Property LicenseFilePath() As String
        Get
            Return mLicenseFilePath
        End Get
        Set(ByVal value As String)
            mLicenseFilePath = value
        End Set
    End Property

    Private Shared mWaveExeFilePath As String = "C:\VNI\VNI95\wave\bin\bin.win64\wave.exe"
    Public Shared Property WaveExeFilePath() As String
        Get
            Return mWaveExeFilePath
        End Get
        Set(ByVal value As String)
            mWaveExeFilePath = value
        End Set
    End Property

    Private Shared mLogFilePath As String = "George.log"
    Public Shared Property LogFilePath() As String
        Get
            Return mLogFilePath
        End Get
        Set(ByVal value As String)
            mLogFilePath = value
        End Set
    End Property

    Private Shared mWorkingDirectory As String = "D:\PVWaveTest\CPR"
    Public Shared Property WorkingDirectory() As String
        Get
            Return mWorkingDirectory
        End Get
        Set(ByVal value As String)
            mWorkingDirectory = value
        End Set
    End Property

    Private Shared PVWCmd As Process

    Private Shared mOriginalPath = Nothing
    Public Shared Property OriginalPath() As String
        Get
            If mOriginalPath Is Nothing Then mOriginalPath = System.Environment.GetEnvironmentVariable("path")
            Return mOriginalPath
        End Get
        Set(ByVal value As String)
            mOriginalPath = value
        End Set
    End Property

    Public Shared Sub UpdateWaveExe(path As String)

        If System.IO.File.Exists(path) Then
            System.Environment.SetEnvironmentVariable("path", OriginalPath + ";" + System.IO.Path.GetDirectoryName(path))
        End If

    End Sub

    Public Shared Sub LaunchPVWaveThread()

        PVWCmd = New Process

        UpdateWaveExe(FlowPVWaveClass.WaveExeFilePath)
        ' a new process is created from running the PV-Wave program
        PVWCmd.StartInfo.UseShellExecute = False
        ' redirect IO
        ' PVWCmd.StartInfo.RedirectStandardOutput = True
        '       PVWCmd.StartInfo.RedirectStandardError = True
        '      PVWCmd.StartInfo.RedirectStandardInput = True
        ' don't even bring up the console window
        PVWCmd.StartInfo.CreateNoWindow = True
        ' executable command line info
        PVWCmd.StartInfo.FileName = System.IO.Path.Combine(WorkingDirectory, "my_cmd.exe")

        PVWCmd.StartInfo.EnvironmentVariables("LM_LICENSE_FILE") = FlowPVWaveClass.LicenseFilePath

        '        PVWCmd.StartInfo.RedirectStandardInput = True

        '        PVWCmd.StartInfo.WorkingDirectory = Dist_Str
        PVWCmd.StartInfo.WorkingDirectory = FlowPVWaveClass.WorkingDirectory

        '        PVWCmd.StartInfo.Arguments = "/K wave -r " + FlowPVWaveClass.CPRFilePath + " > """ + FlowPVWaveClass.LogFilePath.ToString + """ 2>&1"
        PVWCmd.StartInfo.Arguments = "/K wave -r flow_control > """ + FlowPVWaveClass.LogFilePath.ToString + """ 2>&1"
        '            PVWCmd.EnableRaisingEvents = True
        '   
        ' Add an event handler.
        '
        '           AddHandler PVWCmd.Exited, AddressOf Me.ProcessExited

        PVWCmd.Start()

        Dim proc_name = PVWCmd.ProcessName
        ' dgp rev 7/18/07 reflect proc info later
        '            lblproc.Text = proc_name
        Dim proc_id = PVWCmd.Id

    End Sub

End Class
