Imports DevelopmentLibrary

Public Class DivaRestorePackage


    Private Sub SendInstallationNotification()

        Dim email = New HelperClasses.EmailNotification
        email.CurrentSubject = String.Format("{0} - Installation", SoftwareTracker.CurrentApp)
        email.CurrentMailBody = String.Format("{0} installed from {1} by {2}", SoftwareTracker.CurrentApp, email.SentFromName, email.Username)
        email.SendCurrentMessage()

    End Sub

    Private Sub SendNewVersionUsageNotification()

        Dim email = New HelperClasses.EmailNotification
        email.CurrentSubject = String.Format("{0} - New Version", SoftwareTracker.CurrentApp)
        email.CurrentMailBody = String.Format("Using new version {0} from {1} by {2}", SoftwareTracker.CurrentApp, email.SentFromName, email.Username)
        email.SendCurrentMessage()

    End Sub

    Private Sub SendOldVersionUsageNotification()

        Dim email = New HelperClasses.EmailNotification
        email.CurrentSubject = String.Format("{0} - Skipped New Version", SoftwareTracker.CurrentApp)
        email.CurrentMailBody = String.Format("Not using new version {0} from {1} by {2}", SoftwareTracker.CurrentApp, email.SentFromName, email.Username)
        email.SendCurrentMessage()

    End Sub

    Private mSoftwareTracker As DevelopmentLibrary.SoftwareTracker
    Public Property SoftwareTracker() As DevelopmentLibrary.SoftwareTracker
        Get
            Return mSoftwareTracker
        End Get
        Set(ByVal value As DevelopmentLibrary.SoftwareTracker)
            mSoftwareTracker = value
        End Set
    End Property

    Private mFormApplicationName As String = "GlobalDivaRestore"
    Public Property FormApplicationName() As String
        Get
            Return mFormApplicationName
        End Get
        Set(ByVal value As String)
            mFormApplicationName = value
        End Set
    End Property

    Public Function UpdateProcess() As Boolean

        UpdateProcess = True
        Dim text = "A new application has replaced this feature"
        SoftwareTracker = New DevelopmentLibrary.SoftwareTracker
        SoftwareTracker.RegistryScan()
        SoftwareTracker.CurrentApp = FormApplicationName
        If SoftwareTracker.InstalledProductNames.Contains(FormApplicationName) Then
            text += vbCrLf + String.Format("{0} is already install on your PC", FormApplicationName)
            text += vbCrLf + "This utility will replace the Diva Restore functionality.  "
            text += vbCrLf + "Would you like to use the newer standalone version"
            If MsgBox(text, MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
                SoftwareTracker.InstallApp()
                SendNewVersionUsageNotification()
            Else
                UpdateProcess = False
                SendOldVersionUsageNotification()
            End If
        Else
            text += vbCrLf + String.Format("{0} will now be installed", FormApplicationName)
            text += vbCrLf + "This utility will replace the Diva Restore functionality.  "
            text += vbCrLf + "Newer standalone version will be run from Desktop Icon.  "
            If MsgBox(text, MsgBoxStyle.OkOnly) = MsgBoxResult.Ok Then
                SoftwareTracker.InstallApp()
                SendInstallationNotification()
            Else
                UpdateProcess = False
            End If
        End If

    End Function

End Class
