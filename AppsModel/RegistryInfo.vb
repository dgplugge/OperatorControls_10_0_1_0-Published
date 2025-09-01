Imports System.Text.RegularExpressions
Imports AppsDatabas.LocalAppsDataSetTableAdapters
Imports Microsoft.VisualBasic.Devices
Imports Microsoft.Win32

Public Class RegistryInfo

    Public Sub New()

    End Sub

    Private mRegistryPath As String = "SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall"
    Public ReadOnly Property RegistryPath() As String
        Get
            Return mRegistryPath
        End Get
    End Property

    Private mUniqueNames As List(Of String)
    Public ReadOnly Property UniqueNames() As List(Of String)
        Get
            Return mUniqueNames
        End Get
    End Property

    Private mInstalledAppInfoList As List(Of Hashtable) = Nothing
    Public ReadOnly Property InstalledAppInfoList As List(Of Hashtable)
        Get
            If mInstalledAppInfoList Is Nothing Then RegistryScan()
            Return mInstalledAppInfoList
        End Get
    End Property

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



    Private mInstalledTokenList As List(Of String) = New List(Of String)
    Public Property InstalledTokenList() As List(Of String)
        Get
            Return mInstalledTokenList
        End Get
        Set(ByVal value As List(Of String))
            mInstalledTokenList = value
        End Set
    End Property


    Private mInstalledUNCList As List(Of String) = New List(Of String)
    Public Property InstalledUNCList() As List(Of String)
        Get
            Return mInstalledUNCList
        End Get
        Set(ByVal value As List(Of String))
            mInstalledUNCList = value
        End Set
    End Property

    Private mAppsDatabase As AppsDatabas.AppsDatabase
    Public Property AppsDatabase() As AppsDatabas.AppsDatabase
        Get
            Return mAppsDatabase
        End Get
        Set(ByVal value As AppsDatabas.AppsDatabase)
            mAppsDatabase = value
        End Set
    End Property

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
        If info.ContainsKey("UrlUpdateInfo") Then
            If info("UrlUpdateInfo").ToString.ToLower.Substring(0, 5) = "file:" Then
                Dim Uri = New System.Uri(info("UrlUpdateInfo"))
                Dim converted = Uri.LocalPath
                info.Add("UNC", converted)
                InstalledUNCList.Add(converted)
            End If
        End If

        If info.ContainsKey("UninstallString") Then
            Dim Token = ""
            Dim regtext = info("UninstallString").ToString
            Dim SearchFlag = (Regex.IsMatch(regtext, ".*PublicKeyToken=(.*?)\,", RegexOptions.IgnoreCase))
            If SearchFlag Then
                Dim SearchText = (Regex.Matches(regtext, ".*PublicKeyToken=(.*?)\,", RegexOptions.IgnoreCase))
                Token = SearchText(SearchText.Count - 1).Groups(SearchText(SearchText.Count - 1).Groups.Count - 1).Value
                info.Add("Token", Token)
                InstalledTokenList.Add(Token)
            End If
        End If

        If info.ContainsKey("DisplayName") Then
            AppsDatabase = New AppsDatabas.AppsDatabase(info("DisplayName"))
            If Not AppsDatabase.AppExists Then
                For Each dic As DictionaryEntry In info
                    Try
                        AppsDatabase.InsertNewValue(dic.Key, dic.Value)
                    Catch ex As Exception

                    End Try
                Next
            End If
        End If

        mInstalledAppInfoList.Add(info)

    End Sub

    Private Sub ScanUNCList()

        mUNCList = AppsDatabase.UNCList

    End Sub

    Private mUNCList As List(Of String)
    Public ReadOnly Property UNCList() As List(Of String)
        Get
            If mUNCList Is Nothing Then ScanUNCList()
            Return mUNCList
        End Get
    End Property


    Private mAppRegistryInfo As List(Of Hashtable)
    Public ReadOnly Property AppRegistryInfo() As List(Of Hashtable)
        Get
            If mAppRegistryInfo Is Nothing Then ProcessRegistryInfo()
            Return mAppRegistryInfo
        End Get
    End Property

    Private mAvailableClickOnceUNCs As List(Of String)
    Public Property AvailableClickOnceUNCs() As List(Of String)
        Get
            Return mAvailableClickOnceUNCs
        End Get
        Set(value As List(Of String))
            mAvailableClickOnceUNCs = value
        End Set
    End Property

    Private mAvailableClickOnceInstalledFlagList = Nothing
    Public ReadOnly Property AvailableClickOnceInstalledFlagList() As List(Of Boolean)
        Get
            If mAvailableClickOnceInstalledFlagList Is Nothing Then ScanAvailableClickOnce()
            Return mAvailableClickOnceInstalledFlagList
        End Get
    End Property


    Private Sub ScanAvailableClickOnce()

        mAvailableClickOnceInstalledFlagList = New List(Of Boolean)
        mAvailableClickOnceNames = (From row In AvailableClickOnceUNCs Select ManifestInfo(row)).ToList
        For Each item In mAvailableClickOnceNames
            Dim info1 = (From row In InstalledAppInfoList Where row("DisplayName") = item Select row).ToList
            mAvailableClickOnceInstalledFlagList.Add(Not info1.Count = 0)
        Next

    End Sub

    Private mAvailableClickOnceNames = Nothing
    Public ReadOnly Property AvailableClickOnceNames() As List(Of String)
        Get
            If mAvailableClickOnceNames Is Nothing Then ScanAvailableClickOnce()
            Return mAvailableClickOnceNames
        End Get
    End Property

    Private Function ManifestInfo(path As String) As String

        Dim token = ""
        Try
            Dim manXml As XDocument = XDocument.Load(path)
            ManifestInfo = ""
            Dim prodAtt = (From row In manXml.Elements.Elements.Attributes
                           Where row.Name.LocalName = "product" Select row.Value).ToList
            If Not prodAtt.Count = 0 Then ManifestInfo = prodAtt(0)
            Dim TokenAtt = (From row In manXml.Elements.Elements.Attributes
                            Where row.Name.LocalName = "publicKeyToken" Select row.Value).ToList
            If Not TokenAtt.Count = 0 Then token = TokenAtt(0)
        Catch ex As Exception
            ManifestInfo = ""
        End Try

    End Function

    Public Sub ProcessRegistryInfo()

        mAppRegistryInfo = New List(Of Hashtable)

        For Each item In InstalledAppInfoList
            If item.ContainsKey("UrlUpdateInfo") Then
                Dim Uri = New System.Uri(item("UrlUpdateInfo"))
                Dim converted = Uri.LocalPath
                Dim info1 = (From row In AvailableClickOnceUNCs
                             Select row Where row.ToLower = Uri.LocalPath.ToLower).ToList
                If Not info1.Count = 0 Then
                    '                    item.Add("UNC", info1(0))
                    mAppRegistryInfo.Add(item)
                End If
            End If
        Next

    End Sub

    Public Sub RegistryScan()

        mUniqueNames = New List(Of String)
        mInstalledAppInfoList = New List(Of Hashtable)
        Dim RegKey As RegistryKey
        Try
            RegKey = Registry.LocalMachine.OpenSubKey(RegistryPath, False)
            ScanRegistryProducts(RegKey)
        Catch ex As Exception

        End Try
        Try
            RegKey = Registry.CurrentUser.OpenSubKey(RegistryPath, False)
            ScanRegistryProducts(RegKey)
        Catch ex As Exception

        End Try

    End Sub

End Class
