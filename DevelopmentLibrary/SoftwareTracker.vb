Imports Microsoft.Win32
Imports System.Text.RegularExpressions

Public Class SoftwareTracker

    Private mUniqueNames As ArrayList
    Public Property UniqueNames() As ArrayList
        Get
            Return mUniqueNames
        End Get
        Set(ByVal value As ArrayList)
            mUniqueNames = value
        End Set
    End Property

    Private mInstalledProductsCommands As Hashtable
    Public ReadOnly Property InstalledProductsCommands As Hashtable
        Get
            Return mInstalledProductsCommands
        End Get
    End Property

    Private mInstalledProductNames = Nothing
    Public ReadOnly Property InstalledProductNames() As ArrayList
        Get
            mInstalledProductNames = New ArrayList
            mInstalledProductsCommands = New Hashtable
            For Each item In InstalledProductsInfo
                If item.contains("UninstallString") Then
                    Dim info = item("UninstallString")
                    Dim mc As MatchCollection
                    Dim found = True
                    Try
                        mc = Regex.Matches(info, "ShArpMaintain (.*).application")
                        found = Not mc.Count = 0
                        If found Then
                            Dim mat = mc(mc.Count - 1).Groups(mc(mc.Count - 1).Groups.Count - 1).Value
                            mInstalledProductNames.add(mat)
                            mInstalledProductsCommands.Add(mat, info)
                        Else
                            If item.contains("DisplayName") Then
                                mInstalledProductNames.add(item("DisplayName"))
                            Else
                                mInstalledProductNames.add("")
                            End If
                        End If
                    Catch ex As Exception
                    End Try
                End If
            Next
            Return mInstalledProductNames
        End Get
    End Property


    Private mInstalledProductsInfo As ArrayList
    Public ReadOnly Property InstalledProductsInfo() As ArrayList
        Get
            Return mInstalledProductsInfo
        End Get
    End Property

    ' dgp rev 2/16/2012
    Private mRegPath As String = "SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall"
    ' dgp rev 2/16/2012
    Private Sub AddItem(ByVal subregkey As RegistryKey)

        Dim item = subregkey.Name
        If mUniqueNames.Contains(item) Then Return
        mUniqueNames.Add(item)

        Dim keys As New ArrayList
        keys.Add("Contact")
        keys.Add("DisplayName")
        keys.Add("InstallSource")
        keys.Add("DisplayVersion")
        keys.Add("InstallDate")
        keys.Add("Publisher")
        keys.Add("UninstallString")

        Dim keyword
        Dim info As New Hashtable
        For Each keyword In keys
            If subregkey.GetValue(keyword) IsNot Nothing Then info.Add(keyword, subregkey.GetValue(keyword))
        Next
        mInstalledProductsInfo.Add(info)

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

    Private mClickOnceRoot As String = "\\NCI-01855598.nih.gov\Www\BetaDistribution"
    Public ReadOnly Property ClickOnceRoot() As String
        Get
            Return mClickOnceRoot
        End Get
    End Property

    Private mProductList = Nothing
    Public ReadOnly Property ProductList() As ArrayList
        Get
            If mProductList Is Nothing Then
                mProductList = New ArrayList
                For Each item In System.IO.Directory.GetFiles(ClickOnceRoot, "*.application")
                    mProductList.add(System.IO.Path.GetFileNameWithoutExtension(item))
                Next
            End If
            Return mProductList
        End Get
    End Property


    ' dgp rev 3/6/2012
    Public Sub RegistryScan()

        mUniqueNames = New ArrayList
        mInstalledProductsInfo = New ArrayList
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



    Private mAppName As String
    Public Property AppName() As String
        Get
            Return mAppName
        End Get
        Set(ByVal value As String)
            mAppName = value
        End Set
    End Property

    Private mAppPath As String
    Public Property AppPath() As String
        Get
            Return mAppPath
        End Get
        Set(ByVal value As String)
            mAppPath = value
        End Set
    End Property

    Public Sub InstallApp()

        Dim PVWCmd = New Process
        Dim filespec = System.IO.Path.Combine(ClickOnceRoot, String.Format("{0}.application", CurrentApp))

        PVWCmd.StartInfo.UseShellExecute = True
        '        PVWCmd.StartInfo.RedirectStandardOutput = True
        '        PVWCmd.StartInfo.RedirectStandardError = True
        PVWCmd.StartInfo.CreateNoWindow = True
        PVWCmd.StartInfo.FileName = filespec
        PVWCmd.StartInfo.WorkingDirectory = "M:\Install"
        '        PVWCmd.StartInfo.Arguments = String.Format("{0} > {1}", filespec, String.Format("{0}.log", CurrentApp))
        PVWCmd.EnableRaisingEvents = True
        PVWCmd.Start()
        PVWCmd.WaitForExit()

        Exit Sub

        ' a new process is created from running the PV-Wave program
        PVWCmd.StartInfo.UseShellExecute = False
        ' redirect IO
        PVWCmd.StartInfo.RedirectStandardOutput = True
        PVWCmd.StartInfo.RedirectStandardError = True
        '      PVWCmd.StartInfo.RedirectStandardInput = True
        ' don't even bring up the console window
        PVWCmd.StartInfo.CreateNoWindow = True
        ' executable command line info

        '        PVWCmd.StartInfo.FileName = "cmd.exe"
        PVWCmd.StartInfo.FileName = "cmd.exe"

        '        PVWCmd.StartInfo.EnvironmentVariables("pvwave_setup_flag") = "skip"
        '        PVWCmd.StartInfo.RedirectStandardInput = True
        '        PVWCmd.StartInfo.WorkingDirectory = Dist_Str

        '        PVWCmd.StartInfo.WorkingDirectory = ClickOnceRoot
        PVWCmd.StartInfo.WorkingDirectory = "M:\Install"
        Dim mLogPath = "\\NCI-01855598.nih.gov\Software\Installations"
        Dim mLogFullSpec = System.IO.Path.Combine(mLogPath, String.Format("{0}-{1}.Log", Environment.UserName, System.IO.Path.GetFileNameWithoutExtension(AppName)))
        'PVWCmd.StartInfo.Arguments = String.Format("{0}", String.Format("{0}.application", CurrentApp))
        '        PVWCmd.StartInfo.Arguments = String.Format("{0} > {1}", String.Format("{0}.application", CurrentApp), mLogFullSpec.ToString)
        Dim filespec2 = System.IO.Path.Combine(ClickOnceRoot, String.Format("{0}.application", CurrentApp))

        PVWCmd.StartInfo.Arguments = String.Format("{0} > {1}", filespec, String.Format("{0}.log", CurrentApp))

        PVWCmd.EnableRaisingEvents = True
        '   
        ' Add an event handler.
        '
        '           AddHandler PVWCmd.Exited, AddressOf Me.ProcessExited

        PVWCmd.Start()

    End Sub

    Private mUninstallString As String
    Public Property UninstallString() As String
        Get
            Return mUninstallString
        End Get
        Set(ByVal value As String)
            mUninstallString = value
        End Set
    End Property

    Public Sub UnInstallApp()

        Dim PVWCmd = New Process

        ' a new process is created from running the PV-Wave program
        '        PVWCmd.StartInfo.UserName = "aaplugged"
        '       PVWCmd.StartInfo.Domain = "NIH"

        'Dim pass = "Cracker55jack%"

        'Dim secret As New System.Security.SecureString
        'Dim letter
        'For Each letter In pass
        'secret.AppendChar(letter)
        'Next

        'PVWCmd.StartInfo.Password = secret


        ' a new process is created from running the PV-Wave program
        PVWCmd.StartInfo.UseShellExecute = True
        ' redirect IO
        ' PVWCmd.StartInfo.RedirectStandardOutput = True
        '       PVWCmd.StartInfo.RedirectStandardError = True
        '      PVWCmd.StartInfo.RedirectStandardInput = True
        ' don't even bring up the console window
        PVWCmd.StartInfo.CreateNoWindow = False
        ' executable command line info

        PVWCmd.StartInfo.FileName = "cmd.exe"

        '        PVWCmd.StartInfo.EnvironmentVariables("pvwave_setup_flag") = "skip"
        '        PVWCmd.StartInfo.RedirectStandardInput = True
        '        PVWCmd.StartInfo.WorkingDirectory = Dist_Str

        Dim mPath = System.Environment.GetEnvironmentVariable("APPDATA")
        mPath = System.IO.Path.Combine(mPath, "Flow Control")

        PVWCmd.StartInfo.WorkingDirectory = mPath
        Dim mLogPath = "\\NCI-01855598.nih.gov\Software\Installations"
        Dim mLogFullSpec = System.IO.Path.Combine(mLogPath, String.Format("{0}-{1}.Log", Environment.UserName, System.IO.Path.GetFileNameWithoutExtension(AppName)))
        '        PVWCmd.StartInfo.Arguments = String.Format(" {0} > {1}", UninstallString, mLogFullSpec.ToString)
        PVWCmd.StartInfo.Arguments = UninstallString

        '            PVWCmd.EnableRaisingEvents = True
        '   
        ' Add an event handler.
        '
        '           AddHandler PVWCmd.Exited, AddressOf Me.ProcessExited

        PVWCmd.Start()

    End Sub

    ' dgp rev 12/1/2011

    Private mRequiredElement As XElement
    Private mMessage As String
    Private ReadOnly Property RequiredElement As XElement
        Get
            Try
                mRequiredElement =
                    New XElement("Product",
                                      New XElement("Timestamp", New XAttribute("modified", DateTime.Now)),
                                      New XElement("Product", CurrentApp)
                                    )


            Catch ex As Exception
                mMessage = ex.Message
                mRequiredElement =
                    New XElement("Product",
                                      New XElement("Timestamp", New XAttribute("modified", DateTime.Now)),
                                      New XElement("Error", ex.Message),
                                      New XElement("Product", CurrentApp))
            End Try

            Return mRequiredElement
        End Get
    End Property

    Private mObsoleteElement As XElement
    Private ReadOnly Property ObsoleteElement As XElement
        Get
            Try
                mObsoleteElement =
                    New XElement("Product",
                                      New XElement("Timestamp", New XAttribute("modified", DateTime.Now)),
                                      New XElement("Product", CurrentApp)
                                    )


            Catch ex As Exception
                mMessage = ex.Message
                mObsoleteElement =
                    New XElement("Product",
                                      New XElement("Timestamp", New XAttribute("modified", DateTime.Now)),
                                      New XElement("Error", ex.Message),
                                      New XElement("Product", CurrentApp))
            End Try

            Return mObsoleteElement
        End Get
    End Property

    Private mRequiredProductList As ArrayList
    Public ReadOnly Property RequiredProductList As ArrayList
        Get
            mRequiredProductList = New ArrayList
            If DocRoot.Element("RequiredProducts") IsNot Nothing Then
                Dim tmp = (From item In DocRoot.Element("RequiredProducts").Elements("Product") Select item)
                For Each item In tmp
                    mRequiredProductList.Add(item.Value)
                Next
            End If
            Return mRequiredProductList
        End Get
    End Property

    Private mRequiredOperatorList As ArrayList
    Public ReadOnly Property RequiredOperatorList As ArrayList
        Get
            mRequiredOperatorList = New ArrayList
            If DocRoot.Element("RequiredOperator") IsNot Nothing Then
                Dim tmp = (From item In DocRoot.Element("RequiredOperator").Elements("Product") Select item)
                For Each item In tmp
                    mRequiredOperatorList.Add(item.Value)
                Next
            End If
            Return mRequiredOperatorList
        End Get
    End Property

    Private mObsoleteOperatorList As ArrayList
    Public ReadOnly Property ObsoleteOperatorList As ArrayList
        Get
            mObsoleteOperatorList = New ArrayList
            If DocRoot.Element("ObsoleteOperator") IsNot Nothing Then
                Dim tmp = (From item In DocRoot.Element("ObsoleteOperator").Elements("Product") Select item)
                For Each item In tmp
                    mObsoleteOperatorList.Add(item.Value)
                Next
            End If
            Return mObsoleteOperatorList
        End Get
    End Property

    Private mMissingProducts = Nothing
    Public ReadOnly Property MissingProducts() As ArrayList
        Get
            mMissingProducts = New ArrayList
            For Each item In RequiredProductList
                If Not InstalledProductNames.Contains(item) Then mMissingProducts.add(item)
            Next
            Return mMissingProducts
        End Get
    End Property

    Private mMissingOperator = Nothing
    Public ReadOnly Property MissingOperator() As ArrayList
        Get
            mMissingOperator = New ArrayList
            For Each item In RequiredOperatorList
                If Not InstalledProductNames.Contains(item) Then mMissingOperator.add(item)
            Next
            Return mMissingOperator
        End Get
    End Property

    Private mObsoleteProductNames = Nothing
    Public ReadOnly Property ObsoleteProductNames() As ArrayList
        Get
            If mObsoleteProductNames Is Nothing Then
                mObsoleteProductNames = New ArrayList
                For Each item In ObsoleteProductList
                    mObsoleteProductNames.add(item)
                Next
            End If
            Return mObsoleteProductNames
        End Get
    End Property

    Private mObsoleteOperatorNames = Nothing
    Public ReadOnly Property ObsoleteOperatorNames() As ArrayList
        Get
            If mObsoleteOperatorNames Is Nothing Then
                mObsoleteOperatorNames = New ArrayList
                For Each item In ObsoleteOperatorList
                    mObsoleteOperatorNames.add(item)
                Next
            End If
            Return mObsoleteOperatorNames
        End Get
    End Property


    Private mObsoleteProductList As ArrayList
    Public ReadOnly Property ObsoleteProductList As ArrayList
        Get
            mObsoleteProductList = New ArrayList
            If DocRoot.Element("ObsoleteProducts") IsNot Nothing Then
                Dim tmp = (From item In DocRoot.Element("ObsoleteProducts").Elements("Product") Select item)
                For Each item In tmp
                    mObsoleteProductList.Add(item.Value)
                Next
            End If
            Return mObsoleteProductList
        End Get
    End Property

    Private mProductDatabase = "\\NCI-01855598.nih.gov\Software\Installations\Products.xml"
    Public Property ProductDatabase() As String
        Get
            Return mProductDatabase
        End Get
        Set(ByVal value As String)
            mProductDatabase = value
        End Set
    End Property

    Private mXmlDoc As XDocument
    Public ReadOnly Property XmlDoc() As XDocument
        Get
            If System.IO.File.Exists(ProductDatabase) Then
                If ModifiedFlag Then
                    mModifiedFlag = False
                    mXmlDoc = XDocument.Load(ProductDatabase)
                End If
            Else
                Try
                    mXmlDoc =
                    New XDocument(
                        New XDeclaration("1.0", "utf-8", "yes"),
                            New XElement("Products",
                            New XElement("RequiredProducts"),
                            New XElement("RequiredOperator"),
                            New XElement("ObsoleteProducts")
                    ))
                Catch ex As Exception

                End Try
            End If
            Return mXmlDoc
        End Get
    End Property

    Public ReadOnly Property DocRoot() As XElement
        Get
            Return XmlDoc.Root
        End Get
    End Property


    ' dgp rev 3/21/2012
    Public Sub UserUnInstallApp(cmd)

        Dim PVWCmd = New Process

        ' a new process is created from running the PV-Wave program
        PVWCmd.StartInfo.UseShellExecute = False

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

    End Sub

    Public Sub New()

    End Sub

    Private mNotInstalled As Boolean
    Public Property NotInstalled() As Boolean
        Get
            Return mNotInstalled
        End Get
        Set(ByVal value As Boolean)
            mNotInstalled = value
        End Set
    End Property

    Private mOperatorFlag As Boolean = False
    Public Property OperatorFlag() As Boolean
        Get
            Return mOperatorFlag
        End Get
        Set(ByVal value As Boolean)
            mOperatorFlag = value
        End Set
    End Property

    Private mCurrentApp As String
    Public Property CurrentApp() As String
        Get
            Return mCurrentApp
        End Get
        Set(ByVal value As String)
            mCurrentApp = value
            mAppName = String.Format("{0}.application", value)
            mAppPath = ClickOnceRoot
        End Set
    End Property

    Public Sub New(FileSpec As String)

        mAppName = System.IO.Path.GetFileName(FileSpec)
        mAppPath = System.IO.Path.GetDirectoryName(FileSpec)

    End Sub

    Private mRemoveOperator As ArrayList
    Public ReadOnly Property RemoveOperator() As ArrayList
        Get
            mRemoveOperator = New ArrayList
            For Each item In InstalledProductNames
                If ObsoleteOperatorNames.Contains(item) Then mRemoveOperator.Add(item)
            Next
            Return mRemoveOperator
        End Get
    End Property

    Private mRemoveObsolete = Nothing
    Public ReadOnly Property RemoveObsolete() As ArrayList
        Get
            If mRemoveObsolete Is Nothing Then
                mRemoveObsolete = New ArrayList
                For Each item In InstalledProductNames
                    If ObsoleteProductNames.Contains(item) Then mRemoveObsolete.add(item)
                Next
            End If
            Return mRemoveObsolete
        End Get
    End Property

    Private mModifiedFlag As Boolean = True
    Public ReadOnly Property ModifiedFlag As Boolean
        Get
            Return mModifiedFlag
        End Get
    End Property

    Public Sub AddProduct(Group As String, Product As String)

        Dim info = DocRoot
        If info.Element(Group) Is Nothing Then info.Add(New XElement(Group))
        info.Element(Group).Add(New XElement("Product", Product))
        mModifiedFlag = True
        info.Save(ProductDatabase)

    End Sub

    Public Sub RemoveProduct(Group As String, Product As String)

        Dim MyRoot = DocRoot
        Dim SelectItem As System.Collections.Generic.IEnumerable(Of System.Xml.Linq.XElement)

        If MyRoot.Element(Group) Is Nothing Then
            MyRoot.Add(New XElement(Group))
            SelectItem = MyRoot
        Else
            SelectItem = From element In MyRoot.Element(Group).Elements("Product") Where element.Value = Product Select element
        End If
        SelectItem.Remove()
        mModifiedFlag = True
        MyRoot.Save(ProductDatabase)

    End Sub

End Class
