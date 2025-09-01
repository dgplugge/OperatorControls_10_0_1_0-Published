Imports Microsoft.Win32
Imports System.Threading

Public Class SoftwareHandler

    Private mCurrentRemoveFlag = Nothing
    Public ReadOnly Property CurrentRemoveFlag() As Boolean
        Get
            If mCurrentRemoveFlag Is Nothing Then SetRemovalString()
            Return mCurrentRemoveFlag
        End Get
    End Property

    Private mCurrentRemovalString = Nothing
    Public ReadOnly Property CurrentRemovalString() As String
        Get
            If mCurrentRemovalString Is Nothing Then SetRemovalString()
            Return mCurrentRemovalString
        End Get
    End Property

    Private mCurrentInstallString = Nothing
    Public ReadOnly Property CurrentInstallString() As String
        Get
            Return mCurrentInstallString
        End Get
    End Property

    Private mUniqueNames As List(Of String)

    ' dgp rev 2/16/2012
    Private mRegPath As String = "SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall"
    ' dgp rev 2/16/2012
    Private Sub AddItem(ByVal subregkey As RegistryKey)

        Dim item = subregkey.Name
        If mUniqueNames.Contains(item) Then Return
        mUniqueNames.Add(item)

        Dim keys As New List(Of String)
        keys.Add("Contact")
        keys.Add("DisplayName")
        keys.Add("InstallSource")
        keys.Add("DisplayVersion")
        keys.Add("InstallDate")
        keys.Add("Publisher")
        keys.Add("UninstallString")
        keys.Add("UrlUpdateInfo")

        Dim keyword
        Dim info As New Hashtable
        For Each keyword In keys
            If subregkey.GetValue(keyword) IsNot Nothing Then info.Add(keyword, subregkey.GetValue(keyword))
        Next
        mInstalledAppInfoList.Add(info)

    End Sub

    ' dgp rev 2/15/2012
    Private Sub ScanRegistryProducts(ByVal RegKey)

        Dim SubRegKey As RegistryKey
        Dim name As String
        Dim auth As String
        Dim source As String
        Dim pub As String
        If RegKey Is Nothing Then Return
        Dim item
        Dim uninstal
        For Each item In RegKey.GetSubKeyNames
            SubRegKey = RegKey.OpenSubKey(item, False)
            name = SubRegKey.GetValue("DisplayName")
            auth = SubRegKey.GetValue("Contact")
            source = SubRegKey.GetValue("InstallSource")
            pub = SubRegKey.GetValue("Publisher")
            uninstal = SubRegKey.GetValue("UninstallString")
            If uninstal IsNot Nothing Then If uninstal.ToLower.Contains("dfshim") Then AddItem(SubRegKey)
            If auth IsNot Nothing Then If auth.ToLower.Contains("plugge") Then AddItem(SubRegKey)
            If source IsNot Nothing Then If source.ToLower.Contains("NCI-01855598.nih.gov") Then AddItem(SubRegKey)
            If pub IsNot Nothing Then If pub.ToLower.Contains("flow control") Then AddItem(SubRegKey)
            If name IsNot Nothing Then If name.ToLower.Contains("pv-wave") Then AddItem(SubRegKey)
        Next

    End Sub

    ' dgp rev 3/6/2012
    Public Sub RegistryScan()

        mUniqueNames = New List(Of String)
        mInstalledAppInfoList = New List(Of Hashtable)
        Dim RegKey As RegistryKey
        Try
            RegKey = Registry.LocalMachine.OpenSubKey(mRegPath, False)
            ScanRegistryProducts(RegKey)
        Catch ex As Exception

        End Try
        Try
            RegKey = Registry.CurrentUser.OpenSubKey(mRegPath, False)
            ScanRegistryProducts(RegKey)
        Catch ex As Exception

        End Try

    End Sub

    ' dgp rev 2/17/2012 Text Report
    Private mInstalledAppInfoList As List(Of Hashtable) = Nothing
    Public ReadOnly Property InstalledAppInfoList As List(Of Hashtable)
        Get
            If mInstalledAppInfoList Is Nothing Then RegistryScan()
            Return mInstalledAppInfoList
        End Get
    End Property

    Public Sub SetAppInfo(info As List(Of Hashtable))

        mInstalledAppInfoList = info

    End Sub


    Private mLogPath = Nothing

    ' dgp rev 3/21/2012
    Private Sub UnInstallApp(cmd)

        Dim PVWCmd = New Process

        PVWCmd.StartInfo.UseShellExecute = False

        Dim info = cmd.ToString.Split(" ")
        Dim arg = cmd.ToString.Substring(info(0).Length)

        PVWCmd.StartInfo.CreateNoWindow = False

        PVWCmd.StartInfo.FileName = info(0)

        PVWCmd.StartInfo.Arguments = arg

        PVWCmd.Start()
        PVWCmd.WaitForExit()

        RaiseEvent RemovalEventDoneHandler()

    End Sub

    Private mCurAppSpec As String
    Public ReadOnly Property CurAppSpec() As String
        Get
            Return mCurAppSpec
        End Get
    End Property

    Private mCurAppNameOnly As String
    Public ReadOnly Property CurAppNameOnly() As String
        Get
            Return mCurAppNameOnly
        End Get
    End Property

    Private mCurAppPath As String
    Public ReadOnly Property CurAppPath() As String
        Get
            Return mCurAppPath
        End Get
    End Property

    Public Sub InstallApp()

        Dim PVWCmd = New Process

        PVWCmd.StartInfo.UseShellExecute = True
        PVWCmd.StartInfo.CreateNoWindow = False

        PVWCmd.StartInfo.FileName = mCurAppSpec

        PVWCmd.StartInfo.WorkingDirectory = CurAppPath
        mLogPath = System.Environment.GetEnvironmentVariable("APPDATA")
        mLogPath = System.IO.Path.Combine(mLogPath, "Flow Control")
        Dim mLogFullSpec = System.IO.Path.Combine(mLogPath, String.Format("{0}.Log", CurAppSpec))
        PVWCmd.StartInfo.Arguments = String.Format(" > {0}", mLogFullSpec.ToString)

        PVWCmd.Start()
        PVWCmd.WaitForExit()

    End Sub

    Delegate Sub RemovalEvent()
    Public Event RemovalEventDoneHandler As RemovalEvent

    Public Sub RemovalLauncher()

        AddHandler RemovalEventDoneHandler, AddressOf RemoveFinished
        Dim objThread As New Thread(New ThreadStart(AddressOf RemoveCurrentApp))
        objThread.Name = "Remove Current"
        objThread.Start()

    End Sub

    Private Sub RemoveFinished()

        '        Dim objEmail As New EmailReporting
        '       objEmail.SendLog(mLogFullSpec)



    End Sub

    Private mLogFullSpec

    Public Sub New(value As String)

        mCurrentInstallString = value
        mCurAppSpec = System.IO.Path.GetFileName(mCurrentInstallString)
        mCurAppNameOnly = System.IO.Path.GetFileNameWithoutExtension(mCurrentInstallString)
        mCurAppPath = System.IO.Path.GetDirectoryName(mCurrentInstallString)

        '        RegistryScan()
        SetRemovalString()

    End Sub

    Public Sub RemoveCurrentApp()

        mLogPath = System.Environment.GetEnvironmentVariable("APPDATA")
        mLogPath = System.IO.Path.Combine(mLogPath, "Flow Control")
        mLogFullSpec = System.IO.Path.Combine(mLogPath, "CurrentRemoval.Log")
        '        mCurrentRemovalString = mCurrentRemovalString.ToUpper.Replace("/I", "/X")
        'mCurrentRemovalString += String.Format(" /quiet /log ""{0}""", mLogFullSpec)
        '        Dim results = Shell(mCurrentRemovalString, vbNormalFocus)
        '        SetRemovalString()

        If CurrentRemoveFlag Then
            UnInstallApp(CurrentRemovalString)
        End If

        RegistryScan()

    End Sub

    ' dgp rev 6/7/2012
    Public Sub InstallCurrentApp()

        If CurrentInstallString IsNot Nothing Then
            'mCurAppFile = System.IO.Path.GetFileName(CurrentInstallString)
            'mCurAppPath = System.IO.Path.GetDirectoryName(CurrentInstallString)
            InstallApp()
        End If

    End Sub

    Private Sub SetRemovalString()

        mCurrentRemovalString = ""
        mCurrentRemoveFlag = False
        For Each record In InstalledAppInfoList
            If record("UrlUpdateInfo").ToString.ToLower.Contains(CurAppNameOnly.ToLower) Then
                If record.ContainsKey("UninstallString") Then
                    mCurrentRemovalString = record("UninstallString")
                    mCurrentRemoveFlag = True
                    Exit For
                End If
            End If
            If record("DisplayName").ToString.ToLower.Contains(CurAppNameOnly.ToLower) Then
                If record.ContainsKey("UninstallString") Then
                    mCurrentRemovalString = record("UninstallString")
                    mCurrentRemoveFlag = True
                    Exit For
                End If
            End If
        Next

    End Sub

    ' dgp rev 6/7/2012
    Public Sub AnalyzeCurrent()

        RegistryScan()

        SetRemovalString()

    End Sub

End Class
