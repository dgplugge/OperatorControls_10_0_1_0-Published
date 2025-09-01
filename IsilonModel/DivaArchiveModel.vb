Public Class DivaArchiveModel

    Private mCurrentUser As String
    Public ReadOnly Property CurrentUser() As String
        Get
            Return mCurrentUser
        End Get
    End Property

    Public Sub New(user As String)

        mCurrentUser = user

    End Sub

    Private mFormApplicationName As String
    Public Property FormApplicationName() As String
        Get
            Return mFormApplicationName
        End Get
        Set(ByVal value As String)
            mFormApplicationName = value
        End Set
    End Property

    ' dgp rev 9/15/2011 Email User
    Private Sub EmailInstallNotification()

        Dim objReport As New HelperClasses.EmailReporting
        objReport.EmailText = String.Format("Installing {0} for {1}", FormApplicationName, Environment.UserName)
        ' End With
        '-- try to send email, but we don't care if it succeeds (for now)
        Try
            objReport.SendReport(FormApplicationName)

        Catch e As Exception
            Debug.WriteLine("** SMTP email failed to send!")
            Debug.WriteLine("** " & e.Message)
        End Try

    End Sub

    '    Private Sub InstallStandAloneVersion()
    '
    '        Dim PVWCmd = New Process
    '        Dim filespec = System.IO.Path.Combine(ClickOnceRoot, String.Format("{0}.application", FormApplicationName))
    '
    '        PVWCmd.StartInfo.UseShellExecute = True
    '        '        PVWCmd.StartInfo.RedirectStandardOutput = True
    '        '        PVWCmd.StartInfo.RedirectStandardError = True
    '        PVWCmd.StartInfo.CreateNoWindow = True
    '        PVWCmd.StartInfo.FileName = filespec
    '        '        PVWCmd.StartInfo.WorkingDirectory = "M:\Install"
    '        '        PVWCmd.StartInfo.Arguments = String.Format("{0} > {1}", filespec, String.Format("{0}.log", CurrentApp))
    '        PVWCmd.EnableRaisingEvents = True
    '        PVWCmd.Start()
    '        PVWCmd.WaitForExit()
    '
    '        EmailInstallNotification()
    '
    '    End Sub

    '    Private mSoftwareTracker As DevelopmentLibrary.SoftwareTracker
    '    Public Property SoftwareTracker() As DevelopmentLibrary.SoftwareTracker
    '        Get
    '            Return mSoftwareTracker
    '        End Get
    '        Set(ByVal value As DevelopmentLibrary.SoftwareTracker)
    '            mSoftwareTracker = value
    '        End Set
    '    End Property

    Private Sub RestoreOptions()

        'dgp        SoftwareTracker = New DevelopmentLibrary.SoftwareTracker
        'dgp        SoftwareTracker.RegistryScan()
        'dgp
        'dgp        Dim text = "A new application has replaced this feature"
        'dgp        text += vbCrLf + String.Format("Use the {0} application", FormApplicationName)
        'dgp        If SoftwareTracker.InstalledProductNames.Contains(FormApplicationName) Then
        'dgp            text += vbCrLf + String.Format("{0} is already install on your PC", FormApplicationName)
        'dgp            text += vbCrLf + String.Format("Please select okay, then run from the desktop icon")
        'dgp            text += vbCrLf + String.Format("Select cancel to continue with previous method")
        'dgp            If Not MsgBox(text, MsgBoxStyle.OkCancel) = MsgBoxResult.Ok Then
        'dgp                ' Working to install stand-alone restore application to replace integrated restore
        'dgp                Dim objRestore As New frmRestore
        'dgp                objRestore.ShowDialog()
        'dgp            End If
        'dgp        Else
        'dgp            text += vbCrLf + String.Format("{0} must be installed", FormApplicationName)
        'dgp            text += vbCrLf + String.Format("Please select okay to install now")
        'dgp            text += vbCrLf + String.Format("Then run {0} from the desktop icon", FormApplicationName)
        'dgp            text += vbCrLf + String.Format("Select cancel to continue with previous method")
        'dgp            If MsgBox(text, MsgBoxStyle.OkCancel) = MsgBoxResult.Ok Then
        'dgp                ' install now
        'dgp                InstallStandAloneVersion()
        'dgp            Else
        'dgp                Dim objRestore As New frmRestore
        'dgp                objRestore.ShowDialog()
        'dgp            End If
        'dgp        End If
        'dgp
    End Sub

    '    Private mClickOnceRoot = Nothing
    '    Public ReadOnly Property ClickOnceRoot() As String
    '        Get
    '            If mClickOnceRoot Is Nothing Then
    '                mClickOnceRoot = ""
    '                If Not ServerConfigLibrary.ServerPaths.SoftwareDistributionRootsList.Count = 0 Then
    '                    For Each item In ServerConfigLibrary.ServerPaths.SoftwareDistributionRootsList
    '                        Dim tst = System.IO.Path.Combine(item, "BetaDistribution")
    '                        If System.IO.Directory.Exists(tst) Then
    '                            mClickOnceRoot = tst
    '                            Exit For
    '                        End If
    '                    Next
    '                End If
    '            End If
    '            Return mClickOnceRoot
    '        End Get
    '    End Property



End Class
