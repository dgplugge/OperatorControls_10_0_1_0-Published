Imports System.Resources.ResXFileRef
Imports Microsoft.Build.Tasks.Deployment.ManifestUtilities
Imports System.Text.RegularExpressions
Imports System.Xml

Public Class AppsPresenter

    Private mAppsView = Nothing
    Public ReadOnly Property AppsView() As AppsView.AppsView
        Get
            If mAppsView Is Nothing Then mAppsView = New AppsView.AppsView
            Return mAppsView
        End Get
    End Property

    Public Sub OpenPresenter()

        'Dim Token = ""
        'Dim regtext = "rundll32.exe dfshim.dll,ShArpMaintain DivaArchive.application, Culture=neutral, PublicKeyToken=5329f5b80689af9f, processorArchitecture=msil"
        'Dim SearchFlag = (Regex.IsMatch(regtext, ".*PublicKeyToken=(.*?)\,", RegexOptions.IgnoreCase))
        'If SearchFlag Then
        '    Dim SearchText = (Regex.Matches(regtext, ".*PublicKeyToken=(.*?)\,", RegexOptions.IgnoreCase))
        '    Token = SearchText(SearchText.Count - 1).Groups(SearchText(SearchText.Count - 1).Groups.Count - 1).Value
        'End If

        AddHandler AppsView.LoadEvent, AddressOf AppsViewLoadEventHandler
        AddHandler AppsView.InstallEvent, AddressOf AppsViewInstallEventHandler
        AddHandler AppsView.RemoveEvent, AddressOf AppsViewRemoveEventHandler
        AppsView.OpenForm()

    End Sub

    Private Sub AppsViewRemoveEventHandler()

        Dim info = ClickOnceInfo.CurrentClickOnce(AppsView.SelectCurrentIndex)
        SoftwareInfo = New AppsModel.SoftwareHandler(info)
        '        SoftwareInfo.CurrentInstallString = info
        '        SoftwareInfo.CurrentInstallFlag = False
        '        SoftwareInfo.AnalyzeCurrent()
        AddHandler SoftwareInfo.RemovalEventDoneHandler, AddressOf RemoveFinished

        SoftwareInfo.RemovalLauncher()
        AppsView.Form.ReflectControlsOff()

    End Sub

    Private Sub RemoveFinished()

        ResetCurrentInfo()

        AppsView.AllClickOnce = ClickOnceInfo.CurrentClickOnce
        AppsView.Form.ReflectCurrentClickOnce()
        AppsView.Form.ReflectControlsOn()

    End Sub

    Private mSoftwareInfo As AppsModel.SoftwareHandler
    Public Property SoftwareInfo() As AppsModel.SoftwareHandler
        Get
            Return mSoftwareInfo
        End Get
        Set(ByVal value As AppsModel.SoftwareHandler)
            mSoftwareInfo = value
        End Set
    End Property

    Private Sub AppsViewInstallEventHandler()

        Dim info = ClickOnceInfo.AvailableClickOnceUNCs(AppsView.SelectAvailableIndex)
        SoftwareInfo = New AppsModel.SoftwareHandler(info)
        '        SoftwareInfo.CurrentInstallString = info
        '        SoftwareInfo.AnalyzeCurrent()

        '        If SoftwareInfo.
        'If SoftwareInfo.CurrentRemoveFlag Then
        '    If MsgBox("Obsolete version of Run Current needs to be removed", MsgBoxStyle.OkCancel) = MsgBoxResult.Ok Then
        '        SoftwareInfo.RemovalLauncher()
        '    End If
        'End If

        If MsgBox("Install New Version of Run Current", MsgBoxStyle.OkCancel) = MsgBoxResult.Ok Then
            SoftwareInfo.InstallCurrentApp()
        End If

        ResetCurrentInfo()

        ' xyzzy
        ' Rescan Registry
        ' New available install flags
        ' New installed software list
        ' reflect new installed software

        AppsView.AllClickOnce = ClickOnceInfo.CurrentClickOnce
        AppsView.Form.ReflectCurrentClickOnce()

        AppsView.Form.ReflectControls

    End Sub

    Private mClickOnceInfo = Nothing
    Public ReadOnly Property ClickOnceInfo() As SoftwarePackages.ClickOnceInfo
        Get
            If mClickOnceInfo Is Nothing Then mClickOnceInfo = New SoftwarePackages.ClickOnceInfo
            Return mClickOnceInfo
        End Get
    End Property

    Private mRegistryInfo = Nothing
    Public Property RegistryInfo() As AppsModel.RegistryInfo
        Get
            If mRegistryInfo Is Nothing Then mRegistryInfo = New AppsModel.RegistryInfo
            Return mRegistryInfo
        End Get
        Set(value As AppsModel.RegistryInfo)
            mRegistryInfo = value
        End Set
    End Property

    Private mCurrentProductName As String
    Public Property CurrentProductName() As String
        Get
            Return mCurrentProductName
        End Get
        Set(ByVal value As String)
            mCurrentProductName = value
        End Set
    End Property

    Private Sub ResetCurrentInfo()

        RegistryInfo = New AppsModel.RegistryInfo
        RegistryInfo.RegistryScan()

        RegistryInfo.AvailableClickOnceUNCs = ClickOnceInfo.AvailableClickOnceUNCs
        AppsView.AvailableClickOnceNames = RegistryInfo.AvailableClickOnceNames

        ClickOnceInfo.ScanDesktop()
        AppsView.AllClickOnce = ClickOnceInfo.CurrentClickOnce

        Dim info2 = (From row In RegistryInfo.InstalledAppInfoList Where row.ContainsKey("Token") Select row("Token")).ToList
        Dim info = (From row In ManifestInfoCollection.ManifestInfoList Where info2.Contains(row.Token) Select row).ToList
        AppsView.AvailableClickOnceInstalledFlagList = (From row In ManifestInfoCollection.ManifestInfoList Select If(info2.Contains(row.Token), True, False)).ToList

    End Sub

    Private Sub InitializeSettings()

        RegistryInfo = New AppsModel.RegistryInfo
        RegistryInfo.RegistryScan()

        'Dim info = RegistryInfo.InstalledUNCList
        'Dim info2 = RegistryInfo.InstalledAppInfoList
        'Dim info3 = RegistryInfo.UNCList

        RegistryInfo.AvailableClickOnceUNCs = ClickOnceInfo.AvailableClickOnceUNCs

        AppsView.AvailableClickOnceNames = RegistryInfo.AvailableClickOnceNames
        '        AppsView.AvailableClickOnceInstalledFlagList = RegistryInfo.AvailableClickOnceInstalledFlagList

        AppsView.AllClickOnce = ClickOnceInfo.CurrentClickOnce

        Dim info2 = (From row In RegistryInfo.InstalledAppInfoList Where row.ContainsKey("Token") Select row("Token")).ToList
        Dim info = (From row In ManifestInfoCollection.ManifestInfoList Where info2.Contains(row.Token) Select row).ToList
        AppsView.AvailableClickOnceInstalledFlagList = (From row In ManifestInfoCollection.ManifestInfoList Select If(info2.Contains(row.Token), True, False)).ToList

        RegistryInfo.ProcessRegistryInfo()

    End Sub

    Private mManifestInfoCollection As AppsModel.ManifestInfoCollection
    Public Property ManifestInfoCollection() As AppsModel.ManifestInfoCollection
        Get
            Return mManifestInfoCollection
        End Get
        Set(ByVal value As AppsModel.ManifestInfoCollection)
            mManifestInfoCollection = value
        End Set
    End Property

    Private Sub AppsViewLoadEventHandler()

        AppsView.Form.ReflectControlsOn()

        ' one time initialization of Available Software
        ManifestInfoCollection = New AppsModel.ManifestInfoCollection(ClickOnceInfo.AvailableClickOnceUNCs)

        InitializeSettings()

        AppsView.Form.ReflectAvailableClickOnce()
        AppsView.Form.ReflectCurrentClickOnce()

    End Sub

End Class
